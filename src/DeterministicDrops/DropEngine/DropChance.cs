using System;

namespace DeterministicDrops.DropEngine;

internal static class DropChance
{
    private const int MaxDenominator = 10000;

    private static readonly double[] s_harmonicLut = CreateHarmonicLut();

    public enum LuckType
    {
        None,
        All,
        Positive,
        Negative,
    }

    public static double CalculateProgress(DropContext dropContext, GameContext gameContext)
    {
        double chance = ApplyLuck(
            dropContext.Numerator,
            dropContext.Denominator,
            gameContext.Luck,
            dropContext.LuckType
        );
        DropDebug.Current.ChanceAfterLuck = chance;

        chance = ApplyRerolls(chance, dropContext.ChanceRollCount);
        DropDebug.Current.ChanceAfterRerolls = chance;

        return chance;
    }

    private static double ApplyLuck(int numerator, int denominator, double luck, LuckType luckType)
    {
        DropDebug.Current.PlayerLuck = luck;

        double baseChance = (double)numerator / denominator;
        DropDebug.Current.BaseChance = baseChance;

        double effectiveLuck = luckType switch
        {
            LuckType.None => 0.0,
            LuckType.All => luck,
            LuckType.Positive => Math.Max(0.0, luck),
            LuckType.Negative => Math.Min(0.0, luck),
            _ => 0.0,
        };
        DropDebug.Current.EffectiveLuck = effectiveLuck;

        if (denominator > MaxDenominator)
        {
            Mod.Instance.Log.Warn("Failed to apply luck: denominator exceeds maximum.");
            return baseChance;
        }

        if (baseChance >= 1.0)
            return 1.0;

        if (luck == 0.0)
            return baseChance;

        // For the luck formulas, see https://terraria.wiki.gg/wiki/Luck#Impact.
        if (luck > 0.0)
        {
            int min = denominator / 2;
            int count = denominator - min;

            double luckyChance = (s_harmonicLut[denominator - 1] - s_harmonicLut[min - 1]) / count;
            luckyChance *= numerator;
            return (baseChance * (1.0 - luck)) + (luckyChance * luck);
        }
        else
        {
            double luckyChance =
                (s_harmonicLut[(2 * denominator) - 1] - s_harmonicLut[denominator - 1])
                / denominator;
            luckyChance *= numerator;

            return (baseChance * (1.0 + luck)) + (luckyChance * -luck);
        }
    }

    private static double ApplyRerolls(double baseChance, int rolls) =>
        rolls <= 1 ? baseChance : 1.0 - Math.Pow(1.0 - baseChance, rolls);

    private static double[] CreateHarmonicLut()
    {
        double[] harmonics = new double[(MaxDenominator * 2) + 1];

        harmonics[0] = 0.0;

        for (int i = 1; i <= MaxDenominator; i++)
            harmonics[i] = harmonics[i - 1] + (1.0 / i);

        return harmonics;
    }
}

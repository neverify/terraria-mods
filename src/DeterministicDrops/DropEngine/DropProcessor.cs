using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;

namespace DeterministicDrops.DropEngine;

internal static class DropProcessor
{
    public static IEnumerable<DropResult> ProcessCommonDrop(
        CommonDrop drop,
        DropStateStore store
    ) => ProcessCommonDrop(drop, store, DropChance.LuckType.All);

    public static IEnumerable<DropResult> ProcessCommonDropNotScalingWithLuck(
        CommonDropNotScalingWithLuck drop,
        DropStateStore store
    ) => ProcessCommonDrop(drop, store, DropChance.LuckType.None);

    public static IEnumerable<DropResult> ProcessCommonDropScalingWithOnlyBadLuck(
        CommonDropScalingWithOnlyBadLuck drop,
        DropStateStore store
    ) => ProcessCommonDrop(drop, store, DropChance.LuckType.Negative);

    public static IEnumerable<DropResult> ProcessCommonDropWithRerolls(
        CommonDropWithRerolls drop,
        DropStateStore store
    ) => ProcessCommonDrop(drop, store, DropChance.LuckType.All, drop.timesToRoll);

    private static IEnumerable<DropResult> ProcessCommonDrop(
        CommonDrop drop,
        DropStateStore store,
        DropChance.LuckType luckType,
        int chanceRollCount = 1
    ) =>
        ProcessDrop(
            new DropContext(
                new(drop.itemId),
                chanceNumerator: drop.chanceNumerator,
                chanceDenominator: drop.chanceDenominator,
                chanceRollCount: chanceRollCount,
                minDropAmount: drop.amountDroppedMinimum,
                maxDropAmount: drop.amountDroppedMaximum,
                luckType: luckType
            ),
            store
        );

    public static IEnumerable<DropResult> ProcessFromOptionsWithoutRepeatsDropRule(
        FromOptionsWithoutRepeatsDropRule drop,
        DropStateStore store
    ) => ProcessDrop(new DropContext(new(drop.dropIds), dropAttemptCount: drop.dropCount), store);

    public static IEnumerable<DropResult> ProcessOneFromOptionsNotScaledWithLuckDropRule(
        OneFromOptionsNotScaledWithLuckDropRule drop,
        DropStateStore store
    ) =>
        ProcessDrop(
            new DropContext(
                new(drop.dropIds),
                chanceNumerator: drop.chanceNumerator,
                chanceDenominator: drop.chanceDenominator
            ),
            store
        );

    public static IEnumerable<DropResult> ProcessOneFromOptionsDropRule(
        OneFromOptionsDropRule drop,
        DropStateStore store
    ) =>
        ProcessDrop(
            new DropContext(
                new(drop.dropIds),
                chanceNumerator: drop.chanceNumerator,
                chanceDenominator: drop.chanceDenominator,
                luckType: DropChance.LuckType.All
            ),
            store
        );

    public static IEnumerable<DropResult> ProcessMechBossSpawnersDropRule(
        MechBossSpawnersDropRule _,
        DropStateStore store
    )
    {
        var mechanicalEyeDropContext = new DropContext(
            new(ItemID.MechanicalEye),
            chanceDenominator: 2500,
            luckType: DropChance.LuckType.All,
            dropConditions: [DropCondition.NoneOf(Boss.Twins)]
        );

        var mechanicalWormDropContext = new DropContext(
            new(ItemID.MechanicalWorm),
            chanceDenominator: 2500,
            luckType: DropChance.LuckType.All,
            dropConditions: [DropCondition.NoneOf(Boss.Destroyer)]
        );

        var mechanicalSkullDropContext = new DropContext(
            new(ItemID.MechanicalSkull),
            chanceDenominator: 2500,
            luckType: DropChance.LuckType.All,
            dropConditions: [DropCondition.NoneOf(Boss.SkeletronPrime)]
        );

        var result = ProcessDrop(mechanicalEyeDropContext, store);
        if (result.Any())
            return result;

        result = ProcessDrop(mechanicalWormDropContext, store);
        if (result.Any())
            return result;

        result = ProcessDrop(mechanicalSkullDropContext, store);
        if (result.Any())
            return result;

        return [];
    }

    public static IEnumerable<DropResult> ProcessDrop(DropContext dropContext, DropStateStore store)
    {
        if (!CanDrop(dropContext))
            yield break;

        var dropState = store.GetState(dropContext.Drop);
        var gameContext = new GameContext();

        for (int i = 0; i < dropContext.DropAttemptCount; i++)
        {
            using var dropDebug = DropDebug.Begin(dropContext);

            if (DropAttempt.TryAdvanceState(dropState, dropContext, gameContext, out int dropCycle))
            {
                var dropResults = DropSelection.GetDropResults(dropContext, gameContext, dropCycle);
                foreach (var dropResult in dropResults)
                {
                    // Get extra drops.
                    if (
                        dropContext.ExtraDrops.TryGetValue(
                            dropResult.ItemId,
                            out var extraDropContext
                        )
                    )
                    {
                        var extraDropResults = ProcessDrop(extraDropContext, store);

                        foreach (var extraDropResult in extraDropResults)
                            yield return extraDropResult;
                    }

                    yield return dropResult;
                }
            }

            dropDebug.Complete();
        }
    }

    private static bool CanDrop(DropContext dropContext) =>
        dropContext.DropConditions.All(condition => condition());
}

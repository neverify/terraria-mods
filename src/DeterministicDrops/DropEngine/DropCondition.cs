using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;

namespace DeterministicDrops.DropEngine;

internal enum WorldDifficulty
{
    Classic,
    Expert,
    Master,
    Journey,
}

internal enum WorldEvil
{
    Crimson,
    Corruption,
}

internal enum PlayerState
{
    DemonHeart,
}

internal enum SpecialSeed
{
    CelebrationMK10,
    Remix,
}

internal enum PlayerItem
{
    PortalGun,
}

internal enum Boss
{
    Twins,
    Destroyer,
    SkeletronPrime,
}

internal static class DropCondition
{
    private static readonly Dictionary<Type, Func<Enum, bool>> s_evaluators = new()
    {
        [typeof(WorldDifficulty)] = IsWorldDifficultyActive,
        [typeof(WorldEvil)] = IsWorldEvilActive,
        [typeof(PlayerState)] = IsPlayerStateActive,
        [typeof(SpecialSeed)] = IsSpecialSeedActive,
        [typeof(PlayerItem)] = IsPlayerItemPresent,
        [typeof(Boss)] = IsBossDefeated,
    };

    public static Func<bool> AnyOf<T>(params T[] options)
        where T : Enum => () => options.Any(GetEvaluator<T>());

    public static Func<bool> AllOf<T>(params T[] options)
        where T : Enum => () => options.All(GetEvaluator<T>());

    public static Func<bool> NoneOf<T>(params T[] options)
        where T : Enum => () => options.All(option => !GetEvaluator<T>()(option));

    private static Func<T, bool> GetEvaluator<T>()
        where T : Enum => (option) => s_evaluators[typeof(T)](option);

    private static bool IsWorldDifficultyActive(Enum option) =>
        (WorldDifficulty)option switch
        {
            WorldDifficulty.Classic => Main.GameMode == 0,
            WorldDifficulty.Expert => Main.GameMode == 1,
            WorldDifficulty.Master => Main.GameMode == 2,
            WorldDifficulty.Journey => Main.GameMode == 3,
            _ => throw new ArgumentOutOfRangeException(nameof(option), option, null),
        };

    private static bool IsWorldEvilActive(Enum option) =>
        (WorldEvil)option switch
        {
            WorldEvil.Crimson => WorldGen.crimson,
            WorldEvil.Corruption => !WorldGen.crimson,
            _ => throw new ArgumentOutOfRangeException(nameof(option), option, null),
        };

    private static bool IsPlayerStateActive(Enum option) =>
        (PlayerState)option switch
        {
            PlayerState.DemonHeart => Main.player[Main.myPlayer].extraAccessory,
            _ => throw new ArgumentOutOfRangeException(nameof(option), option, null),
        };

    private static bool IsSpecialSeedActive(Enum option) =>
        (SpecialSeed)option switch
        {
            SpecialSeed.CelebrationMK10 => Main.tenthAnniversaryWorld,
            SpecialSeed.Remix => Main.remixWorld,
            _ => throw new ArgumentOutOfRangeException(nameof(option), option, null),
        };

    private static bool IsPlayerItemPresent(Enum option) =>
        (PlayerItem)option switch
        {
            PlayerItem.PortalGun => Main.player[Main.myPlayer].HasItem(ItemID.PortalGun),
            _ => throw new ArgumentOutOfRangeException(nameof(option), option, null),
        };

    private static bool IsBossDefeated(Enum option) =>
        (Boss)option switch
        {
            Boss.Twins => NPC.downedMechBoss1,
            Boss.Destroyer => NPC.downedMechBoss2,
            Boss.SkeletronPrime => NPC.downedMechBoss3,
            _ => throw new ArgumentOutOfRangeException(nameof(option), option, null),
        };
}

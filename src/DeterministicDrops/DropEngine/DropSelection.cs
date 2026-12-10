using System;
using System.Collections.Generic;
using System.Linq;
using Utils;

namespace DeterministicDrops.DropEngine;

internal static class DropSelection
{
    public static IEnumerable<DropResult> GetDropResults(
        DropContext dropContext,
        GameContext gameContext,
        int dropCycle
    )
    {
        var droppedItemIds = GetDroppedItemIds(dropContext.Drop, dropCycle, gameContext.WorldSeed);
        int dropAmount = GetDropAmount(
            dropContext.Drop,
            dropCycle,
            dropContext.MinDropAmount,
            dropContext.MaxDropAmount,
            gameContext.WorldSeed
        );

        foreach (short droppedItemId in droppedItemIds)
            yield return new DropResult(droppedItemId, dropAmount);
    }

    private static IEnumerable<short> GetDroppedItemIds(Drop drop, int dropCycle, int worldSeed)
    {
        int itemCycle = dropCycle / drop.Count;

        int seed = Hashing.Hash(worldSeed, drop.Id, itemCycle);
        var rng = new Random(seed);

        short[] options = [.. Enumerable.Range(0, drop.Count).Select(i => (short)i)];
        rng.Shuffle(options);

        int selectionPosition = dropCycle % options.Length;

        DropDebug.Current.ItemCycle = itemCycle;
        DropDebug.Current.ItemCycleSize = options.Length;
        DropDebug.Current.ItemSelectionPosition = selectionPosition;
        DropDebug.Current.ItemSelectionOptions = options;

        int index = options[selectionPosition];
        var itemIds = drop.Select(index);

        foreach (short itemId in itemIds)
            yield return itemId;
    }

    private static int GetDropAmount(
        Drop drop,
        int dropCycle,
        int minAmount,
        int maxAmount,
        int worldSeed
    )
    {
        int count = maxAmount - minAmount + 1;
        int amountCycle = dropCycle / count;

        int seed = Hashing.Hash(worldSeed, drop.Id, minAmount, maxAmount, amountCycle);
        var rng = new Random(seed);

        int[] amounts = [.. Enumerable.Range(minAmount, count)];
        rng.Shuffle(amounts);

        int selectionPosition = dropCycle % count;

        DropDebug.Current.AmountCycle = amountCycle;
        DropDebug.Current.AmountCycleSize = amounts.Length;
        DropDebug.Current.AmountSelectionPosition = selectionPosition;
        DropDebug.Current.AmountSelectionOptions = amounts;

        return amounts[selectionPosition];
    }
}

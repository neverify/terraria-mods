using System;

namespace DeterministicDrops.DropEngine;

internal static class DropAttempt
{
    public static bool TryAdvanceState(
        DropState dropState,
        DropContext dropContext,
        GameContext gameContext,
        out int dropCycle
    )
    {
        DropDebug.Current.DropCycle = dropState.NextDropCycle;
        DropDebug.Current.ProgressBefore = dropState.DropProgress;

        double progress = DropChance.CalculateProgress(dropContext, gameContext);
        dropState.AddProgress(progress);
        DropDebug.Current.ProgressAfter = dropState.DropProgress;

        double dropPosition = GetDropPosition(
            dropContext.Drop.Id,
            dropState.NextDropCycle,
            gameContext.WorldSeed
        );
        DropDebug.Current.DropPosition = dropPosition;

        // No drop occurred.
        if (dropState.DropProgress < dropPosition)
        {
            DropDebug.Current.Dropped = false;
            dropCycle = -1;
            return false;
        }

        // Drop occurred.
        DropDebug.Current.Dropped = true;
        dropCycle = dropState.NextDropCycle;
        dropState.AdvanceCycle();
        return true;
    }

    private static double GetDropPosition(int dropId, int dropCycle, int worldSeed)
    {
        int seed = Hashing.Hash(worldSeed, dropId, dropCycle);
        var rng = new Random(seed);
        return dropCycle + rng.NextDouble();
    }
}

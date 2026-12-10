using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ID;

namespace DeterministicDrops.DropEngine;

internal static class DropDebug
{
    private static readonly Stack<DropDebugEntry> s_entries = new();

    public static DropDebugEntry Current => s_entries.Peek();

    public static Scope Begin(DropContext dropContext)
    {
        var entry = new DropDebugEntry(dropContext);
        s_entries.Push(entry);
        return new Scope(entry);
    }

    public readonly struct Scope(DropDebugEntry entry) : IDisposable
    {
        public void Complete() => entry.WriteLog();

        public void Dispose() => s_entries.Pop();
    }

    public sealed class DropDebugEntry(DropContext dropContext)
    {
        // Progress
        public double BaseChance { get; set; }
        public double PlayerLuck { get; set; }
        public double EffectiveLuck { get; set; }
        public double ChanceAfterLuck { get; set; }
        public double ChanceAfterRerolls { get; set; }
        public double ProgressBefore { get; set; }
        public double ProgressAfter { get; set; }
        public int DropCycle { get; set; }
        public double DropPosition { get; set; }
        public bool Dropped { get; set; }

        // Item
        public int ItemCycle { get; set; }
        public int ItemCycleSize { get; set; }
        public int ItemSelectionPosition { get; set; }
        public short[] ItemSelectionOptions { get; set; }

        // Amount
        public int AmountCycle { get; set; }
        public int AmountCycleSize { get; set; }
        public int AmountSelectionPosition { get; set; }
        public int[] AmountSelectionOptions { get; set; }

        public void WriteLog()
        {
            if (!Mod.Instance.Config.DebugLogging)
                return;

            Mod.Instance.Log.Info(BuildMessage());
        }

        private string BuildMessage()
        {
            List<string> sections = [FormatDrop(), FormatChance(), FormatProgress()];
            if (Dropped)
            {
                sections.Add(FormatItemSelection());
                sections.Add(FormatAmountSelection());
            }

            return string.Join(" | ", sections);
        }

        private string FormatDrop() =>
            Dropped
                ? $"DropDebug: {AmountSelectionOptions[AmountSelectionPosition]}x {FormatItems(dropContext.Drop.Select(ItemSelectionOptions[ItemSelectionPosition]))}"
                : $"DropDebug: No Drop ({FormatItems(dropContext.Drop.Select(0))}{(dropContext.Drop.Count > 1 ? $", +{dropContext.Drop.Count - 1} more" : "")})";

        private string FormatChance() =>
            $"Chance: {dropContext.Numerator}/{dropContext.Denominator} = {BaseChance:P4} -> {ChanceAfterLuck:P4} (luck: {PlayerLuck:F4}, effective: {EffectiveLuck:F4}) -> {ChanceAfterRerolls:P4} (rolls: {dropContext.ChanceRollCount})";

        private string FormatProgress() =>
            $"Progress: Cycle {DropCycle}: {ProgressBefore:F6} -> {ProgressAfter:F6} {(Dropped ? '>' : '<')} {DropPosition:F6}";

        private string FormatItemSelection()
        {
            string options = string.Join(
                ", ",
                ItemSelectionOptions.Select(
                    (option, position) =>
                        $"{(position == ItemSelectionPosition ? "*" : "")}{FormatItems(dropContext.Drop.Select(option))}"
                )
            );

            return $"Items: Cycle {ItemCycle} ({ItemSelectionPosition + 1}/{ItemCycleSize}): [{options}]";
        }

        private string FormatAmountSelection()
        {
            string options = string.Join(
                ", ",
                AmountSelectionOptions.Select(
                    (amount, position) =>
                        $"{(position == AmountSelectionPosition ? "*" : "")}{amount}"
                )
            );

            return $"Amount: Cycle {AmountCycle} ({AmountSelectionPosition + 1}/{AmountCycleSize}): [{options}]";
        }

        private static string FormatItems(IEnumerable<short> itemIds) =>
            string.Join(
                " + ",
                itemIds.Select(itemId => $"{ContentSamples.ItemsByType[itemId].Name} ({itemId})")
            );
    }
}

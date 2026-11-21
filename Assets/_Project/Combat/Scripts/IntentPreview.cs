using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    public sealed class IntentPreview
    {
        private static readonly IntentCategory[] numericOrder =
        {
            IntentCategory.Attack, IntentCategory.Defend, IntentCategory.Heal
        };

        private readonly List<IntentPreviewEntry> entries;
        public IReadOnlyList<IntentPreviewEntry> Entries => this.entries;

        private IntentPreview(List<IntentPreviewEntry> entries)
        {
            this.entries = entries;
        }

        public static IntentPreview Build(EnemyActionData action, ICharacter source, ICharacter opponent)
        {
            List<IntentPreviewEntry> entries = new List<IntentPreviewEntry>();
            if (action == null)
            {
                return new IntentPreview(entries);
            }

            Dictionary<IntentCategory, int> totals = new Dictionary<IntentCategory, int>();

            foreach (EffectEntry entry in action.EffectEntries)
            {
                if (entry.Effect == null || entry.Target == EffectTarget.None)
                {
                    continue;
                }
                bool toOpponent = EnemyActionData.IsOpponentTarget(entry.Target);

                if (entry.Effect is StatusEffectData status)
                {
                    if (status.Status == StatusType.None)
                    {
                        continue;
                    }
                    IntentCategory category = toOpponent ? IntentCategory.Hex : IntentCategory.Buff;
                    entries.Add(new IntentPreviewEntry(category, entry.Amount, status.Status));
                }
                else if (entry.Effect is DamageEffectData)
                {
                    int amount = entry.Effect.GetEffectiveAmount(entry.Amount, source, toOpponent ? opponent : null);
                    AddToTotal(totals, IntentCategory.Attack, amount);
                }
                else if (entry.Effect is ShieldEffectData)
                {
                    AddToTotal(totals, IntentCategory.Defend, entry.Amount);
                }
                else if (entry.Effect is HealEffectData)
                {
                    AddToTotal(totals, IntentCategory.Heal, entry.Amount);
                }
            }

            foreach (IntentCategory category in numericOrder)
            {
                if (totals.TryGetValue(category, out int total))
                {
                    entries.Add(new IntentPreviewEntry(category, total));
                }
            }
            return new IntentPreview(entries);
        }

        private static void AddToTotal(Dictionary<IntentCategory, int> totals, IntentCategory category, int amount)
        {
            totals.TryGetValue(category, out int current);
            totals[category] = current + amount;
        }
    }
}

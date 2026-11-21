using System.Collections.Generic;
using TMPro;
using UnityEngine;
using AnadaEterna.Combat;
using AnadaEterna.Core;

namespace AnadaEterna.UI
{
    public class IntentView : MonoBehaviour
    {
        const string Separator = " · ";
        [SerializeField] private GameObject chip;
        [SerializeField] private TMP_Text intentText;
        [SerializeField] private Color attackColor = new Color32(0xFF, 0x8A, 0x7A, 0xFF);
        [SerializeField] private Color defendColor = new Color32(0x8D, 0xB8, 0xFF, 0xFF);
        [SerializeField] private Color healColor   = new Color32(0x86, 0xD9, 0x8F, 0xFF);
        [SerializeField] private Color hexColor    = new Color32(0xC9, 0xA2, 0xFF, 0xFF);
        [SerializeField] private Color buffColor   = new Color32(0xF2, 0xB3, 0x6B, 0xFF);
        private static readonly IntentCategory[] displayOrder =
        {
            IntentCategory.Attack, IntentCategory.Hex, IntentCategory.Defend, IntentCategory.Heal, IntentCategory.Buff
        };

        private void Awake()
        {
            if (this.chip == null)
            {
                Debug.LogWarning($"{nameof(IntentView)} on '{this.name}' has no chip assigned.", this);
            }
        }

        private static string GetCategoryKey(IntentCategory intentCat)
        {
            switch (intentCat)
            {
                case IntentCategory.Attack:
                    return "intent.attack.name";
                case IntentCategory.Hex:
                    return "intent.hex.name";
                case IntentCategory.Defend:
                    return "intent.defend.name";
                case IntentCategory.Buff:
                    return "intent.buff.name";
                case IntentCategory.Heal:
                    return "intent.heal.name";
                default:
                    return string.Empty;
            }
        }

        private Color GetCategoryColor(IntentCategory category)
        {
            switch (category)
            {
                case IntentCategory.Attack:
                    return this.attackColor;
                case IntentCategory.Hex:
                    return this.hexColor;
                case IntentCategory.Defend:
                    return this.defendColor;
                case IntentCategory.Buff:
                    return this.buffColor;
                case IntentCategory.Heal:
                    return this.healColor;
                default:
                    return Color.white;
            }
        }

        public void Show(EnemyActionData enemyAction, IntentPreview preview)
        {
            if(enemyAction == null)
            {
                this.chip.SetActive(false);
                return;
            }
            this.chip.SetActive(true);

            var parts = new List<string> { TextTable.Get(enemyAction.ActionName) };
            foreach (IntentCategory category in displayOrder)
            {
                if ((enemyAction.Intent & category) != 0)
                {
                    string part = TextTable.Get(GetCategoryKey(category));
                    string amount = GetAmountText(category, preview);
                    if (!string.IsNullOrEmpty(amount))
                    {
                        string hex = ColorUtility.ToHtmlStringRGB(GetCategoryColor(category));
                        part += $" <color=#{hex}><b>{amount}</b></color>";
                    }
                    parts.Add(part);
                }
            }
            this.intentText.text = string.Join(Separator, parts);
        }

        private static string GetAmountText(IntentCategory category, IntentPreview preview)
        {
            if (preview == null)
            {
                return string.Empty;
            }
            List<string> amounts = new List<string>();
            foreach (IntentPreviewEntry entry in preview.Entries)
            {
                if (entry.Category != category)
                {
                    continue;
                }
                if (entry.Status != StatusType.None)
                {
                    amounts.Add(StatusTextFormatter.FormatStatus(entry.Status, entry.Amount));
                }
                else
                {
                    amounts.Add(entry.Amount.ToString());
                }
            }
            return string.Join(" ", amounts);
        }

    }
}

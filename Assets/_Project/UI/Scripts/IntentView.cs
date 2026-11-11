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
        [SerializeField] private TMP_Text intentText;
        private static readonly IntentCategory[] displayOrder =
        {
            IntentCategory.Attack, IntentCategory.Hex, IntentCategory.Defend, IntentCategory.Heal, IntentCategory.Buff
        };

        //Works with a single flag, not a combination: a combined value (or None) reaches the default.
        //The empty key makes TextTable log a warning, so a category missing here does not go unnoticed.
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

        public void Show(EnemyActionData enemyAction)
        {
            if(enemyAction == null)
            {
                this.intentText.text = "";
                return;
            }

            var parts = new List<string> { TextTable.Get(enemyAction.ActionName) };
            foreach (IntentCategory category in displayOrder)
            {
                if ((enemyAction.Intent & category) != 0)
                {
                    parts.Add(TextTable.Get(GetCategoryKey(category)));
                }
            }
            this.intentText.text = string.Join(Separator, parts);
        }

    }
}

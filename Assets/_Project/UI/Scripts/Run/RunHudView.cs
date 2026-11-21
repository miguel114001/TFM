using System;
using TMPro;
using UnityEngine;
using AnadaEterna.Core;
using AnadaEterna.Run;

namespace AnadaEterna.UI
{
    public class RunHudView : MonoBehaviour
    {
        private const string Separator = " · ";
        [SerializeField] private TMP_Text label;
        public void Show(RunState state)
        {
            if(state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }
            string health = $"{TextTable.Get("ui.run.health")} {state.CurrentHealth}/{state.MaxHealth}";
            string gold = $"{TextTable.Get("ui.run.gold")} {state.Gold}";
            string seed = $"{TextTable.Get("ui.run.seed")} {state.Seed.Value}";
            this.label.text = string.Join(Separator, health, gold, seed);
        }

    }
}

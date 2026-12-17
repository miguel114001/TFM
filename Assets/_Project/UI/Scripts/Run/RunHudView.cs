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
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private TMP_Text seedText;

        [SerializeField] private RelicBarView relicBar;
        public void Show(RunState state)
        {
            if(state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }
            string health = $"{state.CurrentHealth}/{state.MaxHealth}";
            string gold = $"{state.Gold}";
            string seed = $"{TextTable.Get("ui.run.seed")} {state.Seed.Value}";
            this.healthText.text = health;
            this.goldText.text = gold;
            this.seedText.text = seed;
            if(this.relicBar != null)
            {
                this.relicBar.Show(state.Relics);
            }
        }

    }
}

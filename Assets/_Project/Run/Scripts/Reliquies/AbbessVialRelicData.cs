using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "Relic_AbbessVial", menuName = "AnadaEterna/Run/Relics/Abbess's Vial")]
    public class AbbessVialRelicData : RelicData
    {
        [SerializeField, Min(1)] private int maxHealth = 8;

        public override void OnAcquire(RunState state)
        {
           state.GainMaxHealth(this.maxHealth);
        }
        public override string FormatDescription(string template)
        {
            return template.Replace("{maxhealth}", this.maxHealth.ToString());
        }
    }
}

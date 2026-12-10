using AnadaEterna.Combat;
using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.UI
{
    [CreateAssetMenu(fileName = "UiIconS", menuName = "AnadaEterna/UI/IconSet")]
    public class UiIconSet : ScriptableObject
    {
        [Header("Intents")]
        [SerializeField] private Sprite attack;
        [SerializeField] private Sprite hex;
        [SerializeField] private Sprite defend;
        [SerializeField] private Sprite buff;
        [SerializeField] private Sprite heal;
        [SerializeField] private Color attackColor = new Color32(0xFF, 0x8A, 0x7A, 0xFF);
        [SerializeField] private Color hexColor = new Color32(0xC9, 0xA2, 0xFF, 0xFF);
        [SerializeField] private Color defendColor = new Color32(0x8D, 0xB8, 0xFF, 0xFF);
        [SerializeField] private Color buffColor = new Color32(0xE6, 0xC1, 0x4A, 0xFF);
        [SerializeField] private Color healColor = new Color32(0x86, 0xD9, 0x8F, 0xFF);

        [Header("Statuses")]
        [SerializeField] private Sprite weak;
        [SerializeField] private Sprite vulnerable;
        [SerializeField] private Sprite shield;

        [Header("Resources")]
        [SerializeField] private Sprite energy;
        [SerializeField] private Sprite health;
        [SerializeField] private Sprite gold;
        [SerializeField] private Sprite drawPile;
        [SerializeField] private Sprite discardPile;
        [SerializeField] private Sprite sibyl;
        [SerializeField] private Sprite hiddenNode;

        public Sprite Shield => this.shield;
        public Sprite Energy => this.energy;
        public Sprite Health => this.health;
        public Sprite Gold => this.gold;
        public Sprite DrawPile => this.drawPile;
        public Sprite DiscardPile => this.discardPile;
        public Sprite Sibyl => this.sibyl;
        public Sprite HiddenNode => this.hiddenNode;

        public Sprite GetIntentIcon(IntentCategory category)
        {
            switch (category)
            {
                case IntentCategory.Attack: return this.attack;
                case IntentCategory.Hex: return this.hex;
                case IntentCategory.Defend: return this.defend;
                case IntentCategory.Buff: return this.buff;
                case IntentCategory.Heal: return this.heal;
                default: return null;
            }
        }
        public Color GetIntentColor(IntentCategory category)
        {
            switch (category)
            {
                case IntentCategory.Attack: return this.attackColor;
                case IntentCategory.Hex: return this.hexColor;
                case IntentCategory.Defend: return this.defendColor;
                case IntentCategory.Buff: return this.buffColor;
                case IntentCategory.Heal: return this.healColor;
                default: return Color.white;
            }
        }
        public Sprite GetStatusIcon(StatusType status)
        {
            switch (status)
            {
                case StatusType.Weak: return this.weak;
                case StatusType.Vulnerable: return this.vulnerable;
                default: return null;
            }
        }
    }
}

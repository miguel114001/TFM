using UnityEngine;

namespace AnadaEterna.Cards
{
    [System.Serializable]
    public struct EffectEntry
    {
        [SerializeField] private CardEffectData effect;
        [SerializeField, Min(0)] private int amount;
        [SerializeField] private EffectTarget target;

        public CardEffectData Effect => effect;
        public int Amount => amount;
        public EffectTarget Target => target;
    }
}

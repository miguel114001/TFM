using UnityEngine;

namespace AnadaEterna.Combat
{
    [CreateAssetMenu(fileName = "Player_New", menuName = "AnadaEterna/Combat/PlayerCharacterData")]
    //Static definition of a playable character: data only, no run state.
    //Current health between combats, deck changes and XP belong to the run, not here.
    public class PlayerCharacterData : ScriptableObject
    {
        [SerializeField, Min(1)] private int maxHealth = 20;
        public int MaxHealth => this.maxHealth;
    }
}

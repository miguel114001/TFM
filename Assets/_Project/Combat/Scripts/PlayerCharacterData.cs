using UnityEngine;

namespace AnadaEterna.Combat
{
    [CreateAssetMenu(fileName = "Player_New", menuName = "AnadaEterna/Combat/PlayerCharacterData")]
    //Static definition of a playable character: data only, no run state.
    //Current health between combats, deck changes and XP belong to the run, not here.
    public class PlayerCharacterData : ScriptableObject
    {
        [SerializeField, Min(1)] private int maxHealth = 20;
        //Energia que tiene el jugador disponible cada turno
        [SerializeField, Min(1)] private int turnEnergyAmount = 3;
        //cartas que roba el jugador cada turno
        [SerializeField, Min(1)] private int turnCardDrawAmount = 5;


        public int MaxHealth => this.maxHealth;
        public int TurnEnergyAmount => this.turnEnergyAmount;
        public int TurnCardDrawAmount => this.turnCardDrawAmount;
    }
}

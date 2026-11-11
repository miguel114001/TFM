using System;

namespace AnadaEterna.Combat
{
    //Para poder combinar efectos los valores deben ser potencias de 2
    //ex. Attack | Hex  =  0001 | 0010  =  0011  =  3 . solo puede dar 3 la combinacion Attack y Hex
    [Flags]
    public enum IntentCategory
    {
        None = 0,
        Attack = 1, //The enemy intends to hurt the player
        Hex = 2, //The enemy intends to curse or weaken the player
        Defend = 4, //The enemy intends to protect itself
        Buff = 8, //The enemy intends to buff itself
        Heal = 16, //The enemy intends to heal
    }
}

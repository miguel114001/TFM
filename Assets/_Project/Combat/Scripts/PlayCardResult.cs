using UnityEngine;

namespace AnadaEterna
{
    public enum PlayCardResult
    {
        Played,
        NotPlayerTurn,
        CardNotInHand,
        NotEnoughEnergy,
        SelectionRequired,
        InvalidTarget
    }
}

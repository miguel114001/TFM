using UnityEngine;

namespace AnadaEterna.Core
{
    public interface ICharacter
    {
        bool IsAlive { get; }
        void TakeDamage(int damage);
    }
}

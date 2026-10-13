
namespace AnadaEterna.Core
{
    public interface ICharacter
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
        bool IsAlive { get; }
        void TakeDamage(int damage);
        void Heal(int amount);
    }
}

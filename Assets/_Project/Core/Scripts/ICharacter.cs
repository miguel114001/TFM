
namespace AnadaEterna.Core
{
    public interface ICharacter
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
        bool IsAlive { get; }
        void TakeDamage(int damage);
        void Heal(int amount);
        void GainShield(int amount);
        void ApplyStatusEffect(StatusType statusType, int turns);
        int ModifyOutgoingDamage(int damage);
        int ModifyIncomingDamage(int damage);
        void LoseHealth(int amount);
    }
}

namespace TanrininEli.Core.Health
{
    public interface IDamageable
    {
        bool IsAlive { get; }
        float CurrentHealth { get; }
        float MaxHealth { get; }

        void TakeDamage(in DamageInfo damage);
    }
}

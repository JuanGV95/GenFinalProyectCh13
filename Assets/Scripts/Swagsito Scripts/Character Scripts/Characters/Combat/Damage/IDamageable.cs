public interface IDamageable
{

    bool IsAlive { get; }
    bool TakeDamage(DamageInfo damageInfo);
}
using UnityEngine;

public readonly struct DamageInfo
{
    public float Amount { get; }
    public CombatTarget Source { get; }
    public Vector3 HitPosition { get; }
    public Vector3 Direction { get; }
    public float KnockbackForce { get; }

    public DamageInfo(float amount, CombatTarget source, Vector3 hitPosition, Vector3 direction, float knockbackForce)
    {
        Amount = amount;
        Source = source;
        HitPosition = hitPosition;
        Direction = direction.normalized;
        KnockbackForce = knockbackForce;
    }
}
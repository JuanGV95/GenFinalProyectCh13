using UnityEngine;

public readonly struct DamageInfo
{
    public float Amount { get; }

    public CombatTarget Source { get; }

    public Vector3 HitPosition { get; }

    public Vector3 Direction { get; }

    public HitReactionType Reaction { get; }

    public float KnockbackForce { get; }

    public float KnockbackVerticalForce { get; }

    public float KnockbackDuration { get; }

    public DamageInfo(float amount, CombatTarget source, Vector3 hitPosition, Vector3 direction, float knockbackForce, HitReactionType reaction = HitReactionType.None, float knockbackVerticalForce = 0f, float knockbackDuration = 0.2f)
    {
        Amount = amount;
        Source = source;
        HitPosition = hitPosition;
        Direction = direction.normalized;

        Reaction = reaction;

        KnockbackForce = knockbackForce;
        KnockbackVerticalForce = knockbackVerticalForce;
        KnockbackDuration = knockbackDuration;
    }
}
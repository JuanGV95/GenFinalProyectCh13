using System;
using UnityEngine;

[RequireComponent(typeof(HeroController))]
public class HeroHealth : HealthSystem
{
    private HeroController hero;

    public event Action<DamageInfo, float> OnBlocked;

    protected override void Awake()
    {
        base.Awake();

        hero = GetComponent<HeroController>();
    }

    public override bool TakeDamage(DamageInfo damageInfo)
    {
        if (!IsAlive || !isActiveAndEnabled || damageInfo.Amount <= 0f || float.IsNaN(damageInfo.Amount) || float.IsInfinity(damageInfo.Amount))
        {
            return false;
        }

        DefenseState defense = hero.ActionsMachine.CurrentState as DefenseState;

        if (defense == null || !defense.IsBlocking)
        {
            return base.TakeDamage(damageInfo);
        }

        if (!CanBlockAttack(damageInfo, defense.Defense))
        {
            return base.TakeDamage(damageInfo);
        }

        float reduction = Mathf.Clamp01(defense.Defense.damageReduction);

        float blockedDamage = damageInfo.Amount * reduction;

        float remainingDamage = damageInfo.Amount - blockedDamage;

        float knockbackMultiplaier = 1f - reduction;

        DamageInfo reducedDamage = new DamageInfo(remainingDamage, damageInfo.Source, damageInfo.HitPosition, damageInfo.Direction, damageInfo.KnockbackForce * knockbackMultiplaier, HitReactionType.None);

        bool processed = remainingDamage <= 0f || base.TakeDamage(reducedDamage);

        if (processed && blockedDamage > 0f)
        {
            OnBlocked?.Invoke(damageInfo, blockedDamage);
        }

        return processed;
    }

    private bool CanBlockAttack(DamageInfo damageInfo, DefenseData defense)
    {
        if (defense.blockAngle >= 360f)
            return true;

        Vector3 incomingDirection = - damageInfo.Direction;

        incomingDirection.y = 0f;

        if (incomingDirection.sqrMagnitude < 0.0001f)
            return false;

        Vector3 forward = transform.forward;
        forward.y = 0f;

        float angle = Vector3.Angle(forward, incomingDirection);

        return angle <= defense.blockAngle * 0.5f;
    }
}
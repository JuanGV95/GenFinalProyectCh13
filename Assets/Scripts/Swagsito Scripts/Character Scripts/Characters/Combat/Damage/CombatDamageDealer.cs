using UnityEngine;

[RequireComponent(typeof(HeroCombatHitDetector))]
[RequireComponent(typeof(CombatTarget))]
[DisallowMultipleComponent]
public class CombatDamageDealer : MonoBehaviour
{
    private HeroCombatHitDetector hitDetector;

    private CombatTarget owner;

    private void Awake()
    {
        hitDetector = GetComponent<HeroCombatHitDetector>();

        owner = GetComponent<CombatTarget>();
    }

    private void OnEnable()
    {
        hitDetector.OnHitDetected += HandleHit;
    }

    private void OnDisable()
    {
        hitDetector.OnHitDetected -= HandleHit;
    }

    private void HandleHit(AttackData attack, Hurtbox hurtbox)
    {
        if (attack == null || hurtbox == null)
            return;

        CombatTarget target = hurtbox.Owner;

        if (target == null || target == owner)
            return;

        float finalDamage = attack.damage * hurtbox.DamageMultiplier;

        Vector3 direction = target.transform.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = transform.forward;
        }

        DamageInfo damageInfo = new DamageInfo(finalDamage, owner, hurtbox.transform.position, direction, attack.knockbackForce, attack.hitReaction, attack.knockbackVerticalForce, attack.knockbackDuration);

        target.TryReceiveDamage(damageInfo);
    }
}
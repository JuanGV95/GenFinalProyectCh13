using UnityEngine;

[RequireComponent(typeof(HeroCombatHitDetector))]
public class CombatImpactDebugger : MonoBehaviour
{
    private HeroCombatHitDetector hitDetector;

    private void Awake()
    {
        hitDetector = GetComponent<HeroCombatHitDetector>();
    }

    private void OnEnable()
    {
        hitDetector.OnHitDetected += HandleHit;
    }

    private void OnDisable()
    {
        hitDetector.OnHitDetected -= HandleHit;
    }

    private void HandleHit(
        AttackData attack,
        Hurtbox hurtbox)
    {
        Debug.Log(
            $"[Combat Hit] " +
            $"Attack: {attack.actionName} | " +
            $"Target: {hurtbox.Owner.name} | " +
            $"Hurtbox: {hurtbox.name} | " +
            $"Potential Damage: " +
            $"{attack.damage * hurtbox.DamageMultiplier}",
            this);
    }
}
using UnityEngine;

[RequireComponent(typeof(HeroMotor))]
[RequireComponent(typeof(HeroHealth))]
[DisallowMultipleComponent]
public class HeroKnockbackHandler : MonoBehaviour
{
    [Header("Knockback Resistance")]

    [SerializeField, Range(0f, 1f)]
    private float horizontalResistance = 0f;

    [SerializeField, Range(0f, 1f)]
    private float verticalResistance = 0f;

    private HeroMotor motor;
    private HeroHealth health;

    private void Awake()
    {
        motor = GetComponent<HeroMotor>();
        health = GetComponent<HeroHealth>();
    }

    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
    }

    private void HandleDamage(
        DamageInfo damageInfo,
        float appliedDamage)
    {
        if (!health.IsAlive || appliedDamage <= 0f)
            return;

        Vector3 horizontalDirection =
            damageInfo.Direction;

        horizontalDirection.y = 0f;
        horizontalDirection.Normalize();

        float horizontalForce =
            Mathf.Max(0f, damageInfo.KnockbackForce) *
            (1f - Mathf.Clamp01(horizontalResistance));

        float verticalForce =
            Mathf.Max(0f, damageInfo.KnockbackVerticalForce) *
            (1f - Mathf.Clamp01(verticalResistance));

        Vector3 velocityChange =
            horizontalDirection * horizontalForce +
            Vector3.up * verticalForce;

        motor.ApplyKnockback(
            velocityChange,
            damageInfo.KnockbackDuration);
    }
}
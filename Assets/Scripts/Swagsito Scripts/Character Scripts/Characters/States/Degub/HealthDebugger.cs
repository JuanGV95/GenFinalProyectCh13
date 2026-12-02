using UnityEngine;

[RequireComponent(typeof(HealthSystem))]
public class HealthDebugger : MonoBehaviour
{
    private HealthSystem health;

    private void Awake()
    {
        health = GetComponent<HealthSystem>();
    }

    private void OnEnable()
    {
        health.OnHealthChanged += HandleHealthChanged;
        health.OnDamaged += HandleDamage;
        health.OnHealed += HandleHealing;
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnHealthChanged -= HandleHealthChanged;
        health.OnDamaged -= HandleDamage;
        health.OnHealed -= HandleHealing;
        health.OnDeath -= HandleDeath;
    }

    private void HandleHealthChanged(float current, float max)
    {
        Debug.Log(
            $"[Health] {name}: {current:F1}/{max:F1}", this);
    }

    private void HandleDamage(DamageInfo info, float damage)
    {
        Debug.Log(
            $"[Damage] {name} received {damage:F1} damage.",
            this);
    }

    private void HandleHealing(float amount)
    {
        Debug.Log(
            $"[Healing] {name} recovered {amount:F1} HP.",
            this);
    }

    private void HandleDeath(DamageInfo info)
    {
        Debug.Log($"[Death] {name} has died.", this);
    }

    [ContextMenu("Test Heal")]
    private void TestHeal()
    {
        health.Heal(25f);
    }
}
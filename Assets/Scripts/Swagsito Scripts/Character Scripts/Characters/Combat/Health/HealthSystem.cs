using System;
using UnityEngine;

[DisallowMultipleComponent]
public class HealthSystem : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]

    [SerializeField] private float maxHealth = 100f;

    public float MaxHealth => maxHealth;

    public float CurrentHealth { get; private set; }

    public bool IsAlive => CurrentHealth > 0f;

    public float NormalizedHealth => CurrentHealth / MaxHealth;

    public event Action<float, float> OnHealthChanged;

    public event Action<DamageInfo, float> OnDamaged;

    public event Action<float> OnHealed;

    public event Action<DamageInfo> OnDeath;

    protected virtual void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        CurrentHealth = MaxHealth;
    }

    public virtual bool TakeDamage(DamageInfo damageInfo)
    {
        if (!IsAlive || !isActiveAndEnabled || damageInfo.Amount <= 0f || float.IsNaN(damageInfo.Amount) || float.IsInfinity(damageInfo.Amount))
        {
            return false;
        }

        float previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Max(
            0f,
            CurrentHealth - damageInfo.Amount);

        float appliedDamage = previousHealth - CurrentHealth;

        bool hasDied = !IsAlive;

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        OnDamaged?.Invoke(damageInfo, appliedDamage);

        if (hasDied)
        {
            OnDeath?.Invoke(damageInfo);
        }

        return true;
    }

    public virtual float Heal(float amount)
    {
        if (!IsAlive || !isActiveAndEnabled || amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount))
        {
            return 0f;
        }

        float previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);

        float appliedHealing = CurrentHealth - previousHealth;

        if (appliedHealing > 0f)
        {
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

            OnHealed?.Invoke(appliedHealing);
        }

        return appliedHealing;
    }
}
using System;
using UnityEngine;

[DisallowMultipleComponent]
public class HeroResourcePool : MonoBehaviour
{
    [Header("Resource Settings")]

    [SerializeField, Min(1f)] private float maxResource = 100f;

    [SerializeField, Min(0f)] private float regenerationRate = 5f;

    public float MaxResource => maxResource;

    public float CurrentResource { get; private set; }

    public float NormalizedResource => CurrentResource / MaxResource;

    public event Action<float, float> OnResourceChanged;

    private void Awake()
    {
        maxResource = Mathf.Max(1f, maxResource);

        CurrentResource = MaxResource;
    }

    public bool CanSpend(float amount)
    {
        return isActiveAndEnabled && amount >= 0f && CurrentResource >= amount;
    }

    public bool TrySpend(float amount)
    {
        if (!CanSpend(amount))
            return false;

        if (amount == 0f)
            return true;

        CurrentResource -= amount;

        NotifyResourceChanged();

        return true;
    }

    public float Restore(float amount)
    {
        if (amount <= 0f || !isActiveAndEnabled)
            return 0f;

        float previousResource = CurrentResource;

        CurrentResource = Mathf.Min(MaxResource, CurrentResource + amount);

        float restoredAmount = CurrentResource - previousResource;

        if (restoredAmount > 0f)
            NotifyResourceChanged();

        return restoredAmount;
    }

    public void Tick(float deltaTime)
    {
        if (regenerationRate <= 0f)
            return;

        if (CurrentResource >= MaxResource)
            return;

        Restore(regenerationRate * deltaTime);
    }

    private void NotifyResourceChanged()
    {
        OnResourceChanged?.Invoke(CurrentResource, MaxResource);
    }
}
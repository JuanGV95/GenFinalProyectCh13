using UnityEngine;

[RequireComponent(typeof(HeroHealth))]
public class DefenseDebugger : MonoBehaviour
{
    private HeroHealth health;

    private void Awake()
    {
        health = GetComponent<HeroHealth>();
    }

    private void OnEnable()
    {
        health.OnBlocked += HandleBlocked;
    }

    private void OnDisable()
    {
        health.OnBlocked -= HandleBlocked;
    }

    private void HandleBlocked(
        DamageInfo info,
        float blockedDamage)
    {
        Debug.Log(
            $"[Defense] " +
            $"Incoming: {info.Amount:F1} | " +
            $"Blocked: {blockedDamage:F1} | " +
            $"Remaining: {info.Amount - blockedDamage:F1}",
            this);
    }
}
using UnityEngine;

[RequireComponent(typeof(HeroController))]
[RequireComponent(typeof(HeroHealth))]
[DisallowMultipleComponent]
public class HeroDeathHandler : MonoBehaviour
{
    [SerializeField] private ActionData deathData;

    private HeroController hero;
    private HeroHealth health;

    private DeathState deathState;

    private bool initialized;

    private void Awake()
    {
        hero = GetComponent<HeroController>();
        health = GetComponent<HeroHealth>();
    }

    private void Start()
    {
        deathState = new DeathState(
            hero.Context,
            deathData);

        initialized = true;

        Subscribe();
    }

    private void OnEnable()
    {
        if (initialized)
            Subscribe();
    }

    private void OnDisable()
    {
        if (initialized)
            health.OnDeath -= HandleDeath;
    }

    private void Subscribe()
    {
        health.OnDeath += HandleDeath;
    }

    private void HandleDeath(DamageInfo damageInfo)
    {
        hero.Context.ActionResolver
            .TryStartDeath(deathState);
    }
}
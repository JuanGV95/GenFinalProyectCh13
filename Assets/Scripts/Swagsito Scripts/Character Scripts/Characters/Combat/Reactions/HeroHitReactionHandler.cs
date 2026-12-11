using UnityEngine;

[RequireComponent(typeof(HeroController))]
[RequireComponent(typeof(HeroHealth))]
[DisallowMultipleComponent]
public class HeroHitReactionHandler : MonoBehaviour
{
    [Header("Reaction Data")]

    [SerializeField] private ActionData flinchData;

    [SerializeField] private ActionData staggerData;

    private HeroController hero;
    private HeroHealth health;

    private HitReactionState flinchState;
    private HitReactionState staggerState;

    private bool initialized;

    private void Awake()
    {
        hero = GetComponent<HeroController>();
        health = GetComponent<HeroHealth>();
    }

    private void Start()
    {
        flinchState = new HitReactionState(hero.Context, flinchData, HitReactionType.Flinch);

        staggerState = new HitReactionState(hero.Context, staggerData, HitReactionType.Stagger);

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
            health.OnDamaged -= HandleDamage;
    }

    private void Subscribe()
    {
        health.OnDamaged += HandleDamage;
    }

    private void HandleDamage(DamageInfo damageInfo, float appliedDamage)
    {
        if (!health.IsAlive || appliedDamage <= 0f)
            return;

        HitReactionState reaction = damageInfo.Reaction switch
            {
                HitReactionType.Flinch => flinchState,
                HitReactionType.Stagger => staggerState,
                _ => null
            };

        if (reaction == null)
            return;

        hero.Context.ActionResolver.TryStartHitReaction(reaction);
    }
}
using UnityEngine;

[RequireComponent(typeof(HeroController))]
[DisallowMultipleComponent]
public class HeroCombatVFX : MonoBehaviour
{
    private AttackTrail[] trails;

    private AttackState primaryAttack;
    private AttackState heavyAttack;

    private bool initialized;

    private void Awake()
    {
        trails = GetComponentsInChildren<AttackTrail>(true);
    }

    private void Start()
    {
        HeroController hero = GetComponent<HeroController>();

        primaryAttack = hero.Context.ActionStates.PrimaryAttack;
        heavyAttack = hero.Context.ActionStates.HeavyAttack;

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
            Unsubscribe();

        StopAllTrails(true);
    }

    private void Subscribe()
    {
        primaryAttack.OnPhaseChanged += HandlePrimaryPhase;
        heavyAttack.OnPhaseChanged += HandleHeavyPhase;
    }

    private void Unsubscribe()
    {
        primaryAttack.OnPhaseChanged -= HandlePrimaryPhase;
        heavyAttack.OnPhaseChanged -= HandleHeavyPhase;
    }

    private void HandlePrimaryPhase(AttackPhase phase)
    {
        HandleAttackPhase(primaryAttack.Attack, phase);
    }

    private void HandleHeavyPhase(AttackPhase phase)
    {
        HandleAttackPhase(heavyAttack.Attack, phase);
    }

    private void HandleAttackPhase(AttackData attack, AttackPhase phase)
    {
        if (phase == AttackPhase.None)
        {
            StopAllTrails();
            return;
        }

        if (attack == null)
            return;

        if (phase == attack.trailStopPhase)
        {
            StopAllTrails();
            return;
        }

        if (phase == attack.trailStartPhase)
        {
            PlayTrails(attack.trailSlots);
        }
    }

    private void PlayTrails(HitboxSlot slots)
    {
        foreach (AttackTrail trail in trails)
        {
            if (trail == null)
                continue;

            if ((trail.Slot & slots) != 0)
            {
                trail.PlayTrail();
            }
        }
    }

    private void StopAllTrails(bool clear = false)
    {
        if (trails == null)
            return;

        foreach (AttackTrail trail in trails)
        {
            if (trail != null)
                trail.StopTrail(clear);
        }
    }
}
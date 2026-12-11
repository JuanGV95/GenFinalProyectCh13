using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HeroController))]
[RequireComponent(typeof(CombatTarget))]
[DisallowMultipleComponent]
public class HeroCombatHitDetector : MonoBehaviour
{
    [Header("Detection")]

    [SerializeField] private LayerMask hurtboxMask;

    private CombatTarget owner;

    private AttackHitbox[] hitboxes;

    private AttackState primaryAttack;
    private AttackState heavyAttack;
    private AttackState activeAttack;

    private bool initialized;

    private readonly HashSet<CombatTarget> hitTargets = new();

    public event Action<AttackData, Hurtbox> OnHitDetected;

    private void Awake()
    {
        owner = GetComponent<CombatTarget>();

        hitboxes = GetComponentsInChildren<AttackHitbox>(true);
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

        activeAttack = null;
        hitTargets.Clear();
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
        HandlePhaseChanged(primaryAttack, phase);
    }

    private void HandleHeavyPhase(AttackPhase phase)
    {
        HandlePhaseChanged(heavyAttack, phase);
    }

    private void HandlePhaseChanged(AttackState source, AttackPhase phase)
    {
        if (phase == AttackPhase.Active)
        {
            activeAttack = source;
            hitTargets.Clear();
        }
        else if (activeAttack == source)
        {
            activeAttack = null;
        }
    }

    private void LateUpdate()
    {
        if (activeAttack == null)
            return;

        AttackData attack = activeAttack.Attack;

        if (attack == null)
            return;

        Physics.SyncTransforms();

        foreach (AttackHitbox hitbox in hitboxes)
        {
            if (hitbox == null || !hitbox.isActiveAndEnabled)
                continue;

            if (hitbox.Slot == HitboxSlot.None)
                continue;

            if ((hitbox.Slot & attack.hitboxSlots) == 0)
                continue;

            DetectHits(hitbox, attack);
        }
    }

    private void DetectHits(AttackHitbox hitbox, AttackData attack)
    {
        Collider[] hits = hitbox.DetectHits(hurtboxMask);

        foreach (Collider hit in hits)
        {
            if (!hit.TryGetComponent(out Hurtbox hurtbox))
                continue;

            if (!hurtbox.isActiveAndEnabled)
                continue;

            CombatTarget target = hurtbox.Owner;

            if (target == null || target == owner)
                continue;

            if (!hitTargets.Add(target))
                continue;

            OnHitDetected?.Invoke(attack, hurtbox);
        }
    }
}
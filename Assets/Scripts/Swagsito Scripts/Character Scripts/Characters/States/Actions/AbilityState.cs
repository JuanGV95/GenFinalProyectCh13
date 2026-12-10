using System.Collections.Generic;
using UnityEngine;

public class AbilityState : ActionState
{
    private readonly AbilityRuntime ability;

    private float elapsedTime;

    private bool effectsExecuted;
    private bool animationStarted;
    private bool activationReady;

    // Charge Settings

    private float chargeTime;
    private float recoveryTime;

    private bool chargeStarted;
    private bool chargeReleased;

    private readonly List<AbilityEffectSession> chargeSessions = new();

    public override ActionData Data => ability.Data;

    public AbilityData Ability => ability.Data;

    public AbilitySlot Slot => ability.Slot;

    public bool EffectsExecuted => effectsExecuted;

    private bool IsHeld => Ability.RequiresHeldInput;

    public bool CanActivate => ability.CanExecute() && (!IsHeld || Input.IsAbilityHeld(Slot));

    public AbilityState(HeroContext context, AbilityRuntime ability) : base(context)
    {
        this.ability = ability;
    }

    public override void EnterState()
    {
        ResetState();

        if (!CanActivate)
            return;

        if (Ability.animationScope == ActionAnimationScope.None)
        {
            activationReady = true;
            return;
        }

        animationStarted = Animation.TryPlayAction(Ability.animationScope, Ability.animationStatePath, Ability.animationTransitionDuration);

        activationReady = animationStarted;
    }

    public override void Tick(float deltaTime)
    {
        if (!activationReady)
        {
            FinishAbility();
            return;
        }

        if (Ability.IsCharged)
        {
            TickCharged(deltaTime);
            return;
        }

        TickStandard(deltaTime);
    }

    private void TickStandard(float deltaTime)
    {
        if (IsHeld && !Input.IsAbilityHeld(Slot))
        {
            FinishAbility();
            return;
        }

        float previousTime = elapsedTime;

        elapsedTime = Mathf.Min(elapsedTime + deltaTime, Ability.TotalDuration);

        if (Resolver.TryHandleActionInput())
            return;

        if (!effectsExecuted && elapsedTime >= Ability.ActivationTime)
        {
            effectsExecuted = true;

            bool executed = ability.TryExecute();

            if (Machine.CurrentState != this)
                return;

            if (!executed)
            {
                FinishAbility();
                return;
            }
        }

        if (effectsExecuted)
        {
            float activeDeltaTime = Mathf.Max(0f, elapsedTime - Mathf.Max( previousTime, Ability.ActivationTime));

            bool canContinue = ability.TickActiveEffects(activeDeltaTime);

            if (Machine.CurrentState != this)
                return;

            if (!canContinue)
            {
                FinishAbility();
                return;
            }
        }

        if (elapsedTime >= Ability.TotalDuration)
        {
            FinishAbility();
        }
    }

    // Charged Behaviour

    private void TickCharged(float deltaTime)
    {
        if (Resolver.TryHandleActionInput())
            return;

        if (chargeReleased)
        {
            TickChargeRecovery(deltaTime);
            return;
        }

        bool buttonHeld = Input.IsAbilityHeld(Slot);

        if (!buttonHeld)
        {
            if (!chargeStarted ||
                chargeTime < Ability.MinChargeTime)
            {
                FinishAbility();
                return;
            }

            ReleaseCharge();
            return;
        }

        if (!ability.CanExecute())
        {
            FinishAbility();
            return;
        }

        float previousTime = elapsedTime;

        elapsedTime += deltaTime;

        float startupTime = Mathf.Max(0f, Ability.activationTime);

        if (!chargeStarted)
        {
            if (elapsedTime < startupTime)
                return;

            BeginCharge();

            if (Machine.CurrentState != this)
                return;
        }

        float chargingDeltaTime = Mathf.Max(0f, elapsedTime - Mathf.Max( previousTime, startupTime));

        chargeTime = Mathf.Min(chargeTime + chargingDeltaTime, Ability.MaxChargeTime);

        float progress = chargeTime / Ability.MaxChargeTime;

        ability.SetChargeState(true, progress);

        if (Machine.CurrentState != this)
            return;

        UpdateChargeEffects(chargingDeltaTime, progress);

        if (Machine.CurrentState != this)
            return;

        if (Ability.autoReleaseAtMaxCharge && chargeTime >= Ability.MaxChargeTime)
        {
            ReleaseCharge();
        }
    }

    private void BeginCharge()
    {
        chargeStarted = true;

        ability.SetChargeState(true, 0f);

        if (Machine.CurrentState != this)
            return;

        if (Ability.ChargeEffects == null)
            return;

        foreach (AbilityEffect effect in Ability.ChargeEffects)
        {
            if (effect == null)
                continue;

            AbilityEffectSession session = effect.CreateSession(Context);

            if (session == null)
                continue;

            chargeSessions.Add(session);

            session.Begin();

            if (Machine.CurrentState != this)
                return;

            session.SetChargeProgress(0f);

            if (Machine.CurrentState != this)
                return;
        }
    }

    private void UpdateChargeEffects(float deltaTime, float progress)
    {
        for (int i = 0; i < chargeSessions.Count; i++)
        {
            AbilityEffectSession session = chargeSessions[i];

            session.SetChargeProgress(progress);

            if (Machine.CurrentState != this)
                return;

            session.Tick(deltaTime);

            if (Machine.CurrentState != this)
                return;
        }
    }

    private void ReleaseCharge()
    {
        if (chargeReleased)
            return;

        float powerMultiplier = Ability.GetChargeMultiplier(chargeTime);

        chargeReleased = true;
        recoveryTime = 0f;

        EndChargeEffects();

        if (Machine.CurrentState != this)
            return;

        effectsExecuted = true;

        bool executed = ability.TryExecute(powerMultiplier);

        if (Machine.CurrentState != this)
            return;

        if (!executed)
        {
            FinishAbility();
            return;
        }

        if (Ability.ChargeRecoveryDuration <= 0f)
        {
            FinishAbility();
        }
    }

    private void TickChargeRecovery(float deltaTime)
    {
        recoveryTime = Mathf.Min(recoveryTime + deltaTime, Ability.ChargeRecoveryDuration);

        bool canContinue = ability.TickActiveEffects(deltaTime);

        if (Machine.CurrentState != this)
            return;

        if (!canContinue || recoveryTime >= Ability.ChargeRecoveryDuration)
        {
            FinishAbility();
        }
    }

    private void EndChargeEffects()
    {
        for (int i = chargeSessions.Count - 1; i >= 0; i--)
        {
            AbilityEffectSession session = chargeSessions[i];

            chargeSessions.RemoveAt(i);

            session.End();
        }

        ability.SetChargeState(false, 0f);
    }

    private void FinishAbility()
    {
        ReturnToNeutral();

        Resolver.TryHandleActionInput();
    }

    private void ResetState()
    {
        elapsedTime = 0f;

        chargeTime = 0f;
        recoveryTime = 0f;

        effectsExecuted = false;
        animationStarted = false;
        activationReady = false;

        chargeStarted = false;
        chargeReleased = false;
    }

    public override void ExitState()
    {
        EndChargeEffects();

        ability.EndActiveEffects();

        if (animationStarted)
            Animation.StopAction();

        ResetState();
    }
}
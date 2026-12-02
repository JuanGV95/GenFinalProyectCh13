using System;
using UnityEngine;

public class AttackState : ActionState
{
    private readonly AttackData attackData;
    private float elapsedTime;
    private bool animationStarted;

    public float NormalizedTime => IsConfigured ? Mathf.Clamp01(elapsedTime / Attack.TotalDuration) : 0f;
    public bool IsComboWindowOpen => animationStarted && Attack.comboWindow != null && Attack.comboWindow.IsOpen(NormalizedTime);

    public bool IsCancelWindowOpen => animationStarted && Attack.cancelWindow != null && Attack.cancelWindow.IsOpen(NormalizedTime);
    public override ActionData Data => Attack;

    public virtual AttackData Attack => attackData;

    public AttackPhase CurrentPhase { get; private set; }

    public float ElapsedTime => elapsedTime;

    public bool IsConfigured => Attack != null;

    public event Action<AttackPhase> OnPhaseChanged;

    public AttackState(HeroContext context, AttackData attackData) : base(context)
    {
        this.attackData = attackData;
    }

    public override void EnterState()
    {
        elapsedTime = 0f;

        animationStarted = IsConfigured && Animation.TryPlayAction(Attack.animationScope, Attack.animationStatePath, Attack.animationTransitionDuration);

        if (!animationStarted)
            return;

        SetPhase(AttackPhase.Startup);
        UpdateAttackPhase();
    }

    public override void Tick(float deltaTime)
    {
        if (!animationStarted)
        {
            ReturnToNeutral();
            return;
        }

        elapsedTime += deltaTime;

        UpdateAttackPhase();

        if (Resolver.TryHandleActionInput()) return;

        if (TryContinueAttack()) return;

        if (elapsedTime >= Attack.TotalDuration)
        {
            OnAttackCompleted();
        }
    }

    private void UpdateAttackPhase()
    {
        float activeStart = Attack.StartupDuration;

        float recoveryStart = activeStart + Attack.ActiveDuration;

        if (CurrentPhase == AttackPhase.Startup && elapsedTime >= activeStart)
        {
            SetPhase(AttackPhase.Active);
        }

        if (CurrentPhase == AttackPhase.Active && elapsedTime >= recoveryStart)
        {
            SetPhase(AttackPhase.Recovery);
        }
    }

    private void SetPhase(AttackPhase nextPhase)
    {
        if (CurrentPhase == nextPhase)
            return;

        CurrentPhase = nextPhase;

        OnPhaseChanged?.Invoke(CurrentPhase);
    }

    protected virtual void OnAttackCompleted()
    {
        ReturnToNeutral();

        Resolver.TryHandleActionInput();
    }
    public override void ExitState()
    {
        SetPhase(AttackPhase.None);

        if (animationStarted)
            Animation.StopAction();

        animationStarted = false;
        elapsedTime = 0f;
    }
    protected virtual bool TryContinueAttack()
    {
        return false;
    }
}
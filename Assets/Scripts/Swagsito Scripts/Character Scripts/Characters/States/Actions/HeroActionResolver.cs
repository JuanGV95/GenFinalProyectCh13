using UnityEngine;

public class HeroActionResolver
{
    private readonly HeroContext context;
    private InputBuffer Buffer => context.InputBuffer;
    public HeroActionResolver(HeroContext context)
    {
        this.context = context;
    }

    public ActionState CurrentAction => context.ActionsMachine.CurrentState as ActionState;

    private ActionRules CurrentRules => CurrentAction?.Rules;

    public float MovementMultiplier => Mathf.Clamp01(CurrentRules?.movementMultiplier ?? 1f);

    public bool CanRotate => CurrentRules?.allowRotation ?? true;

    public bool CanJump => CurrentRules?.allowJump ?? true;

    public bool CanSprint => CurrentRules?.allowSprint ?? true;

    public bool CanStartAction(ActionState nextAction)
    {
        if (nextAction == null || nextAction == CurrentAction)
            return false;

        if (!CanStartInEnvironment(nextAction.Data))
            return false;

        if (CurrentRules == null)
            return true;

        if (!CurrentRules.canBeInterrupted)
            return false;

        if (CurrentAction is AttackState attack && !attack.IsComboWindowOpen) return false;

        return nextAction.Rules.priority > CurrentRules.priority;
    }

    public bool TryStartAction(ActionState nextAction)
    {
        if (!CanStartAction(nextAction))
            return false;

        context.ActionsMachine.ChangeState(nextAction);

        return true;
    }

    public bool TryHandleActionInput()
    {
        ActionState primary = context.ActionStates.PrimaryAttack;
        ActionState heavy = context.ActionStates.HeavyAttack;
        ActionState defense = context.ActionStates.Defense;

        bool canStartPrimary = Buffer.HasInput(BufferedInput.PrimaryAttack) && CanStartAction(primary);

        bool canStartHeavy = Buffer.HasInput(BufferedInput.HeavyAttack) && CanStartAction(heavy);

        bool canStartDefense = context.Input.DefenseHeld && CanStartAction(defense);

        if (canStartDefense && (!canStartPrimary || defense.Rules.priority >= primary.Rules.priority) && (!canStartHeavy || defense.Rules.priority >= heavy.Rules.priority))
        {
            return TryStartAction(defense);
        }

        if (canStartHeavy && (!canStartPrimary || heavy.Rules.priority >= primary.Rules.priority))
        {
            return TryStartBufferedAction(BufferedInput.HeavyAttack, heavy);
        }

        if (canStartPrimary)
        {
            return TryStartBufferedAction(BufferedInput.PrimaryAttack, primary);
        }

        return false;
    }

    private bool TryStartBufferedAction(BufferedInput input, ActionState action)
    {
        if (!CanStartAction(action))
            return false;

        if (!Buffer.TryConsume(input))
            return false;

        context.ActionsMachine.ChangeState(action);

        return true;
    }

    public bool CanStartInEnvironment(ActionData action)
    {
        if (action == null || action.rules == null)
            return false;

        bool isAirborne = !context.Motor.IsGrounded || context.Motor.IsJumpPending || context.LocomotionMachine.CurrentState is AirborneState;

        return action.rules.allowInAir || !isAirborne;
    }
}
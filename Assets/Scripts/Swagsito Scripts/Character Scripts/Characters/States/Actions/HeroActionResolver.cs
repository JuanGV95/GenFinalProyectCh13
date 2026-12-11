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
        if (CurrentAction is DeathState || CurrentAction is HitReactionState)
        {
            return false;
        }

        if (nextAction == null || nextAction == CurrentAction)
        {
            return false;
        }

        if (nextAction is AbilityState ability && !ability.CanActivate)
        {
            return false;
        }

        if (!CanStartInEnvironment(nextAction.Data))
            return false;

        if (CurrentRules == null)
            return true;

        if (!CurrentRules.canBeInterrupted)
            return false;

        if (CurrentAction is AttackState attack && !attack.IsCancelWindowOpen)
        {
            return false;
        }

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
        ActionState bestAction = null;
        BufferedInput? bestInput = null;

        if (context.Input.DefenseHeld)
        {
            ConsiderAction(context.ActionStates.Defense, null, ref bestAction, ref bestInput);
        }

        ConsiderAction( context.ActionStates.HeavyAttack, BufferedInput.HeavyAttack, ref bestAction, ref bestInput);

        ConsiderAction(context.ActionStates.PrimaryAttack, BufferedInput.PrimaryAttack, ref bestAction, ref bestInput);

        HeroAbilityLoadout loadout = context.Hero.AbilityLoadout;

        if (loadout != null)
        {
            ConsiderAction(loadout.GetAbilityState(AbilitySlot.Ability1), BufferedInput.Ability1, ref bestAction, ref bestInput);

            ConsiderAction(loadout.GetAbilityState(AbilitySlot.Ability2), BufferedInput.Ability2, ref bestAction, ref bestInput);

            ConsiderAction(loadout.GetAbilityState(AbilitySlot.Ability3), BufferedInput.Ability3, ref bestAction, ref bestInput);
        }

        if (bestAction == null)
            return false;

        if (bestInput.HasValue)
        {
            return TryStartBufferedAction(bestInput.Value, bestAction);
        }

        return TryStartAction(bestAction);
    }

    public bool TryStartHitReaction(HitReactionState reaction)
    {

        if ((CurrentAction is DeathState))
        {
            return false;   
        }
        if (reaction == null || reaction.Data == null)
            return false;

        if (reaction.Reaction == HitReactionType.None)
            return false;

        if (CurrentAction is HitReactionState currentReaction)
        {
            if ((int)reaction.Reaction <=
                (int)currentReaction.Reaction)
            {
                return false;
            }
        }

        HitReactionType resistance = CurrentRules?.reactionResistance ?? HitReactionType.None;

        if ((int)reaction.Reaction <= (int)resistance)
            return false;

        context.ActionsMachine.ChangeState(reaction);

        return true;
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

    public bool TryStartDeath(DeathState deathState)
    {
        if (deathState == null)
            return false;

        if (CurrentAction is DeathState)
            return false;

        context.ActionsMachine.ChangeState(deathState);

        return true;
    }

    public bool CanStartInEnvironment(ActionData action)
    {
        if (action == null || action.rules == null)
            return false;

        bool isAirborne = !context.Motor.IsGrounded || context.Motor.IsJumpPending || context.LocomotionMachine.CurrentState is AirborneState;

        return action.rules.allowInAir || !isAirborne;
    }
    private void ConsiderAction(ActionState candidate, BufferedInput? bufferedInput, ref ActionState bestAction, ref BufferedInput? bestInput)
    {
        if (bufferedInput.HasValue && !Buffer.HasInput(bufferedInput.Value))
        {
            return;
        }

        if (!CanStartAction(candidate))
            return;

        if (bestAction != null && candidate.Rules.priority <= bestAction.Rules.priority)
        {
            return;
        }

        bestAction = candidate;
        bestInput = bufferedInput;
    }
}
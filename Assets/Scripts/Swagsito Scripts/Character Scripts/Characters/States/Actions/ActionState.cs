public abstract class ActionState : HeroState
{
    protected HeroInputReader Input => Context.Input;

    protected HeroAnimationController Animation => Context.AnimController;

    protected ActionStates States => Context.ActionStates;

    protected HeroActionResolver Resolver => Context.ActionResolver;

    public virtual ActionData Data => null;

    public ActionRules Rules => Data?.rules;

    protected ActionState(HeroContext context) : base(context, context.ActionsMachine)
    {
    }

    protected void ReturnToNeutral()
    {
        Machine.ChangeState(States.Neutral);
    }
}
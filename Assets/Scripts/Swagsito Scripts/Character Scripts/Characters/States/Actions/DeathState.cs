public class DeathState : ActionState
{
    private readonly ActionData deathData;

    public override ActionData Data => deathData;

    public DeathState(HeroContext context, ActionData deathData) : base(context)
    {
        this.deathData = deathData;
    }

    public override void EnterState()
    {
        Context.InputBuffer.Clear();

        Context.Motor.SetMotorEnabled(false);

        if (Data == null)
            return;

        Animation.TryPlayAction(Data.animationScope, Data.animationStatePath, Data.animationTransitionDuration);
    }

    public override void Tick(float deltaTime)
    {
    }

    public override void ExitState()
    {
        Animation.StopAction();
    }
}
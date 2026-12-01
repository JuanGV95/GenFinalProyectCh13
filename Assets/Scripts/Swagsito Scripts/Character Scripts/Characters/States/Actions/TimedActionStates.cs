public class TimedActionState : ActionState
{
    private readonly ActionData actionData;

    private float elapsedTime;
    private bool animationStarted;

    public override ActionData Data => actionData;

    public bool IsConfigured => actionData != null;

    public float ElapsedTime => elapsedTime;

    public TimedActionState(HeroContext context, ActionData data) : base(context)
    {
        actionData = data;
    }

    public override void EnterState()
    {
        elapsedTime = 0f;

        animationStarted = IsConfigured && Animation.TryPlayAction( Data.animationScope, Data.animationStatePath, Data.animationTransitionDuration);
    }

    public override void Tick(float deltaTime)
    {
        if (!animationStarted)
        {
            ReturnToNeutral();
            return;
        }

        elapsedTime += deltaTime;

        if (elapsedTime >= Data.duration)
        {
            ReturnToNeutral();
            Resolver.TryHandleActionInput();
        }

        if (Resolver.TryHandleActionInput()) return;
    }

    public override void ExitState()
    {
        if (animationStarted)
            Animation.StopAction();

        animationStarted = false;
    }
}
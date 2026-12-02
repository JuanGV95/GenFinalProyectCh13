public class DefenseState : ActionState
{
    private readonly DefenseData defenseData;

    private bool animationStarted;

    public override ActionData Data => defenseData;

    public DefenseData Defense => defenseData;

    public bool IsBlocking =>
        animationStarted && Input.DefenseHeld;

    public DefenseState(
        HeroContext context,
        DefenseData defenseData) : base(context)
    {
        this.defenseData = defenseData;
    }

    public override void EnterState()
    {
        animationStarted = Defense != null && Animation.TryPlayAction(Defense.animationScope, Defense.animationStatePath, Defense.animationTransitionDuration);
    }

    public override void Tick(float deltaTime)
    {
        if (!animationStarted || !Input.DefenseHeld || !Resolver.CanStartInEnvironment(Defense))
        {
            ReturnToNeutral();

            Resolver.TryHandleActionInput();

            return;
        }

        Resolver.TryHandleActionInput();
    }

    public override void ExitState()
    {
        if (animationStarted)
            Animation.StopAction();

        animationStarted = false;
    }
}
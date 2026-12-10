using UnityEngine;

public class HitReactionState : ActionState
{
    private readonly ActionData reactionData;

    private float elapsedTime;

    private bool animationStarted;

    public override ActionData Data => reactionData;

    public HitReactionType Reaction { get; }

    public HitReactionState(HeroContext context, ActionData reactionData, HitReactionType reaction) : base(context)
    {
        this.reactionData = reactionData;
        Reaction = reaction;
    }

    public override void EnterState()
    {
        elapsedTime = 0f;

        Context.InputBuffer.Clear();

        animationStarted = Animation.TryPlayAction(Data.animationScope, Data.animationStatePath, Data.animationTransitionDuration);
    }

    public override void Tick(float deltaTime)
    {
        elapsedTime += deltaTime;

        if (elapsedTime >= Mathf.Max(0.01f, Data.duration))
        {
            ReturnToNeutral();

            Resolver.TryHandleActionInput();
        }
    }

    public override void ExitState()
    {
        if (animationStarted)
            Animation.StopAction();

        animationStarted = false;
        elapsedTime = 0f;
    }
}
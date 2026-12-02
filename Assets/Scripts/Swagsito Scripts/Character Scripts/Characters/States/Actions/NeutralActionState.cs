using UnityEngine;
using static UnityEditor.VersionControl.Asset;

public class NeutralActionState : ActionState
{
    public NeutralActionState(HeroContext context) : base(context)
    {
    }

    public override void Tick(float deltaTime)
    {
        Resolver.TryHandleActionInput();
    }
}
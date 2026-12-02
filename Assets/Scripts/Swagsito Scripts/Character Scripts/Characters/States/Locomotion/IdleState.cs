using UnityEngine;

public class IdleState : GroundedState
{
    protected override float Speed => 0f;

    public IdleState(HeroContext context)
        : base(context)
    {
    }
}

using UnityEngine;

public static class HeroAnimationParameters
{
    public static readonly int MoveX =
        Animator.StringToHash("MoveX");

    public static readonly int MoveY =
        Animator.StringToHash("MoveY");

    public static readonly int Speed =
        Animator.StringToHash("Speed");

    public static readonly int LocomotionPhase = Animator.StringToHash("LocomotionPhase");

    public static readonly int VerticalVelocity = Animator.StringToHash("VerticalVelocity");
}
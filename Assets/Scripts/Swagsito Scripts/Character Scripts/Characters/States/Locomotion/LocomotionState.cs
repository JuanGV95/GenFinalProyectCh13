using Unity.VisualScripting;
using UnityEngine;

public abstract class LocomotionState : HeroState
{
    protected HeroMotor Motor => Context.Motor;
    protected HeroInputReader Input => Context.Input;
    protected MovementData Data => Motor.Data;
    protected HeroActionResolver Resolver => Context.ActionResolver;

    protected LocomotionStates States => Context.LocomotionStates;

    protected LocomotionState(HeroContext context) : base(context, context.LocomotionMachine)
    {
    }

    protected void Move(float speed)
    {
        Vector3 direction = MovementUtility.GetCameraRelativeDirection(Input.MoveInput, Context.CameraTransform);

        float finalSpeed = speed * Resolver.MovementMultiplier;

        Motor.SetMovement(direction, finalSpeed);

        UpdateFacing();
    }

    protected void UpdateFacing()
    {
        if(!Resolver.CanRotate) return;

        Motor.SetFacingDirection(Context.CameraTransform.forward);
    }
}

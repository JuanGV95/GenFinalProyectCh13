using UnityEngine;

public class HeroContext
{
    public HeroController Hero { get; }
    public LocomotionStates LocomotionStates { get; }
    public ActionStates ActionStates { get; }
    public HeroAnimationController AnimController{ get; }
    public HeroActionResolver ActionResolver { get; }
    public HeroInputReader Input { get; }
    public InputBuffer InputBuffer { get; }
    public HeroMotor Motor { get; }
    public Transform CameraTransform { get; }
    public StateMachine LocomotionMachine{ get; }
    public StateMachine ActionsMachine { get; }
    public HeroContext(HeroController hero, HeroInputReader input, HeroMotor motor, HeroAnimationController animController, Transform cameraTransform, StateMachine locomotionMachine, StateMachine actionsMachine, ComboData primaryCombo, AttackData heavyAttack, DefenseData defense, float inputBufferDuration)
    {
        Hero = hero;
        Input = input;
        Motor = motor;
        AnimController = animController;
        CameraTransform = cameraTransform;
        LocomotionMachine = locomotionMachine;
        ActionsMachine = actionsMachine;

        ActionStates = new ActionStates(this, primaryCombo, heavyAttack, defense);
        LocomotionStates = new LocomotionStates(this);

        InputBuffer = new InputBuffer(inputBufferDuration);

        ActionResolver = new HeroActionResolver(this);
    }
}

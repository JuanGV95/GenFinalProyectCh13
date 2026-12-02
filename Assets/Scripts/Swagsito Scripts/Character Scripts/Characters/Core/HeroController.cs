using UnityEngine;

[RequireComponent(typeof(HeroInputReader))]
[RequireComponent(typeof(HeroMotor))]
[RequireComponent(typeof(HeroAnimationController))]
public class HeroController : MonoBehaviour
{

    [SerializeField] private Transform cameraTransform;

    private HeroInputReader input;
    private HeroMotor motor;
    private HeroAnimationController animationController;
    public StateMachine LocomotionMachine { get; private set; }
    public StateMachine ActionsMachine { get; private set; }

    [Header("Action Configuration")]
    [SerializeField] private ComboData primaryAttack;

    [SerializeField] private AttackData heavyAttack;

    [SerializeField] private DefenseData defense;

    [Header("Input Buffer")]

    [SerializeField, Min(0f)] private float inputBufferDuration = 0.2f;

    public HeroContext Context { get; private set; }

    private void Awake()
    {
        input = GetComponent<HeroInputReader>();
        motor = GetComponent<HeroMotor>();

        animationController = GetComponent<HeroAnimationController>();

        LocomotionMachine = new StateMachine();
        ActionsMachine = new StateMachine();

        Context = new HeroContext(this, input, motor, animationController, cameraTransform, LocomotionMachine, ActionsMachine, primaryAttack, heavyAttack, defense, inputBufferDuration);
    }

    private void Start()
    {
        animationController.Initialize(LocomotionMachine);

        motor.RefreshGround();

        LocomotionMachine.ChangeState(motor.IsGrounded ? Context.LocomotionStates.Idle : Context.LocomotionStates.Fall);

        ActionsMachine.ChangeState(Context.ActionStates.Neutral);
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        RegisterBufferedInputs();

        ActionsMachine.Tick(deltaTime);
        LocomotionMachine.Tick(deltaTime);

        animationController.Tick(deltaTime);
    }
    private void FixedUpdate()
    {
        float fixedDeltaTime = Time.fixedDeltaTime;

        motor.RefreshGround();

        ActionsMachine.FixedTick(fixedDeltaTime);
        LocomotionMachine.FixedTick(fixedDeltaTime);

        motor.SetRotationAllowed(Context.ActionResolver.CanRotate);

        motor.FixedTick(fixedDeltaTime);
    }
    private void RegisterBufferedInputs()
    {
        if (input.AttackPressed)
        {
            Context.InputBuffer.Register(
                BufferedInput.PrimaryAttack);
        }

        if (input.Ability1Pressed)
        {
            Context.InputBuffer.Register(
                BufferedInput.HeavyAttack);
        }
    }
}

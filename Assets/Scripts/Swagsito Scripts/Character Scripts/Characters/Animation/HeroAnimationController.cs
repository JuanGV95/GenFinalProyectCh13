using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HeroMotor))]
public class HeroAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Action Layer")]
    [SerializeField, Min(0f)] private float layerFadeInTime = 0.08f;

    [SerializeField, Min(0f)] private float layerFadeOutTime = 0.12f;

    private int upperBodyLayer;
    private int fullBodyLayer;

    private bool actionLayersReady;

    public ActionAnimationScope ActiveScope { get; private set; }

    [Header("Locomotion")]
    [SerializeField, Min(0f)]
    private float movementDampTime = 0.06f;

    [SerializeField, Min(0f)]
    private float velocityDeadZone = 0.05f;

    private HeroMotor motor;
    private StateMachine locomotionMachine;

    private void Awake()
    {
        motor = GetComponent<HeroMotor>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        animator.applyRootMotion = false;

        InitializeActionLayers();
    }

    public void Initialize(StateMachine machine)
    {
        UnsubscribeFromLocomotion();

        locomotionMachine = machine;

        if (isActiveAndEnabled)
            SubscribeToLocomotion();
    }

    private void OnEnable()
    {
        SubscribeToLocomotion();
    }

    private void OnDisable()
    {
        UnsubscribeFromLocomotion();
    }

    private void InitializeActionLayers()
    {
        upperBodyLayer = animator.GetLayerIndex(HeroAnimationLayers.UpperBody);

        fullBodyLayer = animator.GetLayerIndex(HeroAnimationLayers.FullBody);

        actionLayersReady = upperBodyLayer > 0 && fullBodyLayer > upperBodyLayer;

        if (!actionLayersReady)
        {
            Debug.LogError("Action animation layers are missing " + "or incorrectly ordered.", this);

            return;
        }

        animator.SetLayerWeight(upperBodyLayer, 0f);
        animator.SetLayerWeight(fullBodyLayer, 0f);

        ActiveScope = ActionAnimationScope.None;
    }

    public void Tick(float deltaTime)
    {
        if (!isActiveAndEnabled)
            return;

        UpdateLocomotion(deltaTime);

        animator.SetFloat(HeroAnimationParameters.VerticalVelocity, motor.VerticalVelocity);

        UpdateActionLayers(deltaTime);
    }

    private void UpdateLocomotion(float deltaTime)
    {
        Vector3 worldVelocity = motor.Velocity;

        worldVelocity.y = 0f;

        Vector3 localVelocity = transform.InverseTransformDirection(worldVelocity);

        float speed = worldVelocity.magnitude;

        if (speed < velocityDeadZone)
        {
            localVelocity = Vector3.zero;
            speed = 0f;
        }

        float referenceSpeed =
            Mathf.Max(motor.Data.sprintSpeed, 0.01f);

        Vector2 normalizedMovement = new Vector2( localVelocity.x, localVelocity.z) / referenceSpeed;

        normalizedMovement = Vector2.ClampMagnitude(normalizedMovement, 1f);

        animator.SetFloat(HeroAnimationParameters.MoveX, normalizedMovement.x, movementDampTime, deltaTime);

        animator.SetFloat(HeroAnimationParameters.MoveY, normalizedMovement.y, movementDampTime, deltaTime);

        animator.SetFloat(HeroAnimationParameters.Speed, speed, movementDampTime, deltaTime);
    }

    private void HandleLocomotionStateChanged(IState previousState, IState currentState)
    {
        UpdateLocomotionPhase(currentState);
    }

    private void UpdateLocomotionPhase(IState state)
    {
        LocomotionAnimationPhase phase = state switch
        {
            JumpState => LocomotionAnimationPhase.Jump,
            FallState => LocomotionAnimationPhase.Fall,
            LandState => LocomotionAnimationPhase.Land,

            _ => LocomotionAnimationPhase.Grounded
        };

        animator.SetInteger(HeroAnimationParameters.LocomotionPhase, (int)phase);
    }

    private void SubscribeToLocomotion()
    {
        if (locomotionMachine == null)
            return;

        locomotionMachine.OnStateChanged += HandleLocomotionStateChanged;

        UpdateLocomotionPhase(locomotionMachine.CurrentState);
    }

    private void UnsubscribeFromLocomotion()
    {
        if (locomotionMachine == null)
            return;

        locomotionMachine.OnStateChanged -= HandleLocomotionStateChanged;
    }

    public bool TryPlayAction(ActionAnimationScope scope, string statePath, float transitionDuration = 0.05f)
    {
        if (!actionLayersReady || !isActiveAndEnabled)
            return false;

        int layer = scope switch
        {
            ActionAnimationScope.UpperBody => upperBodyLayer,
            ActionAnimationScope.FullBody => fullBodyLayer,

            _ => -1
        };

        if (layer < 0) return false;

        string fullPath = $"{animator.GetLayerName(layer)}.{statePath}";

        int stateHash = Animator.StringToHash(fullPath);

        if (!animator.HasState(layer, stateHash))
        {
            Debug.LogWarning($"Animation state not found: {fullPath}", this);

            return false;
        }

        if (animator.GetLayerWeight(layer) > 0.001f)
        {
            animator.CrossFadeInFixedTime(stateHash, Mathf.Max(0f, transitionDuration), layer, 0f);
        }
        else
        {
            animator.Play(stateHash, layer, 0f);
        }

        ActiveScope = scope;

        return true;
    }

    public void StopAction()
    {
        ActiveScope = ActionAnimationScope.None;
    }

    private void UpdateActionLayers(float deltaTime)
    {
        if (!actionLayersReady)
            return;

        float upperBodyTarget = ActiveScope == ActionAnimationScope.UpperBody ? 1f : 0f;

        float fullBodyTarget = ActiveScope == ActionAnimationScope.FullBody ? 1f : 0f;

        UpdateLayerWeight(upperBodyLayer, upperBodyTarget, deltaTime);

        UpdateLayerWeight(fullBodyLayer, fullBodyTarget, deltaTime);
    }

    private void UpdateLayerWeight(int layer, float targetWeight, float deltaTime)
    {
        float currentWeight = animator.GetLayerWeight(layer);

        float fadeTime = targetWeight > currentWeight ? layerFadeInTime : layerFadeOutTime;

        float nextWeight = fadeTime <= 0f ? targetWeight : Mathf.MoveTowards( currentWeight, targetWeight, deltaTime / fadeTime);

        animator.SetLayerWeight(layer, nextWeight);
    }
}
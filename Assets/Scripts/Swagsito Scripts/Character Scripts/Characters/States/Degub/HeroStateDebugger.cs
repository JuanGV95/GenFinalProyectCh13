using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HeroController))]
public class HeroStateDebugger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool logTransitions;

    [Header("Current States")]
    [SerializeField] private string locomotionState;
    [SerializeField] private string actionState;

    private HeroController hero;
    private bool initialized;

    private void Awake()
    {
        hero = GetComponent<HeroController>();
    }

    private void Start()
    {
        initialized = true;

        Subscribe();
    }

    private void OnEnable()
    {
        if (initialized)
            Subscribe();
    }

    private void OnDisable()
    {
        if (!initialized)
            return;

        hero.LocomotionMachine.OnStateChanged -=
            OnLocomotionChanged;

        hero.ActionsMachine.OnStateChanged -=
            OnActionChanged;
    }

    private void Subscribe()
    {
        hero.LocomotionMachine.OnStateChanged +=
            OnLocomotionChanged;

        hero.ActionsMachine.OnStateChanged +=
            OnActionChanged;

        locomotionState = GetStateName(
            hero.LocomotionMachine.CurrentState);

        actionState = GetStateName(
            hero.ActionsMachine.CurrentState);
    }

    private void OnLocomotionChanged(
        IState previous,
        IState current)
    {
        locomotionState = GetStateName(current);

        if (logTransitions)
        {
            Debug.Log($"Locomotion: {GetStateName(previous)} " + $"-> {locomotionState}", this);
        }
    }

    private void OnActionChanged(
        IState previous,
        IState current)
    {
        actionState = GetStateName(current);

        if (logTransitions)
        {
            Debug.Log($"Action: {GetStateName(previous)} " + $"-> {actionState}", this);
        }
    }

    private static string GetStateName(IState state)
    {
        if (state is ActionState action &&
            action.Data != null)
        {
            return $"{state.GetType().Name} " + $"({action.Data.actionName})";
        }

        return state?.GetType().Name ?? "None";
    }
}
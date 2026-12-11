using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HeroController))]
public class HeroAnimationTester : MonoBehaviour
{
    [Header("Test Durations")]
    [SerializeField, Min(0.1f)]
    private float attackDuration = 0.6f;

    [SerializeField, Min(0.1f)]
    private float heavyAttackDuration = 1.2f;

    private HeroInputReader input;
    private HeroAnimationController animationController;

    private float remainingTime;
    private bool isPlaying;

    private void Awake()
    {
        input = GetComponent<HeroInputReader>();

        animationController =
            GetComponent<HeroAnimationController>();
    }

    private void Update()
    {
        if (isPlaying)
        {
            remainingTime -= Time.deltaTime;

            if (remainingTime <= 0f)
            {
                animationController.StopAction();
                isPlaying = false;
            }

            return;
        }

        if (input.Ability1Pressed)
        {
            PlayTest(ActionAnimationScope.FullBody, "Combat.HeavyAttack", heavyAttackDuration);
        }
        else if (input.AttackPressed)
        {
            PlayTest(ActionAnimationScope.UpperBody, "Combat.Attack", attackDuration);
        }
    }

    private void PlayTest(ActionAnimationScope scope, string statePath, float duration)
    {
        if (!animationController.TryPlayAction(scope, statePath))
        {
            return;
        }

        remainingTime = duration;
        isPlaying = true;
    }

    private void OnDisable()
    {
        if (isPlaying && animationController != null)
            animationController.StopAction();

        isPlaying = false;
    }
}
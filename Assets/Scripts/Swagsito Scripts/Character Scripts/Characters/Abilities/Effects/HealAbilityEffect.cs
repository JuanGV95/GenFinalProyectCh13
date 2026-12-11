using UnityEngine;

[CreateAssetMenu(fileName = "NewHealEffect", menuName = "Heroes/Abilities/Effects/Heal")]
public class HealAbilityEffect : AbilityEffect
{
    [SerializeField, Min(0f)]
    private float healAmount = 50f;

    public override void Execute(HeroContext context)
    {
        HealthSystem health = context.Hero.GetComponent<HealthSystem>();

        if (health == null)
            return;

        health.Heal(healAmount);
    }
}
using UnityEngine;

[CreateAssetMenu(fileName = "NewChargedHeal", menuName = "Heroes/Abilities/Effects/Charged Heal")]
public class ChargedHealEffect : AbilityEffect
{
    [SerializeField, Min(0f)]
    private float baseHealAmount = 50f;

    public override void Execute(HeroContext context)
    {
        ApplyHeal(context, baseHealAmount);
    }

    public override AbilityEffectSession CreateSession(HeroContext context,float powerMultiplier)
    {
        return new HealSession(context, baseHealAmount * powerMultiplier);
    }

    private static void ApplyHeal(HeroContext context, float amount)
    {
        HealthSystem health = context.Hero.GetComponent<HealthSystem>();

        if (health == null || !health.IsAlive)
            return;

        health.Heal(amount);

        Debug.Log($"[Charged Heal] Requested: {amount:F2} HP");
    }

    private sealed class HealSession : AbilityEffectSession
    {
        private readonly float healAmount;

        public HealSession(HeroContext context, float healAmount) : base(context)
        {
            this.healAmount = healAmount;
        }

        public override void Begin()
        {
            ApplyHeal(Context, healAmount);
        }
    }
}
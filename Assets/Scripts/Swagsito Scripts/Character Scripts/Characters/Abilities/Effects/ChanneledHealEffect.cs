using UnityEngine;

[CreateAssetMenu(fileName = "NewChanneledHeal", menuName = "Heroes/Abilities/Effects/Channeled Heal")]
public class ChanneledHealEffect : AbilityEffect
{
    [SerializeField, Min(0f)]
    private float healPerPulse = 10f;

    public override void Execute(HeroContext context)
    {

    }

    public override AbilityEffectSession CreateSession( HeroContext context)
    {
        return new HealSession(context, healPerPulse);
    }

    private sealed class HealSession : AbilityEffectSession
    {
        private readonly float healAmount;

        private HealthSystem health;

        public HealSession(HeroContext context, float healAmount) : base(context)
        {
            this.healAmount = healAmount;
        }

        public override void Begin()
        {
            health = Context.Hero.GetComponent<HealthSystem>();
        }

        public override void Pulse()
        {
            if (health == null || !health.IsAlive)
                return;

            health.Heal(healAmount);
        }

        public override void End()
        {
            health = null;
        }
    }
}
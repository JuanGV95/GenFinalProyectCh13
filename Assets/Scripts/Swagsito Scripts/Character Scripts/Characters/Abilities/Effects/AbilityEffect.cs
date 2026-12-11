using UnityEngine;

public abstract class AbilityEffect : ScriptableObject
{
    public abstract void Execute(HeroContext context);

    public virtual AbilityEffectSession CreateSession(HeroContext context, float powerMultiplier)
    {
        return CreateSession(context);
    }

    public virtual AbilityEffectSession CreateSession(HeroContext context)
    {
        return new InstantEffectSession(context, this);
    }

    private sealed class InstantEffectSession : AbilityEffectSession
    {
        private readonly AbilityEffect effect;

        public InstantEffectSession(HeroContext context, AbilityEffect effect) : base(context)
        {
            this.effect = effect;
        }

        public override void Begin()
        {
            effect.Execute(Context);
        }
    }
}
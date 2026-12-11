public abstract class AbilityEffectSession
{
    protected readonly HeroContext Context;

    protected AbilityEffectSession(HeroContext context)
    {
        Context = context;
    }

    public virtual void Begin() { }

    public virtual void Tick(float deltaTime) { }

    public virtual void Pulse() { }

    public virtual void SetChargeProgress(float progress) { }

    public virtual void End() { }
}
using UnityEngine;

[CreateAssetMenu(fileName = "NewProjectileEffect", menuName = "Heroes/Abilities/Effects/Projectile")]
public class ProjectileAbilityEffect : AbilityEffect
{
    [Header("Projectile Settings")]

    [SerializeField]
    private ProjectileData projectileData;

    [SerializeField]
    private ProjectileSpawnSlot spawnSlot = ProjectileSpawnSlot.RightHand;

    [Header("Execution")]

    [SerializeField]
    private bool fireOnBegin = true;

    [SerializeField]
    private bool fireOnPulse = false;

    public override void Execute(HeroContext context)
    {
        Launch(context, projectileData, spawnSlot, 1f);
    }

    public override AbilityEffectSession CreateSession(HeroContext context, float powerMultiplier)
    {
        return new ProjectileSession(context, projectileData, spawnSlot, powerMultiplier, fireOnBegin, fireOnPulse);
    }

    public override AbilityEffectSession CreateSession(HeroContext context)
    {
        return CreateSession(context, 1f);
    }

    private static bool Launch(HeroContext context, ProjectileData data, ProjectileSpawnSlot slot, float multiplier)
    {
        HeroProjectileLauncher launcher = context.Hero.GetComponent<HeroProjectileLauncher>();

        if (launcher == null)
        {
            Debug.LogWarning("[Projectile] Hero has no launcher.");

            return false;
        }

        return launcher.Launch(data, slot, context.CameraTransform, multiplier);
    }

    private sealed class ProjectileSession : AbilityEffectSession
    {
        private readonly ProjectileData data;

        private readonly ProjectileSpawnSlot slot;

        private readonly float multiplier;

        private readonly bool fireOnBegin;
        private readonly bool fireOnPulse;

        public ProjectileSession(HeroContext context, ProjectileData data, ProjectileSpawnSlot slot, float multiplier, bool fireOnBegin, bool fireOnPulse) : base(context)
        {
            this.data = data;
            this.slot = slot;
            this.multiplier = multiplier;

            this.fireOnBegin = fireOnBegin;
            this.fireOnPulse = fireOnPulse;
        }

        public override void Begin()
        {
            if (fireOnBegin)
                Fire();
        }

        public override void Pulse()
        {
            if (fireOnPulse)
                Fire();
        }

        private void Fire()
        {
            Launch(Context, data, slot, multiplier);
        }
    }
}
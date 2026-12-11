using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Effects/Persistent Visual")]
public class PersistentVisualEffect : AbilityEffect
{

    [SerializeField] private GameObject visualPrefab;

    [SerializeField] private Vector3 localOffset;

    public override void Execute(HeroContext context) { }

    [Header("Charge Visual Settings")]

    [SerializeField]
    private bool scaleWithCharge = false;

    [SerializeField, Min(0f)]
    private float minVisualScale = 0.25f;

    [SerializeField, Min(0f)]
    private float maxVisualScale = 1.5f;

    public override AbilityEffectSession CreateSession( HeroContext context)
    {
        return new VisualSession(context, visualPrefab, localOffset, scaleWithCharge, minVisualScale, maxVisualScale);
    }
    private sealed class VisualSession : AbilityEffectSession
    {
        private readonly GameObject prefab;
        private readonly Vector3 offset;

        private GameObject instance;

        private readonly bool scaleWithCharge;

        private readonly float minScale;
        private readonly float maxScale;

        private Vector3 originalScale;

        public VisualSession(HeroContext context, GameObject prefab, Vector3 offset, bool scaleWithCharge, float minScale, float maxScale) : base(context)
        {
            this.prefab = prefab;
            this.offset = offset;

            this.scaleWithCharge = scaleWithCharge;

            this.minScale = minScale;
            this.maxScale = maxScale;
        }

        public override void Begin()
        {
            if (prefab == null)
                return;

            instance = Object.Instantiate(prefab, Context.Hero.transform);

            instance.transform.localPosition = offset;
            instance.transform.localRotation = Quaternion.identity;

            originalScale = instance.transform.localScale;

            if (scaleWithCharge)
                SetChargeProgress(0f);

            instance.SetActive(true);

            ParticleSystem[] particles = instance.GetComponentsInChildren <ParticleSystem>(true);

            foreach (ParticleSystem particle in particles)
            {
                if (particle.gameObject.activeInHierarchy)
                    particle.Play(false);
            }
        }
        public override void SetChargeProgress(float progress)
        {
            if (!scaleWithCharge || instance == null)
                return;

            float multiplier = Mathf.Lerp(minScale, maxScale, Mathf.Clamp01(progress));

            instance.transform.localScale = originalScale * multiplier;
        }

        public override void End()
        {
            if (instance == null)
                return;

            ParticleSystem[] particles = instance.GetComponentsInChildren<ParticleSystem>(true);

            foreach (ParticleSystem particle in particles)
            {
                particle.Stop(
                    false,
                    ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            instance.SetActive(false);
            Object.Destroy(instance);
            instance = null;

            Debug.Log("[VisualSession] Effect finished.");
        }
    }
}
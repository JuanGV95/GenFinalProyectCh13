using UnityEngine;

[RequireComponent(typeof(TrailRenderer))]
[DisallowMultipleComponent]
public class AttackTrail : MonoBehaviour
{
    [SerializeField] private HitboxSlot slot;

    private TrailRenderer trail;

    public HitboxSlot Slot => slot;

    private void Awake()
    {
        trail = GetComponent<TrailRenderer>();

        trail.autodestruct = false;

        StopTrail(true);
    }

    public void PlayTrail()
    {
        if (trail == null || !isActiveAndEnabled)
            return;

        trail.Clear();
        trail.emitting = true;
    }

    public void StopTrail(bool clear = false)
    {
        if (trail == null)
            return;

        trail.emitting = false;

        if (clear)
            trail.Clear();
    }

    private void OnDisable()
    {
        StopTrail(true);
    }
}
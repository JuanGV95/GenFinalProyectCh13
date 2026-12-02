using UnityEngine;

[DisallowMultipleComponent]
public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private HitboxSlot slot;

    [SerializeField, Min(0.01f)]
    private float radius = 0.35f;

    public HitboxSlot Slot => slot;

    public Collider[] DetectHits(LayerMask hurtboxMask)
    {
        return Physics.OverlapSphere(transform.position, radius, hurtboxMask, QueryTriggerInteraction.Collide);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
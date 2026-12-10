using UnityEngine;

[DisallowMultipleComponent]
public class Projectile : MonoBehaviour
{
    private ProjectileData data;

    private CombatTarget owner;
    private Transform ownerRoot;

    private Vector3 direction;

    private float powerMultiplier;

    private float elapsedTime;
    private float travelledDistance;

    private bool initialized;
    private bool finished;

    public void Initialize(ProjectileData data, CombatTarget owner, Vector3 direction, float powerMultiplier = 1f)
    {
        this.data = data;
        this.owner = owner;

        ownerRoot = owner != null ? owner.transform : null;

        this.direction = direction.normalized;

        this.powerMultiplier = Mathf.Max(0f, powerMultiplier);

        elapsedTime = 0f;
        travelledDistance = 0f;

        finished = false;
        initialized = true;
    }

    private void FixedUpdate()
    {
        if (!initialized || finished)
            return;

        float remainingTime = data.lifetime - elapsedTime;

        float remainingDistance = data.maxDistance - travelledDistance;

        if (remainingTime <= 0f || remainingDistance <= 0f)
        {
            Finish();
            return;
        }

        float deltaTime = Mathf.Min(Time.fixedDeltaTime, remainingTime);

        float moveDistance = Mathf.Min(data.speed * deltaTime, remainingDistance);

        if (moveDistance <= 0f)
        {
            Finish();
            return;
        }

        if (TryFindImpact(moveDistance, out RaycastHit hit))
        {
            transform.position += direction * hit.distance;

            HandleImpact(hit);

            return;
        }

        transform.position += direction * moveDistance;

        travelledDistance += moveDistance;
        elapsedTime += deltaTime;

        if (elapsedTime >= data.lifetime || travelledDistance >= data.maxDistance)
        {
            Finish();
        }
    }

    private bool TryFindImpact(float distance, out RaycastHit nearestHit)
    {
        nearestHit = default;

        RaycastHit[] hits = Physics.SphereCastAll(transform.position, Mathf.Max(0.01f, data.collisionRadius), direction, distance, data.collisionMask, QueryTriggerInteraction.Collide);

        float nearestDistance = float.PositiveInfinity;

        bool found = false;

        foreach (RaycastHit hit in hits)
        {
            if (ShouldIgnore(hit.collider))
                continue;

            if (hit.distance >= nearestDistance)
                continue;

            nearestDistance = hit.distance;

            nearestHit = hit;
            found = true;
        }

        return found;
    }

    private bool ShouldIgnore(Collider targetCollider)
    {
        if (targetCollider == null)
            return true;

        if (targetCollider.transform.IsChildOf(transform))
            return true;

        if (ownerRoot != null &&
            targetCollider.transform.IsChildOf(ownerRoot))
        {
            return true;
        }

        Hurtbox hurtbox = targetCollider.GetComponent<Hurtbox>();

        if (hurtbox != null && owner != null && hurtbox.Owner == owner)
        {
            return true;
        }

        if (targetCollider.isTrigger && hurtbox == null)
        {
            return true;
        }

        return false;
    }

    private void HandleImpact(RaycastHit hit)
    {
        if (finished)
            return;

        finished = true;

        Hurtbox hurtbox = hit.collider.GetComponent<Hurtbox>();

        Vector3 hitPosition = hit.distance <= 0f ? hit.collider.ClosestPoint(transform.position) : hit.point;

        if (hurtbox != null)
        {
            ApplyDamage(hurtbox, hitPosition);
        }

        SpawnImpact(hitPosition, hit.normal);

        Destroy(gameObject);
    }

    private void ApplyDamage(
        Hurtbox hurtbox,
        Vector3 hitPosition)
    {
        CombatTarget target = hurtbox.Owner;

        if (target == null || target == owner)
            return;

        float finalDamage = data.damage * hurtbox.DamageMultiplier * powerMultiplier;

        DamageInfo damageInfo = new DamageInfo(finalDamage, owner, hitPosition, direction, data.knockbackForce * powerMultiplier, data.hitReaction, data.knockbackVerticalForce * powerMultiplier, data.knockbackDuration);

        target.TryReceiveDamage(damageInfo);
    }

    private void SpawnImpact(Vector3 position, Vector3 normal)
    {
        if (data.impactPrefab == null)
            return;

        Quaternion rotation = normal.sqrMagnitude > 0.001f ? Quaternion.LookRotation(normal) : Quaternion.identity;

        GameObject impact = Instantiate(data.impactPrefab, position, rotation);

        impact.SetActive(true);

        ParticleSystem[] particles = impact.GetComponentsInChildren <ParticleSystem>();

        foreach (ParticleSystem particle in particles)
        {
            particle.Play(false);
        }

        Destroy(impact, Mathf.Max(0.01f, data.impactLifetime));
    }

    private void Finish()
    {
        if (finished)
            return;

        finished = true;

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (data == null)
            return;

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(transform.position, data.collisionRadius);
    }
}
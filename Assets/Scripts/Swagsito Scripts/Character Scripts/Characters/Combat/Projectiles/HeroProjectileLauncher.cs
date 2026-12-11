using System;
using UnityEngine;

[RequireComponent(typeof(CombatTarget))]
[DisallowMultipleComponent]
public class HeroProjectileLauncher : MonoBehaviour
{
    [Serializable]
    private class SpawnPoint
    {
        public ProjectileSpawnSlot slot;
        public Transform point;
    }

    [Header("Spawn Points")]

    [SerializeField]
    private SpawnPoint[] spawnPoints;

    [Header("Aiming")]

    [SerializeField]
    private LayerMask aimMask;

    [SerializeField, Min(1f)]
    private float aimDistance = 100f;

    private CombatTarget owner;

    private void Awake()
    {
        owner = GetComponent<CombatTarget>();
    }

    public bool Launch(ProjectileData data, ProjectileSpawnSlot slot, Transform cameraTransform, float powerMultiplier = 1f)
    {
        if (data == null || data.prefab == null)
            return false;

        Transform spawnPoint = GetSpawnPoint(slot);

        if (spawnPoint == null)
        {
            Debug.LogWarning($"[Projectile] Missing spawn point: {slot}", this);

            return false;
        }

        Vector3 origin = spawnPoint.position;

        Vector3 aimPoint = GetAimPoint(cameraTransform, origin, spawnPoint.forward);

        Vector3 direction = (aimPoint - origin).normalized;

        if (direction.sqrMagnitude < 0.001f)
            direction = spawnPoint.forward;

        Projectile projectile = Instantiate(data.prefab, origin, Quaternion.LookRotation(direction));

        projectile.Initialize(data, owner, direction, powerMultiplier);

        return true;
    }

    private Transform GetSpawnPoint(ProjectileSpawnSlot slot)
    {
        if (spawnPoints == null)
            return null;

        foreach (SpawnPoint spawn in spawnPoints)
        {
            if (spawn != null && spawn.slot == slot && spawn.point != null)
            {
                return spawn.point;
            }
        }

        return null;
    }

    private Vector3 GetAimPoint(Transform cameraTransform, Vector3 origin, Vector3 fallbackDirection)
    {
        if (cameraTransform == null)
        {
            return origin + fallbackDirection * aimDistance;
        }

        Ray ray = new Ray(cameraTransform.position,cameraTransform.forward);

        RaycastHit[] hits = Physics.RaycastAll(ray, aimDistance, aimMask, QueryTriggerInteraction.Collide);

        Vector3 aimPoint = ray.GetPoint(aimDistance);

        float nearestDistance = aimDistance;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform))
                continue;

            if (hit.distance >= nearestDistance)
                continue;

            nearestDistance = hit.distance;
            aimPoint = hit.point;
        }

        return aimPoint;
    }
}
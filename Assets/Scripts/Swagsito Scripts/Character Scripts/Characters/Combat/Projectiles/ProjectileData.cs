using UnityEngine;

[CreateAssetMenu(fileName = "NewProjectile", menuName = "Heroes/Combat/Projectile Data")]
public class ProjectileData : ScriptableObject
{
    [Header("Projectile")]
    public Projectile prefab;

    [Header("Movement")]

    [Min(0.01f)]
    public float speed = 25f;

    [Min(0.01f)]
    public float lifetime = 5f;

    [Min(0.01f)]
    public float maxDistance = 50f;

    [Header("Collision")]

    [Min(0.01f)]
    public float collisionRadius = 0.15f;

    public LayerMask collisionMask;

    [Header("Damage")]

    [Min(0f)]
    public float damage = 25f;

    public HitReactionType hitReaction = HitReactionType.Flinch;

    [Header("Knockback")]

    [Min(0f)]
    public float knockbackForce = 3f;

    [Min(0f)]
    public float knockbackVerticalForce = 0f;

    [Min(0f)]
    public float knockbackDuration = 0.2f;

    [Header("Visual Effects")]

    public GameObject impactPrefab;

    [Min(0f)]
    public float impactLifetime = 2f;
}
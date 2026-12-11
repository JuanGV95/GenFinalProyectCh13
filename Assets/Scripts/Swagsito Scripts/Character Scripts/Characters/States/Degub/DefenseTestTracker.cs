using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CombatTarget))]
public class DefenseTestAttacker : MonoBehaviour
{
    [Header("Target")]

    [SerializeField] private CombatTarget target;

    [Header("Attack Settings")]

    [SerializeField, Min(0f)]
    private float damage = 10f;

    [SerializeField, Min(0f)]
    private float knockbackForce = 0f;

    private CombatTarget source;

    [SerializeField, Min(0f)]
    private float knockbackVerticalForce = 0f;

    [SerializeField, Min(0f)]
    private float knockbackDuration = 0.3f;

    private void Awake()
    {
        source = GetComponent<CombatTarget>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            TestAttack(HitReactionType.None);
        }

        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            TestAttack(HitReactionType.Flinch);
        }

        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            TestAttack(HitReactionType.Stagger);
        }
    }

    private void TestAttack(HitReactionType reaction)
    {
        if (target == null)
        {
            Debug.LogWarning(
                "[Test Attack] No target assigned.", this);

            return;
        }

        Vector3 direction =
            target.transform.position - transform.position;

        DamageInfo damageInfo = new DamageInfo(
            damage,
            source,
            target.transform.position,
            direction,
            knockbackForce, reaction,
            knockbackVerticalForce,
            knockbackDuration);

        bool processed =
            target.TryReceiveDamage(damageInfo);

        Debug.Log(
            $"[Test Attack] " +
            $"Target: {target.name} | " +
            $"Damage: {damage} | " +
            $"Reaction: {reaction} | " +
            $"Processed: {processed}",
            this);
    }
}
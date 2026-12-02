using UnityEngine;

[RequireComponent(typeof(CombatTarget))]
public class DefenseTestAttacker : MonoBehaviour
{
    [SerializeField] private CombatTarget target;

    [SerializeField, Min(0f)]
    private float damage = 40f;

    private CombatTarget source;

    private void Awake()
    {
        source = GetComponent<CombatTarget>();
    }

    [ContextMenu("Test Attack")]
    private void TestAttack()
    {
        if (!Application.isPlaying || target == null)
            return;

        Vector3 direction =
            target.transform.position - transform.position;

        DamageInfo damageInfo = new DamageInfo(
            damage,
            source,
            target.transform.position,
            direction,
            0f);

        bool processed =
            target.TryReceiveDamage(damageInfo);

        Debug.Log(
            $"[Defense Test] Attack processed: {processed}",
            this);
    }
}
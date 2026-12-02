using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public class Hurtbox : MonoBehaviour
{
    [SerializeField] private CombatTarget owner;

    [SerializeField, Min(0f)]
    private float damageMultiplier = 1f;

    public CombatTarget Owner => owner;

    public float DamageMultiplier => damageMultiplier;

    private void Awake()
    {
        if (owner == null)
        {
            owner = GetComponentInParent<CombatTarget>();
        }

        if (owner == null)
        {
            Debug.LogError("Hurtbox has no CombatTarget owner.", this);
        }
    }
}
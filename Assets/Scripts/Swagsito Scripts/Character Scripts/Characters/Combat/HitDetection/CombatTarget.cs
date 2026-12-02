using UnityEngine;

[DisallowMultipleComponent]
public class CombatTarget : MonoBehaviour
{
    private IDamageable damageable;

    private void Awake()
    {
        damageable = GetComponent<IDamageable>();
    }

    public bool TryReceiveDamage(DamageInfo damageInfo)
    {
        if (damageable == null)
            return false;

        if (damageable is Object unityObject && unityObject == null)
        {
            return false;
        }

        if (!damageable.IsAlive)
            return false;

        return damageable.TakeDamage(damageInfo);
    }
}
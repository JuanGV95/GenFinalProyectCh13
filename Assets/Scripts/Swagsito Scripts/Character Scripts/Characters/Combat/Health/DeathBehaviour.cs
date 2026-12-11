using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public enum DeathMode
{
    KeepAlive,
    DisableGameObject,
    DestroyGameObject
}

[RequireComponent(typeof(HealthSystem))]
[DisallowMultipleComponent]
public class DeathBehaviour : MonoBehaviour
{
    [Header("Death Settings")]

    [SerializeField]
    private DeathMode deathMode = DeathMode.KeepAlive;

    [SerializeField, Min(0f)]
    private float deathDelay = 2f;

    [Header("Disable On Death")]

    [SerializeField]
    private Behaviour[] behavioursToDisable;

    [SerializeField]
    private Collider[] collidersToDisable;

    [Header("Events")]

    [SerializeField]
    private UnityEvent onDeath;

    private HealthSystem health;

    private bool deathHandled;

    private void Awake()
    {
        health = GetComponent<HealthSystem>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void HandleDeath(DamageInfo damageInfo)
    {
        if (deathHandled)
            return;

        deathHandled = true;

        DisableComponents();

        onDeath?.Invoke();

        if (deathMode == DeathMode.KeepAlive)
            return;

        if (deathDelay <= 0f)
        {
            CompleteDeath();
        }
        else if (isActiveAndEnabled)
        {
            StartCoroutine(DeathRoutine());
        }
    }

    private void DisableComponents()
    {
        if (behavioursToDisable != null)
        {
            foreach (Behaviour behaviour in behavioursToDisable)
            {
                if (behaviour != null && behaviour != this && behaviour != health)
                {
                    behaviour.enabled = false;
                }
            }
        }

        if (collidersToDisable != null)
        {
            foreach (Collider targetCollider in collidersToDisable)
            {
                if (targetCollider != null)
                {
                    targetCollider.enabled = false;
                }
            }
        }
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(deathDelay);

        CompleteDeath();
    }

    private void CompleteDeath()
    {
        switch (deathMode)
        {
            case DeathMode.DisableGameObject:

                gameObject.SetActive(false);

                break;

            case DeathMode.DestroyGameObject:

                Destroy(gameObject);

                break;
        }
    }
}
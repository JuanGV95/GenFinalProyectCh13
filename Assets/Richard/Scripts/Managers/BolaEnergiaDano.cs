using UnityEngine;

public class BolaEnergiaDano : MonoBehaviour
{
    [SerializeField] float dano = 10f;
    [SerializeField] float empuje = 3f;

    public CombatTarget origen;   // lo asigna el miniboss
    bool yaGolpeo;

    void OnTriggerEnter(Collider other)
    {
        if (yaGolpeo) return;

        CombatTarget objetivo = other.GetComponentInParent<CombatTarget>();
        if (objetivo == null || objetivo.GetComponent<HeroHealth>() == null) return; // solo al héroe

        yaGolpeo = true;

        Vector3 direccion = objetivo.transform.position - transform.position;
        direccion.y = 0f;
        direccion = direccion.sqrMagnitude > 0.0001f ? direccion.normalized : transform.forward;

        objetivo.TryReceiveDamage(new DamageInfo(
            dano, origen, objetivo.transform.position + Vector3.up, direccion, empuje));

        Destroy(gameObject);
    }
}
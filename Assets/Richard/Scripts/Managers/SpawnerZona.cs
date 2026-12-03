using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Spawner de una habitación. Crea a los enemigos que patrullan esa zona
// y, opcionalmente, refuerzos la primera vez que la habitación entra en alerta.
// Puede haber varios spawners por zona y varias zonas por nivel.
public class SpawnerZona : MonoBehaviour
{
    [SerializeField] ZonaPatrulla zona;
    [SerializeField] GameObject prefabEnemigo;
    [Tooltip("Otros prefabs opcionales. Cada enemigo usa uno al azar entre el principal y estos.")]
    [SerializeField] GameObject[] variantes;

    [Header("Tamaño al azar")]
    [Tooltip("1 = tamaño del prefab. Más grande = más vida y daño, pero más lento (si tiene CombateEnemigo).")]
    [SerializeField] float tamanoMinimo = 0.85f;
    [SerializeField] float tamanoMaximo = 1.3f;
    [Tooltip("Dónde aparecen. Vacío = en la posición de este objeto.")]
    [SerializeField] Transform[] puntos;

    [Header("Cantidades")]
    [Tooltip("Enemigos que ya están patrullando al empezar.")]
    [SerializeField] int alIniciar = 2;
    [Tooltip("Enemigos extra que llegan cuando la habitación entra en alerta. 0 = ninguno.")]
    [SerializeField] int refuerzos = 3;
    [SerializeField] float segundosEntreRefuerzos = 1f;

    int siguientePunto;

    void Start()
    {
        for (int i = 0; i < alIniciar; i++) Crear();
        if (zona != null && refuerzos > 0) zona.AlPrimeraAlerta += () => StartCoroutine(Refuerzos());
    }

    IEnumerator Refuerzos()
    {
        for (int i = 0; i < refuerzos; i++)
        {
            Crear();
            yield return new WaitForSeconds(segundosEntreRefuerzos);
        }
    }

    void Crear()
    {
        Transform p = (puntos != null && puntos.Length > 0) ? puntos[siguientePunto++ % puntos.Length] : transform;
        // Separados un poco entre sí y ajustados al piso de la NavMesh (para que no queden pegados).
        Vector2 desfase = Random.insideUnitCircle * 1.2f;
        Vector3 posicion = p.position + new Vector3(desfase.x, 0f, desfase.y);
        if (NavMesh.SamplePosition(posicion, out NavMeshHit hit, 3f, NavMesh.AllAreas)) posicion = hit.position;
        else Debug.LogWarning($"[SpawnerZona] {p.name} no está sobre la NavMesh: el enemigo puede quedarse quieto.", p);
        GameObject e = Instantiate(ElegirPrefab(), posicion, p.rotation);

        float tamano = Random.Range(Mathf.Min(tamanoMinimo, tamanoMaximo), Mathf.Max(tamanoMinimo, tamanoMaximo));
        var combate = e.GetComponent<CombateEnemigo>();
        if (combate != null) combate.AplicarTamano(tamano);
        else e.transform.localScale *= tamano;

        var enemigo = e.GetComponent<Enemy1Manager>();
        if (enemigo != null) enemigo.AsignarZona(zona);
    }

    GameObject ElegirPrefab()
    {
        int extra = 0;
        if (variantes != null) foreach (GameObject v in variantes) if (v != null) extra++;
        int indice = Random.Range(0, extra + 1);
        if (indice == 0 || variantes == null) return prefabEnemigo;
        foreach (GameObject v in variantes)
        {
            if (v == null) continue;
            if (--indice == 0) return v;
        }
        return prefabEnemigo;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (puntos != null && puntos.Length > 0)
        {
            foreach (Transform p in puntos) if (p != null) Gizmos.DrawWireSphere(p.position, 0.4f);
        }
        else Gizmos.DrawWireSphere(transform.position, 0.4f);
        if (zona != null) Gizmos.DrawLine(transform.position, zona.transform.position);
    }
}

using System;
using UnityEngine;
using UnityEngine.AI;

// Una habitación del nivel: define dónde patrullan sus enemigos y cuándo se alertan.
// Va en un objeto vacío con un BoxCollider que cubra la habitación (piso y algo de altura).
//
// Reglas:
//  - Calma (verde): cada enemigo patrulla puntos al azar dentro de la habitación.
//  - Alerta (rojo): empieza cuando un enemigo VE al jugador (dentro de la habitación,
//    cerca y sin paredes en medio). Toda la habitación lo persigue.
//  - Vuelve a calma si nadie lo ve durante "Olvidar Tras" segundos
//    o en cuanto el jugador sale de la habitación ("Seguir Al Salir").
[RequireComponent(typeof(BoxCollider))]
public class ZonaPatrulla : MonoBehaviour
{
    [Header("Alerta")]
    [Tooltip("Segundos que siguen persiguiendo después de que ningún enemigo ve al jugador.")]
    [SerializeField] float olvidarTras = 3f;
    [Tooltip("Segundos que siguen persiguiendo cuando el jugador sale de la habitación. 0 = paran en seguida.")]
    [SerializeField] float seguirAlSalir = 0f;

    [Header("Patrulla")]
    [Tooltip("Distancia mínima entre el enemigo y su siguiente punto de patrulla (para que de verdad se mueva).")]
    [SerializeField] float distanciaMinimaPatrulla = 3f;

    BoxCollider area;
    float alertaHasta;
    bool dentroAntes;
    bool yaAlertada;

    public Transform Jugador { get; private set; }
    public bool JugadorDentro { get; private set; }
    public bool Alerta => Time.time < alertaHasta;

    // Se dispara la primera vez que la habitación entra en alerta (para los refuerzos del spawner).
    public event Action AlPrimeraAlerta;

    void Awake()
    {
        area = GetComponent<BoxCollider>();
        area.isTrigger = true; // solo marca el área; no choca con nada
        BuscarJugador();
    }

    void BuscarJugador()
    {
        if (Jugador != null) return;
        GameObject go = GameObject.FindGameObjectWithTag("Player");
        if (go != null) Jugador = go.transform;
    }

    // La presencia del jugador se mide por posición (no por triggers), así no depende
    // de cuántos colliders tenga el héroe ni de si salta.
    void Update()
    {
        BuscarJugador();
        JugadorDentro = Jugador != null && Contiene(Jugador.position, true);

        if (dentroAntes && !JugadorDentro)
            alertaHasta = Mathf.Min(alertaHasta, Time.time + seguirAlSalir);
        dentroAntes = JugadorDentro;
    }

    // Lo llama un enemigo cuando ve al jugador.
    public void Alertar()
    {
        if (!JugadorDentro) return;
        alertaHasta = Time.time + olvidarTras;
        if (!yaAlertada)
        {
            yaAlertada = true;
            AlPrimeraAlerta?.Invoke();
        }
    }

    // Punto al azar dentro de la habitación, sobre la NavMesh y lejos de "desde".
    public Vector3 PuntoAleatorio(Vector3 desde)
    {
        Vector3 respaldo = desde;
        bool hayRespaldo = false;
        float radio = Mathf.Max(3f, area.size.y);

        for (int i = 0; i < 20; i++)
        {
            Vector3 local = area.center + new Vector3(
                UnityEngine.Random.Range(-0.5f, 0.5f) * area.size.x, 0f,
                UnityEngine.Random.Range(-0.5f, 0.5f) * area.size.z);
            Vector3 mundo = transform.TransformPoint(local);

            if (!NavMesh.SamplePosition(mundo, out NavMeshHit hit, radio, NavMesh.AllAreas)) continue;
            if (!Contiene(hit.position, false)) continue;

            if (Vector3.Distance(hit.position, desde) >= distanciaMinimaPatrulla) return hit.position;
            respaldo = hit.position;
            hayRespaldo = true;
        }

        if (!hayRespaldo)
            Debug.LogWarning($"[ZonaPatrulla] {name}: no encontré NavMesh dentro de la zona. ¿Está horneada en el piso de esta habitación?", this);
        return respaldo;
    }

    public bool Contiene(Vector3 punto, bool revisarAltura)
    {
        if (area == null) area = GetComponent<BoxCollider>();
        Vector3 local = transform.InverseTransformPoint(punto) - area.center;
        Vector3 mitad = area.size * 0.5f;
        bool enPlanta = Mathf.Abs(local.x) <= mitad.x && Mathf.Abs(local.z) <= mitad.z;
        return enPlanta && (!revisarAltura || Mathf.Abs(local.y) <= mitad.y + 2f);
    }

    void OnDrawGizmos()
    {
        var box = GetComponent<BoxCollider>();
        if (box == null) return;
        bool alerta = Application.isPlaying && Alerta;
        Color c = alerta ? new Color(1f, 0.25f, 0.2f, 0.3f) : new Color(0.2f, 0.9f, 0.4f, 0.15f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = c;
        Gizmos.DrawCube(box.center, box.size);
        Gizmos.color = new Color(c.r, c.g, c.b, 1f);
        Gizmos.DrawWireCube(box.center, box.size);
    }
}

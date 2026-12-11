using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Vida, ataque, tamaño y muerte de un enemigo, conectados al sistema de combate del héroe
// (Hurtbox / CombatTarget / DamageInfo de Andrés) y al HUD.
//
// Va en la raíz del prefab del enemigo, junto a Enemy1Manager y a un CombatTarget.
// El enemigo necesita además un hijo con Collider (Is Trigger) + Hurtbox en la capa HurtBox,
// para que los golpes de Maya lo encuentren. El menú H-EROE > Nivel > Preparar enemigos lo arma solo.
[RequireComponent(typeof(CombatTarget))]
public class CombateEnemigo : MonoBehaviour, IDamageable
{
    [Header("Vida (tamaño normal)")]
    [SerializeField] float vidaBase = 50f;

    [Header("Ataque (tamaño normal)")]
    [SerializeField] float danoBase = 8f;
    [Tooltip("Segundos entre golpes.")]
    [SerializeField] float cadencia = 1.2f;
    [Tooltip("Distancia a la que puede golpear al jugador.")]
    [SerializeField] float alcance = 2.2f;
    [SerializeField] float empuje = 4f;

    [Header("Movimiento (tamaño normal)")]
    [SerializeField] float velocidadBase = 3.5f;

    [Header("Muerte")]
    [SerializeField] float segundosAntesDeDesaparecer = 1.5f;

    float vidaMaxima;
    float dano;
    float velocidad;
    float proximoGolpe;
    Vector3 escalaOriginal;

    CombatTarget propio;
    CombatTarget jugador;
    Animator animator;
    HealthBar barra;

    public float Vida { get; private set; }
    public bool IsAlive => Vida > 0f;
    public float Tamano { get; private set; } = 1f;

    void Awake()
    {
        propio = GetComponent<CombatTarget>();
        animator = GetComponent<Animator>();
        barra = GetComponentInChildren<HealthBar>();
        if (barra != null) EstiloBarraEnemigo.Aplicar(barra.slider);
        escalaOriginal = transform.localScale;
        AjustarHurtbox();
        AplicarTamano(1f);
    }

    // En los ciborgs mediano y grande la cápsula del Hurtbox estaba centrada en los pies:
    // la mitad quedaba bajo el piso y los puños de Maya pasaban por encima.
    // Aquí se acomoda (solo en el juego, sin tocar el prefab de Richard) para que vaya
    // del piso a la cabeza del modelo, con un radio mínimo para que los golpes entren.
    void AjustarHurtbox()
    {
        Bounds cuerpo = new Bounds();
        bool hay = false;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled || r is ParticleSystemRenderer) continue;
            if (!hay) { cuerpo = r.bounds; hay = true; } else cuerpo.Encapsulate(r.bounds);
        }
        if (!hay) return;

        foreach (Hurtbox h in GetComponentsInChildren<Hurtbox>(true))
        {
            CapsuleCollider cap = h.GetComponent<CapsuleCollider>();
            if (cap == null || cap.direction != 1) continue;
            Transform t = cap.transform;
            float escalaY = Mathf.Max(0.0001f, Mathf.Abs(t.lossyScale.y));
            float escalaXZ = Mathf.Max(0.0001f, Mathf.Max(Mathf.Abs(t.lossyScale.x), Mathf.Abs(t.lossyScale.z)));
            float piso = t.InverseTransformPoint(new Vector3(t.position.x, transform.position.y, t.position.z)).y;
            float alto = Mathf.Max(cap.height, (cuerpo.max.y - transform.position.y) / escalaY);
            float radio = Mathf.Max(cap.radius, RADIO_MINIMO / escalaXZ);
            cap.radius = radio;
            cap.height = Mathf.Max(alto, radio * 2f);
            Vector3 centro = cap.center;
            centro.y = piso + cap.height * 0.5f;
            cap.center = centro;
        }
    }

    const float RADIO_MINIMO = 0.55f; // metros

    // Lo llama el SpawnerZona. Más grande = más vida y más daño, pero más lento.
    public void AplicarTamano(float factor)
    {
        Tamano = Mathf.Max(0.1f, factor);
        transform.localScale = escalaOriginal * Tamano;
        vidaMaxima = vidaBase * Tamano;
        dano = danoBase * Tamano;
        velocidad = velocidadBase / Mathf.Sqrt(Tamano);
        Vida = vidaMaxima;
        ActualizarBarra();
    }

    IEnumerator Start()
    {
        // Enemy1Manager crea su NavMeshAgent en su Start; se ajusta la velocidad un frame después.
        yield return null;
        NavMeshAgent agente = GetComponent<NavMeshAgent>();
        if (agente != null) agente.speed = velocidad;
    }

    void Update()
    {
        if (!IsAlive) return;
        if (jugador == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) jugador = go.GetComponentInParent<CombatTarget>();
            if (jugador == null) return;
        }

        // Golpea si Enemy1Manager lo puso en modo ataque (CanAttack) y el jugador está a su alcance.
        bool atacando = animator == null || animator.GetBool("CanAttack");
        Vector3 hacia = jugador.transform.position - transform.position;
        hacia.y = 0f;
        if (!atacando || hacia.magnitude > alcance * Mathf.Max(1f, Tamano) || Time.time < proximoGolpe) return;

        proximoGolpe = Time.time + cadencia;
        Vector3 direccion = hacia.sqrMagnitude > 0.0001f ? hacia.normalized : transform.forward;
        jugador.TryReceiveDamage(new DamageInfo(dano, propio, jugador.transform.position + Vector3.up, direccion, empuje));
    }

    // Lo llama el CombatTarget cuando un golpe de Maya toca su Hurtbox.
    public bool TakeDamage(DamageInfo info)
    {
        if (!IsAlive || info.Amount <= 0f) return false;
        Vida = Mathf.Max(0f, Vida - info.Amount);
        ActualizarBarra();
        if (!IsAlive) StartCoroutine(Morir());
        return true;
    }

    void ActualizarBarra()
    {
        if (barra != null && barra.slider != null) barra.HealthBarFill(vidaMaxima, Vida);
    }

    IEnumerator Morir()
    {
        HUDJuego.Instancia?.CiborgDesactivado();

        Enemy1Manager ia = GetComponent<Enemy1Manager>();
        if (ia != null) ia.enabled = false;
        NavMeshAgent agente = GetComponent<NavMeshAgent>();
        if (agente != null && agente.isOnNavMesh) agente.isStopped = true;
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
        if (animator != null)
        {
            animator.SetBool("CanAttack", false);
            animator.SetBool("Death", true);
        }

        yield return new WaitForSeconds(segundosAntesDeDesaparecer);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, alcance);
    }
}

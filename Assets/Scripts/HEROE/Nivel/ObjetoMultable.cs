using System.Collections;
using TMPro;
using UnityEngine;

// Objeto del escenario que se puede romper y genera una MULTA (daños a la propiedad).
// Usa el sistema de combate de Andrés tal cual: el golpe de Maya llega por su Hurtbox (capa HurtBox)
// al CombatTarget, y este componente es el IDamageable que recibe el daño.
//
// Al romperse:
//  - suma la multa en el HUD (DAÑOS) y en la Hoja de Liquidación (se descuenta de la recompensa),
//  - muestra "-$75" flotando sobre el objeto,
//  - cambia a su versión rota si tiene una; si no, sale volando con física,
//  - a veces la Coordinadora lo comenta por radio.
// Para armarlo: selecciona objetos en la escena y usa H-EROE > Nivel > Volver multable.
[RequireComponent(typeof(CombatTarget))]
public class ObjetoMultable : MonoBehaviour, IDamageable
{
    [Tooltip("Dinero que se descuenta al romperlo.")]
    [SerializeField, Min(0)] int multa = 75;
    [Tooltip("Golpes de Maya necesarios para romperlo. Los anteriores solo lo sacuden.")]
    [SerializeField, Min(1)] int golpesParaRomper = 2;

    [Header("Cómo se rompe")]
    [Tooltip("Versión rota (empieza oculta). Vacío = el objeto sale volando.")]
    [SerializeField] GameObject versionRota;
    [Tooltip("Lo que se oculta al romperse cuando hay versión rota. Vacío = los Renderer de este objeto.")]
    [SerializeField] GameObject versionIntacta;
    [SerializeField] float fuerzaSalida = 5f;
    [Tooltip("Nombre de un AudioData del AudioManager (opcional).")]
    [SerializeField] string sonido = "";

    [Header("Coordinadora")]
    [SerializeField, Range(0f, 1f)] float probabilidadComentario = 0.4f;

    static readonly string[] comentarios =
    {
        "Eso va a tu sueldo.",
        "RR.HH. ya está redactando el memo.",
        "¿Sabes cuánto cuesta eso? Yo sí: está en tu expediente.",
        "Recuerden: los daños en la recepción se descuentan del sueldo.",
    };
    static float ultimoComentario = -100f;
    const float PAUSA_COMENTARIOS = 10f;

    int golpes;
    float ultimoGolpe = -10f;
    bool roto;
    // Un mismo ataque solo cuenta una vez aunque toque el objeto con más de un hitbox.
    const float ENTRE_GOLPES = 0.15f;

    public bool IsAlive => !roto;
    public int Multa => multa;

    public int GolpesParaRomper => golpesParaRomper;

    public void Configurar(int dinero, int golpesNecesarios)
    {
        multa = dinero;
        golpesParaRomper = Mathf.Max(1, golpesNecesarios);
    }

    void Awake()
    {
        if (versionRota != null) versionRota.SetActive(false);
    }

    public bool TakeDamage(DamageInfo info)
    {
        if (roto || info.Amount <= 0f) return false;
        if (Time.time - ultimoGolpe < ENTRE_GOLPES) return true;
        ultimoGolpe = Time.time;
        golpes++;
        if (golpes < golpesParaRomper) { StartCoroutine(Sacudir()); return true; }
        Romper(info);
        return true;
    }

    void Romper(DamageInfo info)
    {
        roto = true;
        if (HUDJuego.Instancia != null) HUDJuego.Instancia.SumarDanos(multa);
        else ResultadoMision.danos += multa;

        // Ya no recibe golpes.
        foreach (Hurtbox h in GetComponentsInChildren<Hurtbox>(true))
        {
            Collider c = h.GetComponent<Collider>();
            if (c != null) c.enabled = false;
        }

        if (!string.IsNullOrEmpty(sonido) && AudioManager.Instance != null) AudioManager.Instance.Play(sonido);
        MostrarMulta();
        Comentar();

        if (versionRota != null)
        {
            versionRota.SetActive(true);
            if (versionIntacta != null) versionIntacta.SetActive(false);
            else foreach (Renderer r in GetComponents<Renderer>()) r.enabled = false;
            return;
        }
        SalirVolando(info);
    }

    void SalirVolando(DamageInfo info)
    {
        // Necesita un collider sólido para caer sobre el piso.
        bool solido = false;
        foreach (Collider c in GetComponentsInChildren<Collider>())
            if (c.enabled && !c.isTrigger && c.GetComponent<Hurtbox>() == null) solido = true;
        if (!solido)
        {
            Bounds b = LimitesLocales();
            BoxCollider caja = gameObject.AddComponent<BoxCollider>();
            caja.center = b.center;
            caja.size = b.size;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.mass = 2f;
        Vector3 dir = info.Direction.sqrMagnitude > 0.01f ? info.Direction : transform.forward;
        rb.AddForce((dir + Vector3.up * 0.6f).normalized * fuerzaSalida, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * fuerzaSalida, ForceMode.Impulse);
    }

    void Comentar()
    {
        if (HUDJuego.Instancia == null || Random.value > probabilidadComentario) return;
        if (Time.time - ultimoComentario < PAUSA_COMENTARIOS) return;
        ultimoComentario = Time.time;
        HUDJuego.Instancia.Radio(comentarios[Random.Range(0, comentarios.Length)]);
    }

    // "-$75" rojo que sube y se desvanece sobre el objeto.
    void MostrarMulta()
    {
        Bounds b = LimitesMundo();
        GameObject go = new GameObject("Multa");
        go.transform.position = b.center + Vector3.up * (b.extents.y + 0.4f);
        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.text = "-$" + multa;
        t.fontSize = 4f;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = new Color32(0xC3, 0x3A, 0x37, 0xFF);
        t.outlineWidth = 0.2f;
        t.outlineColor = new Color32(0x05, 0x08, 0x0C, 0xFF);
        go.AddComponent<MultaFlotante>();
    }

    IEnumerator Sacudir()
    {
        Vector3 inicio = transform.localPosition;
        for (float t = 0f; t < 0.15f; t += Time.deltaTime)
        {
            transform.localPosition = inicio + Random.insideUnitSphere * 0.03f;
            yield return null;
        }
        transform.localPosition = inicio;
    }

    Bounds LimitesMundo()
    {
        Renderer[] rs = GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(transform.position, Vector3.one * 0.5f);
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    // Límites de los Renderer en coordenadas locales de este objeto (para la caja de colisión).
    public Bounds LimitesLocales()
    {
        Bounds m = LimitesMundo();
        Vector3 c = m.center, e = m.extents;
        Bounds b = new Bounds(transform.InverseTransformPoint(c), Vector3.zero);
        for (int i = 0; i < 8; i++)
        {
            Vector3 esquina = c + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z);
            b.Encapsulate(transform.InverseTransformPoint(esquina));
        }
        return b;
    }
}

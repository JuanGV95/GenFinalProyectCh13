using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Barra de vida del mini jefe (MiniBossManager de Richard) arriba al centro del HUD.
// Aparece cuando Maya entra en la sala del jefe (la ZonaPatrulla donde está) o se le acerca,
// sigue su vida mientras pelea y, al morir el jefe, avisa a HUDJuego para la condición de victoria.
// Solo LEE el MiniBossManager (life, IsAlive): no cambia nada del script de Richard.
// La arma H-EROE > Nivel > Preparar mini jefe dentro del prefab del HUD.
public class BarraJefe : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Slider barra;
    [SerializeField] TextMeshProUGUI nombre;
    [SerializeField] TextMeshProUGUI valor;
    [SerializeField] string nombreJefe = "EL CAPATAZ BIÓNICO";
    [Tooltip("Si no se encuentra la sala del jefe, la barra aparece a esta distancia.")]
    [SerializeField] float distanciaMostrar = 14f;
    [TextArea] [SerializeField] string radioAlEntrar = "Ese es el Capataz Biónico. Cuidado con sus bolas de energía.";

    MiniBossManager jefe;
    BoxCollider sala;
    Transform heroe;
    int vidaMaxima;
    bool visto, derrotado;
    float ocultarEn = -1f;

    public static bool HayJefeEnEscena => FindFirstObjectByType<MiniBossManager>() != null;

    // Antes que cualquier física: así ningún ciborg alcanza a empujarlo.
    void Awake()
    {
        MiniBossManager j = FindFirstObjectByType<MiniBossManager>();
        if (j != null) Anclar(j);
    }

    void Start()
    {
        jefe = FindFirstObjectByType<MiniBossManager>();
        if (panel != null) panel.SetActive(false);
        if (jefe == null) { enabled = false; return; }

        vidaMaxima = Mathf.Max(1, jefe.life);
        GameObject h = GameObject.FindGameObjectWithTag("Player");
        if (h != null) heroe = h.transform;

        // Sala del jefe: la zona de patrulla que lo contiene.
        foreach (ZonaPatrulla z in FindObjectsByType<ZonaPatrulla>(FindObjectsSortMode.None))
        {
            BoxCollider c = z.GetComponent<BoxCollider>();
            if (c != null && c.bounds.Contains(jefe.transform.position)) { sala = c; break; }
        }
        if (nombre != null) nombre.text = nombreJefe;
    }

    void Update()
    {
        if (derrotado)
        {
            if (ocultarEn > 0f && Time.time >= ocultarEn && panel != null) panel.SetActive(false);
            return;
        }

        // Destruido o sin vida: derrotado.
        if (jefe == null || !jefe.IsAlive) { Derrotar(); return; }

        if (!visto && heroe != null && EnSala(heroe.position))
        {
            visto = true;
            if (panel != null) panel.SetActive(true);
            Sonidos.Reproducir(Sonidos.ALERTA);
            if (HUDJuego.Instancia != null && !string.IsNullOrEmpty(radioAlEntrar)) HUDJuego.Instancia.Radio(radioAlEntrar);
        }
        if (visto) Mostrar(jefe.life);
    }

    // MiniBossManager lo hace mirar a Maya con LookRotation hacia su posición, incluida la altura:
    // cuando ella salta, el jefe se inclina hacia arriba y su Hurtbox queda torcida (cuesta golpearlo).
    // Aquí se le quita esa inclinación cada cuadro y se deja solo el giro horizontal que él eligió.
    void LateUpdate()
    {
        if (jefe == null || !jefe.IsAlive) return;
        Transform t = jefe.transform;
        // Richard le suma 90° en Y al mirar: se quita, se aplana la dirección y se vuelve a sumar.
        Vector3 frente = (t.rotation * Quaternion.Euler(0f, -90f, 0f)) * Vector3.forward;
        frente.y = 0f;
        if (frente.sqrMagnitude < 0.0001f) return;
        Quaternion plano = Quaternion.LookRotation(frente.normalized, Vector3.up) * Quaternion.Euler(0f, 90f, 0f);
        if (Quaternion.Angle(t.rotation, plano) < 0.01f) return;
        t.rotation = plano;
        Rigidbody rb = jefe.GetComponent<Rigidbody>();
        if (rb != null) rb.rotation = plano;
    }

    // El jefe no camina (solo gira hacia Maya), pero su Rigidbody es dinámico: los ciborgs lo empujaban
    // y lo sacaban del escenario. Se vuelve cinemático para que nada lo mueva; MiniBossManager lo sigue
    // girando igual y los golpes llegan igual (la Hurtbox no depende del Rigidbody).
    // No cambia el prefab ni el script de Richard: solo esta copia en juego.
    static void Anclar(MiniBossManager j)
    {
        Rigidbody rb = j.GetComponent<Rigidbody>();
        if (rb == null) return;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    bool EnSala(Vector3 p)
    {
        if (sala != null)
        {
            Bounds b = sala.bounds;
            b.Expand(new Vector3(0f, 6f, 0f)); // que saltar no lo saque de la sala
            if (b.Contains(p)) return true;
        }
        return Vector3.Distance(p, jefe.transform.position) <= distanciaMostrar;
    }

    void Mostrar(int vida)
    {
        if (barra != null) barra.value = Mathf.Clamp01((float)vida / vidaMaxima);
        if (valor != null) valor.text = $"{Mathf.Max(0, vida)} / {vidaMaxima}";
    }

    void Derrotar()
    {
        derrotado = true;
        if (panel != null && panel.activeSelf) { Mostrar(0); ocultarEn = Time.time + 1.5f; }
        if (HUDJuego.Instancia != null) HUDJuego.Instancia.JefeDerrotado();
    }

    public void Configurar(GameObject p, Slider s, TextMeshProUGUI n, TextMeshProUGUI v)
    {
        panel = p; barra = s; nombre = n; valor = v;
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Una casilla de habilidad: ícono, tecla, nombre y recarga.
// Pon un componente por habilidad (Ataque, Dash, Tiempo bala).
public class CajaHabilidad : MonoBehaviour
{
    [Header("Datos")]
    [SerializeField] private string nombreHabilidad = "ATAQUE";
    [SerializeField] private string tecla = "CLIC";
    [Tooltip("Segundos de recarga después de usarla.")]
    [SerializeField] private float recarga = 1f;
    [Tooltip("Viales de Gen H que gasta (0 = gratis).")]
    [SerializeField] private int costoViales;

    [Header("Elementos (opcionales)")]
    [SerializeField] private TMP_Text textoNombre;
    [SerializeField] private TMP_Text textoTecla;
    [SerializeField] private TMP_Text textoCosto;
    [Tooltip("Image oscura encima del ícono, con Image Type = Filled (Vertical o Radial 360).")]
    [SerializeField] private Image cortinaRecarga;
    [SerializeField] private TMP_Text segundosRecarga;
    [Tooltip("Se atenúa cuando no hay viales suficientes.")]
    [SerializeField] private CanvasGroup grupo;
    [Range(0f, 1f)] [SerializeField] private float alfaBloqueada = 0.4f;

    private float restante;

    public int CostoViales => costoViales;
    public bool Lista => restante <= 0f;

    private void Start()
    {
        if (textoNombre != null) textoNombre.text = nombreHabilidad;
        if (textoTecla != null) textoTecla.text = tecla;
        if (textoCosto != null) textoCosto.text = costoViales > 0 ? $"{costoViales} VIAL" + (costoViales > 1 ? "ES" : "") : "";
        MostrarRecarga();
    }

    private void Update()
    {
        if (restante <= 0f) return;
        restante -= Time.deltaTime;
        MostrarRecarga();
        if (restante <= 0f) Sonidos.Reproducir(Sonidos.HABILIDAD_LISTA);
    }

    // Empieza la recarga. Devuelve false si todavía estaba recargando.
    public bool Usar()
    {
        if (!Lista) return false;
        restante = recarga;
        MostrarRecarga();
        return true;
    }

    public void Bloquear(bool bloqueada)
    {
        if (grupo != null) grupo.alpha = bloqueada ? alfaBloqueada : 1f;
    }

    private void MostrarRecarga()
    {
        bool recargando = restante > 0f && recarga > 0f;
        if (cortinaRecarga != null)
        {
            cortinaRecarga.enabled = recargando;
            cortinaRecarga.fillAmount = recargando ? restante / recarga : 0f;
        }
        if (segundosRecarga != null)
        {
            segundosRecarga.enabled = recargando;
            segundosRecarga.text = $"{Mathf.CeilToInt(restante)}s";
        }
    }
}

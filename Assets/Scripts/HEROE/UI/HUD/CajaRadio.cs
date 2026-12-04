using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Caja de radio: muestra mensajes de la Coordinadora uno tras otro y se oculta sola.
// Es el "subtítulo" del juego, así que respeta lo guardado en Configuración > Idioma:
//   SUBTÍTULOS (mostrar o no), IDIOMA DE SUBTÍTULOS y FONDO DE SUBTÍTULOS.
// Los mensajes se escriben en español; la tabla de idioma los traduce.
public class CajaRadio : MonoBehaviour
{
    [SerializeField] private TMP_Text quien;
    [SerializeField] private TMP_Text mensaje;
    [Tooltip("CanvasGroup de la caja, para mostrarla y ocultarla.")]
    [SerializeField] private CanvasGroup grupo;
    [Tooltip("Fondo oscuro detrás del texto (FONDO DE SUBTÍTULOS). Vacío = el hijo \"Fondo\".")]
    [SerializeField] private Image fondo;
    [SerializeField] private float segundosPorMensaje = 4f;
    [SerializeField] private float velocidadFundido = 6f;

    private readonly Queue<(string quien, string texto)> cola = new Queue<(string, string)>();
    private float restante;
    private float alfaObjetivo;
    private bool mostrar = true;

    private void Awake()
    {
        if (fondo == null) { Transform f = transform.Find("Fondo"); if (f != null) fondo = f.GetComponent<Image>(); }
        foreach (TMP_Text t in new[] { quien, mensaje })
        {
            if (t == null) continue;
            TextoLocalizado loc = t.GetComponent<TextoLocalizado>();
            if (loc == null) loc = t.gameObject.AddComponent<TextoLocalizado>();
            loc.esSubtitulo = true;
        }
    }

    private void OnEnable()
    {
        Ajustes.alAplicar += AplicarAjustes;
        AplicarAjustes();
    }

    private void OnDisable() => Ajustes.alAplicar -= AplicarAjustes;

    private void Start()
    {
        if (grupo != null) grupo.alpha = 0f;
    }

    private void AplicarAjustes()
    {
        mostrar = Ajustes.Activo(Ajustes.SUBTITULOS);
        if (fondo != null) fondo.enabled = Ajustes.Activo(Ajustes.FONDO_SUBTITULOS);
    }

    public void Decir(string texto) => Decir("COORDINADORA", texto);

    public void Decir(string remitente, string texto)
    {
        cola.Enqueue((remitente, texto));
        if (restante <= 0f) Siguiente();
    }

    private void Siguiente()
    {
        if (cola.Count == 0) { alfaObjetivo = 0f; return; }
        var m = cola.Dequeue();
        if (quien != null) quien.text = m.quien;
        if (mensaje != null) mensaje.text = m.texto;
        if (mostrar) Sonidos.Reproducir(Sonidos.RADIO);
        restante = segundosPorMensaje;
        alfaObjetivo = 1f;
    }

    private void Update()
    {
        if (restante > 0f)
        {
            restante -= Time.deltaTime;
            if (restante <= 0f) Siguiente();
        }
        if (grupo != null)
            grupo.alpha = Mathf.MoveTowards(grupo.alpha, mostrar ? alfaObjetivo : 0f, velocidadFundido * Time.unscaledDeltaTime);
    }
}

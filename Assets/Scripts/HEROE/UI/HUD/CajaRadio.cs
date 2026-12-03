using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Caja de radio: muestra mensajes de la Coordinadora uno tras otro y se oculta sola.
public class CajaRadio : MonoBehaviour
{
    [SerializeField] private TMP_Text quien;
    [SerializeField] private TMP_Text mensaje;
    [Tooltip("CanvasGroup de la caja, para mostrarla y ocultarla.")]
    [SerializeField] private CanvasGroup grupo;
    [SerializeField] private float segundosPorMensaje = 4f;
    [SerializeField] private float velocidadFundido = 6f;

    private readonly Queue<(string quien, string texto)> cola = new Queue<(string, string)>();
    private float restante;
    private float alfaObjetivo;

    private void Start()
    {
        if (grupo != null) grupo.alpha = 0f;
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
            grupo.alpha = Mathf.MoveTowards(grupo.alpha, alfaObjetivo, velocidadFundido * Time.unscaledDeltaTime);
    }
}

using TMPro;
using UnityEngine;

// Caja del HUD para avisos de interacción: [G] LIBERAR REHÉN.
// Aparece y desaparece con un fundido; la usan los objetos interactuables a través de HUDJuego.
public class CajaAviso : MonoBehaviour
{
    [SerializeField] TMP_Text tecla;
    [SerializeField] TMP_Text texto;
    [SerializeField] CanvasGroup grupo;
    [SerializeField] float velocidadFundido = 10f;

    float alfaObjetivo;

    void Awake()
    {
        if (grupo != null) grupo.alpha = 0f;
    }

    // botonMando: lo que se muestra con control (vacío = la tabla general de TeclaContextual).
    public void Mostrar(string teclaTexto, string mensaje, string botonMando = null)
    {
        if (tecla != null)
        {
            TeclaContextual tc = tecla.GetComponent<TeclaContextual>();
            if (tc != null) tc.mando = botonMando ?? "";
            tecla.text = teclaTexto;
        }
        if (texto != null) texto.text = mensaje;
        alfaObjetivo = 1f;
    }

    public void Ocultar() => alfaObjetivo = 0f;

    void Update()
    {
        if (grupo != null)
            grupo.alpha = Mathf.MoveTowards(grupo.alpha, alfaObjetivo, velocidadFundido * Time.unscaledDeltaTime);
    }
}

using TMPro;
using UnityEngine;

// Caja del HUD para avisos de interacción: [E] LIBERAR REHÉN.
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

    public void Mostrar(string teclaTexto, string mensaje)
    {
        if (tecla != null) tecla.text = teclaTexto;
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

using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Barra con relleno (Image en modo Filled) y texto opcional "86/100".
// Sirve para la salud del héroe, la vida de un enemigo o cualquier medidor.
public class BarraValor : MonoBehaviour
{
    [Tooltip("Image con Image Type = Filled y Fill Method = Horizontal.")]
    [SerializeField] private Image relleno;
    [SerializeField] private TMP_Text valor;

    [Tooltip("Velocidad de la animación del relleno. 0 = cambio inmediato.")]
    [SerializeField] private float suavizado = 8f;

    [Header("Color según el valor (opcional)")]
    [SerializeField] private bool cambiarColor;
    [SerializeField] private Color colorNormal = new Color(0.765f, 0.227f, 0.216f);   // #C33A37
    [SerializeField] private Color colorCritico = new Color(1f, 0.35f, 0.3f);
    [Range(0f, 1f)] [SerializeField] private float umbralCritico = 0.25f;

    private float objetivo = 1f;

    public void Mostrar(float actual, float maximo)
    {
        objetivo = maximo > 0f ? Mathf.Clamp01(actual / maximo) : 0f;
        if (suavizado <= 0f && relleno != null) relleno.fillAmount = objetivo;
        if (valor != null) valor.text = $"{Mathf.CeilToInt(actual)}/{Mathf.CeilToInt(maximo)}";
        if (cambiarColor && relleno != null)
            relleno.color = objetivo <= umbralCritico ? colorCritico : colorNormal;
    }

    private void Update()
    {
        if (relleno == null || suavizado <= 0f) return;
        relleno.fillAmount = Mathf.Lerp(relleno.fillAmount, objetivo, 1f - Mathf.Exp(-suavizado * Time.unscaledDeltaTime));
    }
}

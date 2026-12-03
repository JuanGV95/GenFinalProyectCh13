using UnityEngine;
using UnityEngine.UI;

// Mantiene el fondo de un panel cubriendo toda la pantalla (como "Envelope Parent"),
// aunque el panel ahora mida 1920 x 1080 fijo.
public class FondoAPantallaCompleta : MonoBehaviour
{
    Vector2 diseno = new Vector2(1920f, 1080f);
    RectTransform[] fondos;
    RectTransform lienzo;

    public void Configurar(Vector2 tamanoDiseno) => diseno = tamanoDiseno;

    void Awake()
    {
        var lista = new System.Collections.Generic.List<RectTransform>();
        foreach (Transform hijo in transform)
        {
            if (!hijo.name.StartsWith("Background") || !(hijo is RectTransform f)) continue;
            var ajuste = f.GetComponent<AspectRatioFitter>();
            if (ajuste != null) ajuste.enabled = false;
            f.anchorMin = f.anchorMax = f.pivot = new Vector2(0.5f, 0.5f);
            f.anchoredPosition = Vector2.zero;
            lista.Add(f);
        }
        fondos = lista.ToArray();
        Canvas c = GetComponentInParent<Canvas>();
        if (c != null) lienzo = c.rootCanvas.transform as RectTransform;
    }

    void LateUpdate()
    {
        if (lienzo == null || fondos.Length == 0) return;
        Vector2 pantalla = lienzo.rect.size;
        float escala = Mathf.Max(pantalla.x / diseno.x, pantalla.y / diseno.y);
        Vector2 tam = diseno * escala;
        foreach (RectTransform f in fondos) if (f != null) f.sizeDelta = tam;
    }
}

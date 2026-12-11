using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Ajusta un panel de menú (diseñado a 1920 x 1080 y centrado por PantallaAdaptable) a cualquier pantalla:
//  - El fondo ("Background…") cubre toda la pantalla (como "Envelope Parent").
//  - BarraSuperior y BarraInferior se pegan siempre al borde de arriba y de abajo de la pantalla,
//    aunque la pantalla sea más alta que 16:9 (16:10, 4:3, navegador…).
//  - Si la pantalla es más ancha que 16:9, la franja de cada barra se alarga hasta los lados
//    (con un trozo de su misma imagen), sin mover lo que tiene encima (textos, fondos, licencia).
public class FondoAPantallaCompleta : MonoBehaviour
{
    Vector2 diseno = new Vector2(1920f, 1080f);
    RectTransform[] fondos;
    RectTransform lienzo;

    class Barra
    {
        public RectTransform rt;
        public float yOriginal;
        public bool arriba;
        public RectTransform izquierda, derecha;
    }
    readonly List<Barra> barras = new List<Barra>();

    public void Configurar(Vector2 tamanoDiseno) => diseno = tamanoDiseno;

    void Awake()
    {
        var lista = new List<RectTransform>();
        foreach (Transform hijo in transform)
        {
            if (!(hijo is RectTransform f)) continue;
            if (hijo.name.StartsWith("Background"))
            {
                var ajuste = f.GetComponent<AspectRatioFitter>();
                if (ajuste != null) ajuste.enabled = false;
                f.anchorMin = f.anchorMax = f.pivot = new Vector2(0.5f, 0.5f);
                f.anchoredPosition = Vector2.zero;
                lista.Add(f);
            }
            else if (hijo.name == "BarraSuperior" || hijo.name == "BarraInferior")
            {
                Barra b = new Barra { rt = f, yOriginal = f.anchoredPosition.y, arriba = hijo.name == "BarraSuperior" };
                b.izquierda = Relleno(f, true);
                b.derecha = Relleno(f, false);
                barras.Add(b);
            }
        }
        fondos = lista.ToArray();
        Canvas c = GetComponentInParent<Canvas>();
        if (c != null) lienzo = c.rootCanvas.transform as RectTransform;
    }

    // Trozo de la misma imagen de la barra (una columna del centro), estirado hacia un lado.
    static RectTransform Relleno(RectTransform barra, bool izquierda)
    {
        Image img = barra.GetComponent<Image>();
        if (img == null || img.sprite == null) return null;
        GameObject go = new GameObject(izquierda ? "RellenoIzq" : "RellenoDer", typeof(RectTransform), typeof(RawImage));
        go.layer = barra.gameObject.layer;
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(barra, false);
        rt.SetAsFirstSibling();
        rt.anchorMin = new Vector2(izquierda ? 0f : 1f, 0f);
        rt.anchorMax = new Vector2(izquierda ? 0f : 1f, 1f);
        rt.pivot = new Vector2(izquierda ? 1f : 0f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        RawImage raw = go.GetComponent<RawImage>();
        Texture2D tex = img.sprite.texture;
        Rect r = img.sprite.textureRect;
        float x = r.x + r.width * 0.5f;
        raw.texture = tex;
        raw.uvRect = new Rect(x / tex.width, r.y / tex.height, 2f / tex.width, r.height / tex.height);
        raw.color = img.color;
        raw.raycastTarget = false;
        return rt;
    }

    void LateUpdate()
    {
        if (lienzo == null) return;
        Vector2 pantalla = lienzo.rect.size;

        if (fondos.Length > 0)
        {
            float escala = Mathf.Max(pantalla.x / diseno.x, pantalla.y / diseno.y);
            Vector2 tam = diseno * escala;
            foreach (RectTransform f in fondos) if (f != null) f.sizeDelta = tam;
        }

        // Espacio que sobra arriba/abajo y a los lados del área de diseño centrada.
        float extraY = Mathf.Max(0f, (pantalla.y - diseno.y) * 0.5f);
        float extraX = Mathf.Max(0f, (pantalla.x - diseno.x) * 0.5f);
        foreach (Barra b in barras)
        {
            if (b.rt == null) continue;
            Vector2 p = b.rt.anchoredPosition;
            p.y = b.yOriginal + (b.arriba ? extraY : -extraY);
            b.rt.anchoredPosition = p;
            if (b.izquierda != null) b.izquierda.sizeDelta = new Vector2(extraX + 2f, 0f);
            if (b.derecha != null) b.derecha.sizeDelta = new Vector2(extraX + 2f, 0f);
        }
    }
}

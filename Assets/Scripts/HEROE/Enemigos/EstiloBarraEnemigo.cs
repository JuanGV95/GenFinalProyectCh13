using UnityEngine;
using UnityEngine.UI;

// Le da a la barra de vida de los enemigos el estilo del HUD (Cómic acero):
// pista oscura y relleno rojo planos, sin perilla, delgada sobre la cabeza.
// No cambia el HealthBar ni el prefab de Richard: CombateEnemigo lo llama al aparecer
// el enemigo y solo cambia cómo se ve el Slider que ya trae su Canvas.
public static class EstiloBarraEnemigo
{
    static readonly Color PISTA = new Color32(0x11, 0x16, 0x1D, 0xE6);
    static readonly Color ROJO = new Color32(0xC3, 0x3A, 0x37, 0xFF);

    const float ANCHO = 160f; // en unidades del Canvas del enemigo (200 x 30)
    const float ALTO = 10f;

    public static void Aplicar(Slider s)
    {
        if (s == null) return;

        // Solo se muestra: no se puede tocar con el mouse ni con el mando.
        s.interactable = false;
        s.transition = Selectable.Transition.None;
        s.navigation = new Navigation { mode = Navigation.Mode.None };
        s.direction = Slider.Direction.LeftToRight;

        RectTransform rt = (RectTransform)s.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(ANCHO, ALTO);

        // Sin perilla.
        if (s.handleRect != null)
        {
            s.handleRect.gameObject.SetActive(false);
            s.handleRect = null;
        }

        // Pista: el hijo Background del Slider.
        Transform fondo = s.transform.Find("Background");
        if (fondo != null) Pintar(fondo, PISTA, true);

        // Relleno rojo de borde a borde.
        if (s.fillRect != null)
        {
            RectTransform area = s.fillRect.parent as RectTransform;
            if (area != null && area != rt) { Estirar(area); }
            Estirar(s.fillRect);
            Pintar(s.fillRect, ROJO, false);
        }
    }

    static void Pintar(Transform t, Color color, bool estirar)
    {
        Image img = t.GetComponent<Image>();
        if (img == null) return;
        img.sprite = null; // color plano, como en el HUD
        img.type = Image.Type.Simple;
        img.color = color;
        img.raycastTarget = false;
        if (estirar) Estirar((RectTransform)t);
    }

    static void Estirar(RectTransform r)
    {
        r.anchorMin = new Vector2(r.anchorMin.x, 0f);
        r.anchorMax = new Vector2(r.anchorMax.x, 1f);
        r.offsetMin = new Vector2(0f, 0f);
        r.offsetMax = new Vector2(0f, 0f);
        if (r.name == "Background" || r.name == "Fill Area") { r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(1f, 1f); }
    }
}

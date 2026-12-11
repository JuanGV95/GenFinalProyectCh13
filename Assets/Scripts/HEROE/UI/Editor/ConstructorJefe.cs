using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

// H-EROE > Nivel > Preparar mini jefe (barra en el HUD y jefe en la última sala)
//  1. En el prefab del HUD crea "BarraJefe" arriba al centro: nombre, Slider nativo con el estilo
//     de las barras de enemigos y la vida en números. El componente BarraJefe la maneja.
//  2. Con Level_01 abierta, si no hay mini jefe, pone el FinalBoss de Richard en la sala más lejana
//     a Maya (la última), sobre el NavMesh. Se puede mover a mano después.
// No cambia el prefab ni los scripts de Richard. Se puede ejecutar más de una vez.
public static class ConstructorJefe
{
    const string HUD = "Assets/Prefabs/UI/HUD.prefab";
    const string JEFE = "Assets/Richard/Prefabs/FinalBoss.prefab";

    static readonly Color FONDO = new Color32(0x11, 0x16, 0x1D, 0xD9);
    static readonly Color TEXTO = new Color32(0xD5, 0xD9, 0xDC, 0xFF);
    static readonly Color ROJO = new Color32(0xC3, 0x3A, 0x37, 0xFF);

    [MenuItem("H-EROE/Nivel/Preparar mini jefe (barra y última sala)")]
    static void Preparar()
    {
        string hud = CrearBarra();
        string jefe = PonerJefe();
        EditorUtility.DisplayDialog("H-EROE / Mini jefe", hud + "\n\n" + jefe +
            "\n\nLa misión ahora se gana con todos los rehenes rescatados Y el mini jefe derrotado.", "OK");
    }

    static string CrearBarra()
    {
        GameObject raiz = PrefabUtility.LoadPrefabContents(HUD);
        try
        {
            Transform viejo = raiz.transform.Find("BarraJefe");
            if (viejo != null) Object.DestroyImmediate(viejo.gameObject);

            TextMeshProUGUI modeloTexto = raiz.transform.Find("CajaAgente/Nombre")?.GetComponent<TextMeshProUGUI>();

            // Panel arriba al centro.
            GameObject panel = new GameObject("BarraJefe", typeof(RectTransform), typeof(Image));
            RectTransform rp = (RectTransform)panel.transform;
            rp.SetParent(raiz.transform, false);
            rp.anchorMin = rp.anchorMax = new Vector2(0.5f, 1f);
            rp.pivot = new Vector2(0.5f, 1f);
            rp.anchoredPosition = new Vector2(0f, -36f);
            rp.sizeDelta = new Vector2(780f, 78f);
            Image fondo = panel.GetComponent<Image>();
            fondo.color = FONDO;
            fondo.raycastTarget = false;

            // Franja roja a la izquierda, como las tarjetas del HUD.
            GameObject borde = new GameObject("Borde", typeof(RectTransform), typeof(Image));
            RectTransform rb = (RectTransform)borde.transform;
            rb.SetParent(rp, false);
            rb.anchorMin = new Vector2(0f, 0f); rb.anchorMax = new Vector2(0f, 1f);
            rb.pivot = new Vector2(0f, 0.5f);
            rb.anchoredPosition = Vector2.zero; rb.sizeDelta = new Vector2(6f, 0f);
            Image ib = borde.GetComponent<Image>(); ib.color = ROJO; ib.raycastTarget = false;

            TextMeshProUGUI nombre = Texto(rp, "Nombre", modeloTexto, "EL CAPATAZ BIÓNICO", 20, TextAlignmentOptions.Left,
                new Vector2(24f, -10f), new Vector2(520f, 26f));
            TextMeshProUGUI valor = Texto(rp, "Valor", modeloTexto, "500 / 500", 16, TextAlignmentOptions.Right,
                new Vector2(-24f, -12f), new Vector2(200f, 24f), true);

            // Slider nativo de Unity con el estilo de las barras de enemigos.
            GameObject sl = DefaultControls.CreateSlider(new DefaultControls.Resources());
            sl.name = "Barra";
            sl.transform.SetParent(rp, false);
            Slider slider = sl.GetComponent<Slider>();
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;
            EstiloBarraEnemigo.Aplicar(slider);
            RectTransform rs = (RectTransform)sl.transform;
            rs.anchorMin = new Vector2(0f, 0f); rs.anchorMax = new Vector2(1f, 0f);
            rs.pivot = new Vector2(0.5f, 0f);
            rs.anchoredPosition = new Vector2(3f, 14f);
            rs.sizeDelta = new Vector2(-54f, 16f);

            BarraJefe comp = raiz.GetComponent<BarraJefe>();
            if (comp == null) comp = raiz.AddComponent<BarraJefe>();
            comp.Configurar(panel, slider, nombre, valor);
            panel.SetActive(false);

            PrefabUtility.SaveAsPrefabAsset(raiz, HUD);
            return "Barra del jefe creada en el HUD (arriba al centro; se ve sola al entrar a la sala del jefe).";
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }

    static TextMeshProUGUI Texto(RectTransform padre, string n, TextMeshProUGUI modelo, string t, float tam,
        TextAlignmentOptions al, Vector2 pos, Vector2 tamano, bool derecha = false)
    {
        GameObject go = new GameObject(n, typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform r = (RectTransform)go.transform;
        r.SetParent(padre, false);
        r.anchorMin = r.anchorMax = derecha ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        r.pivot = derecha ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        r.anchoredPosition = pos; r.sizeDelta = tamano;
        TextMeshProUGUI tx = go.GetComponent<TextMeshProUGUI>();
        if (modelo != null) { tx.font = modelo.font; tx.fontSharedMaterial = modelo.fontSharedMaterial; }
        tx.text = t; tx.fontSize = tam; tx.color = TEXTO; tx.alignment = al;
        tx.characterSpacing = 4f; tx.raycastTarget = false; tx.textWrappingMode = TextWrappingModes.NoWrap;
        // Se traduce con la tabla de idioma, como el resto del HUD.
        if (!derecha) go.AddComponent<TextoLocalizado>();
        return tx;
    }

    static string PonerJefe()
    {
        if (Object.FindFirstObjectByType<MiniBossManager>() != null)
            return "El mini jefe ya está en la escena abierta (no se movió).";
        if (Object.FindFirstObjectByType<HUDJuego>() == null)
            return "Para poner al jefe, abre Level_01 y vuelve a ejecutar el menú.";

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(JEFE);
        if (prefab == null) return $"No encontré {JEFE}.";

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        Vector3 inicio = jugador != null ? jugador.transform.position : Vector3.zero;

        ZonaPatrulla ultima = null; float mejor = -1f;
        foreach (ZonaPatrulla z in Object.FindObjectsByType<ZonaPatrulla>(FindObjectsSortMode.None))
        {
            float d = Vector3.Distance(inicio, z.GetComponent<BoxCollider>().bounds.center);
            if (d > mejor) { mejor = d; ultima = z; }
        }
        if (ultima == null) return "No encontré salas (ZonaPatrulla) en la escena.";

        Bounds b = ultima.GetComponent<BoxCollider>().bounds;
        Vector3 pos = new Vector3(b.center.x, b.min.y, b.center.z);
        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 6f, NavMesh.AllAreas)) pos = hit.position;

        GameObject jefe = (GameObject)PrefabUtility.InstantiatePrefab(prefab, ultima.gameObject.scene);
        jefe.transform.position = pos;
        Undo.RegisterCreatedObjectUndo(jefe, "Mini jefe");
        EditorSceneManager.MarkSceneDirty(jefe.scene);
        Selection.activeGameObject = jefe;
        return $"Mini jefe puesto en la sala \"{ultima.name}\" (la más lejana a Maya). Revísalo, muévelo si hace falta y guarda la escena (Ctrl + S).";
    }
}

// TEMPORAL: conecta las piezas del nivel. Bórralo (con su carpeta) cuando todo funcione.
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class ConfiguradorNivel
{
    const string HUD_PREFAB = "Assets/Prefabs/UI/HUD.prefab";
    const string ESCENA_NIVEL = "Assets/Scenes/Level_01.unity";

    [MenuItem("H-EROE/Nivel/Conectar todo")]
    public static void ConectarTodo()
    {
        int enemigos = PrepararEnemigos();
        bool aviso = AgregarAvisoAlHUD();
        bool build = AgregarNivelABuild();
        Debug.Log($"[H-EROE] Listo. Enemigos preparados: {enemigos}. Aviso en el HUD: {(aviso ? "agregado" : "ya existía")}. " +
                  $"Level_01 en Build Settings: {(build ? "agregado" : "ya estaba")}.");
    }

    // ---------------------------------------------------------------- enemigos

    [MenuItem("H-EROE/Nivel/Preparar enemigos (combate)")]
    public static int PrepararEnemigos()
    {
        int capaHurtbox = LayerMask.NameToLayer("HurtBox");
        if (capaHurtbox < 0) { Debug.LogError("[H-EROE] No existe la capa HurtBox."); return 0; }

        int listos = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            if (asset == null || asset.GetComponent<Enemy1Manager>() == null) continue;

            GameObject raiz = PrefabUtility.LoadPrefabContents(ruta);
            bool cambio = false;

            if (raiz.GetComponent<CombatTarget>() == null) { raiz.AddComponent<CombatTarget>(); cambio = true; }
            if (raiz.GetComponent<CombateEnemigo>() == null) { raiz.AddComponent<CombateEnemigo>(); cambio = true; }

            if (raiz.GetComponentInChildren<Hurtbox>(true) == null)
            {
                var hijo = new GameObject("Hurtbox");
                hijo.layer = capaHurtbox;
                hijo.transform.SetParent(raiz.transform, false);
                var capsula = hijo.AddComponent<CapsuleCollider>();
                capsula.isTrigger = true;
                CapsuleCollider cuerpo = raiz.GetComponent<CapsuleCollider>();
                if (cuerpo != null)
                {
                    capsula.center = cuerpo.center;
                    capsula.radius = cuerpo.radius * 1.1f;
                    capsula.height = cuerpo.height * 1.1f;
                    capsula.direction = cuerpo.direction;
                }
                else
                {
                    capsula.center = new Vector3(0f, 1f, 0f);
                    capsula.radius = 0.5f;
                    capsula.height = 2f;
                }
                hijo.AddComponent<Hurtbox>();
                cambio = true;
            }

            if (cambio) PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
            PrefabUtility.UnloadPrefabContents(raiz);
            listos++;
            Debug.Log($"[H-EROE] Enemigo preparado: {ruta}" + (cambio ? "" : " (ya estaba listo)"));
        }
        return listos;
    }

    // ---------------------------------------------------------------- aviso del HUD

    [MenuItem("H-EROE/Nivel/Agregar aviso [E] al HUD")]
    public static bool AgregarAvisoAlHUD()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(HUD_PREFAB) == null)
        { Debug.LogError("[H-EROE] No encuentro " + HUD_PREFAB); return false; }

        GameObject hud = PrefabUtility.LoadPrefabContents(HUD_PREFAB);
        HUDJuego juego = hud.GetComponent<HUDJuego>();
        if (juego == null || hud.GetComponentInChildren<CajaAviso>(true) != null)
        {
            PrefabUtility.UnloadPrefabContents(hud);
            return false;
        }

        TMP_FontAsset black = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Orbitron-Black SDF.asset");
        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Orbitron-Bold SDF.asset");

        // Caja abajo al centro, encima de la radio: [E] LIBERAR REHÉN
        var caja = new GameObject("CajaAviso", typeof(RectTransform), typeof(CanvasGroup));
        var rt = (RectTransform)caja.transform;
        rt.SetParent(hud.transform, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0f);
        rt.sizeDelta = new Vector2(320f, 44f);
        rt.anchoredPosition = new Vector2(0f, 240f);
        var grupo = caja.GetComponent<CanvasGroup>();
        grupo.alpha = 0f; grupo.interactable = false; grupo.blocksRaycasts = false;

        Imagen(rt, "Fondo", new Color(0.043f, 0.059f, 0.078f, 0.88f), Vector2.zero, new Vector2(320f, 44f));
        Imagen(rt, "TeclaFondo", new Color(0.835f, 0.851f, 0.863f, 1f), new Vector2(10f, 8f), new Vector2(28f, 28f));
        TMP_Text tecla = Texto(rt, "Tecla", "E", black, 16f, new Color(0.067f, 0.086f, 0.114f), new Vector2(10f, 8f), new Vector2(28f, 28f), TextAlignmentOptions.Center);
        TMP_Text texto = Texto(rt, "Texto", "LIBERAR REHÉN", bold, 16f, new Color(0.835f, 0.851f, 0.863f), new Vector2(50f, 8f), new Vector2(260f, 28f), TextAlignmentOptions.MidlineLeft);

        CajaAviso aviso = caja.AddComponent<CajaAviso>();
        Asignar(aviso, "tecla", tecla);
        Asignar(aviso, "texto", texto);
        Asignar(aviso, "grupo", grupo);
        Asignar(juego, "aviso", aviso);

        PrefabUtility.SaveAsPrefabAsset(hud, HUD_PREFAB);
        PrefabUtility.UnloadPrefabContents(hud);
        return true;
    }

    // ---------------------------------------------------------------- build settings

    [MenuItem("H-EROE/Nivel/Agregar Level_01 a Build Settings")]
    public static bool AgregarNivelABuild()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ESCENA_NIVEL) == null)
        { Debug.LogError("[H-EROE] No encuentro " + ESCENA_NIVEL); return false; }
        var escenas = EditorBuildSettings.scenes.ToList();
        if (escenas.Any(e => e.path == ESCENA_NIVEL)) return false;
        escenas.Add(new EditorBuildSettingsScene(ESCENA_NIVEL, true));
        EditorBuildSettings.scenes = escenas.ToArray();
        return true;
    }

    // ---------------------------------------------------------------- ayudas

    static void Imagen(RectTransform padre, string nombre, Color color, Vector2 pos, Vector2 tam)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        Colocar((RectTransform)go.transform, padre, pos, tam);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    static TMP_Text Texto(RectTransform padre, string nombre, string valor, TMP_FontAsset fuente, float tam, Color color,
                          Vector2 pos, Vector2 size, TextAlignmentOptions alineacion)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        Colocar((RectTransform)go.transform, padre, pos, size);
        var t = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null) t.font = fuente;
        t.text = valor; t.fontSize = tam; t.color = color; t.alignment = alineacion;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
        return t;
    }

    static void Colocar(RectTransform rt, RectTransform padre, Vector2 pos, Vector2 tam)
    {
        rt.SetParent(padre, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = tam;
        rt.anchoredPosition = new Vector2(pos.x, -pos.y);
    }

    static void Asignar(Object componente, string campo, Object valor)
    {
        var so = new SerializedObject(componente);
        so.FindProperty(campo).objectReferenceValue = valor;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}

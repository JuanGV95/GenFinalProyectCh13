using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// H-EROE > Personaje > Crear prefab de Maya
// Crea Assets/Prefabs/Maya.prefab a partir del jugador de Andrés ("Player Prefab Temporal"),
// con TODOS sus scripts (movimiento, combate, vida, input, cámara) y el modelo de Maya
// que esté en Assets/Characters/Maya (el primer .fbx de esa carpeta).
// No toca el prefab de Andrés ni ninguna escena: solo crea un prefab nuevo para arrastrar.
//
// Dos casos, según el FBX:
//  - Con esqueleto (rig de Mixamo o de Blender): se importa como Humanoid, usa el Animator de Andrés
//    y los hitboxes de manos y pies se pasan a los huesos de Maya. Se anima de verdad.
//  - Sin esqueleto (como maya_v2.fbx de hoy): Maya se ve y se mueve con los scripts, pero queda
//    en T-pose. El muñeco de Mixamo queda invisible dentro del prefab para que las animaciones
//    y los golpes sigan funcionando. Cuando llegue el FBX con rig, se ejecuta el menú otra vez.
// Si en el proyecto hay una textura llamada maya_layout*.png, se le pone como color base.
public static class ConstructorMaya
{
    const string CARPETA_MODELO = "Assets/Characters/Maya";
    const string PREFAB_JUGADOR = "Assets/Prefabs/Player Prefab Temporal.prefab";
    const string PREFAB_MAYA = "Assets/Prefabs/Maya.prefab";

    [MenuItem("H-EROE/Personaje/Crear prefab de Maya")]
    static void Crear()
    {
        string fbx = BuscarFbx();
        if (fbx == null) { Aviso($"No hay ningún .fbx en {CARPETA_MODELO}."); return; }
        GameObject jugadorAsset = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_JUGADOR);
        if (jugadorAsset == null) { Aviso($"No encontré {PREFAB_JUGADOR}."); return; }

        bool conRig = ImportarComoHumanoid(fbx);
        GameObject modeloAsset = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);

        // Copia suelta del jugador de Andrés (su prefab no se modifica).
        GameObject raiz = (GameObject)PrefabUtility.InstantiatePrefab(jugadorAsset);
        PrefabUtility.UnpackPrefabInstance(raiz, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        raiz.name = "Maya";
        // En Level_01 el jugador tiene la etiqueta Player puesta en la escena, no en el prefab de Andrés.
        // Los rehenes, las salas, la radio y el mini jefe buscan al héroe por esa etiqueta.
        raiz.tag = "Player";

        Animator animViejo = raiz.GetComponentInChildren<Animator>(true);
        if (animViejo == null) { Object.DestroyImmediate(raiz); Aviso("El prefab del jugador no tiene Animator."); return; }
        GameObject muneco = animViejo.gameObject;

        // Modelo de Maya como hijo de la raíz, con la altura del muñeco actual y los pies en el mismo piso.
        GameObject maya = (GameObject)PrefabUtility.InstantiatePrefab(modeloAsset);
        PrefabUtility.UnpackPrefabInstance(maya, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        maya.name = "Modelo Maya";
        maya.transform.SetParent(raiz.transform, false);
        maya.transform.localPosition = Vector3.zero;
        maya.transform.localRotation = Quaternion.identity;
        Ajustar(maya, muneco, raiz.transform);
        PonerTextura(maya);

        string modo;
        Animator animMaya = maya.GetComponent<Animator>();
        if (animMaya == null) animMaya = maya.AddComponent<Animator>();
        Avatar avatar = conRig ? AvatarDe(fbx) : null;

        if (avatar != null && avatar.isValid && avatar.isHuman)
        {
            // Rig humanoide: Maya usa el Animator de Andrés y los hitboxes pasan a sus huesos.
            animMaya.avatar = avatar;
            animMaya.runtimeAnimatorController = animViejo.runtimeAnimatorController;
            animMaya.applyRootMotion = animViejo.applyRootMotion;
            animMaya.cullingMode = animViejo.cullingMode;
            int movidos = PasarHitboxes(animViejo, animMaya);
            Object.DestroyImmediate(muneco);
            modo = $"con esqueleto: usa las animaciones de Andrés ({movidos} hitboxes pasados a los huesos de Maya).";
        }
        else
        {
            // Sin rig: Maya no tiene huesos. El muñeco de Mixamo queda invisible para que
            // HeroAnimationController y los hitboxes sigan funcionando.
            Object.DestroyImmediate(animMaya);
            foreach (Renderer r in muneco.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
            muneco.name += " (invisible, solo animación y golpes)";
            modo = "SIN esqueleto: Maya se mueve con los scripts pero queda en T-pose.\n\n" +
                   "Para que se anime: subir el FBX a Mixamo (auto-rigger), descargarlo como FBX con skin en T-pose, " +
                   $"ponerlo en {CARPETA_MODELO} en lugar de este y ejecutar el menú otra vez.";
        }

        Directory.CreateDirectory(Path.GetDirectoryName(PREFAB_MAYA));
        PrefabUtility.SaveAsPrefabAsset(raiz, PREFAB_MAYA);
        Object.DestroyImmediate(raiz);
        AssetDatabase.SaveAssets();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_MAYA);
        EditorGUIUtility.PingObject(Selection.activeObject);

        Aviso($"Listo: {PREFAB_MAYA}\n\nModelo: {Path.GetFileName(fbx)}, {modo}\n\n" +
              "Para probarla: arrastra el prefab a Level_01 en lugar de \"Player Prefab Temporal\" (o desactiva ese) y dale Play.");
    }

    static string BuscarFbx()
    {
        if (!AssetDatabase.IsValidFolder(CARPETA_MODELO)) return null;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { CARPETA_MODELO }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            if (ruta.ToLowerInvariant().EndsWith(".fbx")) return ruta;
        }
        return null;
    }

    // Intenta importarlo como Humanoid. Si el FBX no trae huesos, lo deja como Generic sin avatar.
    static bool ImportarComoHumanoid(string ruta)
    {
        ModelImporter imp = (ModelImporter)AssetImporter.GetAtPath(ruta);
        imp.importAnimation = false;
        imp.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        imp.animationType = ModelImporterAnimationType.Human;
        imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        imp.SaveAndReimport();
        Avatar a = AvatarDe(ruta);
        if (a != null && a.isValid && a.isHuman) return true;

        imp.animationType = ModelImporterAnimationType.None;
        imp.SaveAndReimport();
        return false;
    }

    static Avatar AvatarDe(string ruta)
    {
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(ruta))
            if (o is Avatar a) return a;
        return null;
    }

    // Misma altura que el muñeco actual y los pies en el mismo piso.
    static void Ajustar(GameObject maya, GameObject muneco, Transform raiz)
    {
        Bounds bm = Limites(muneco), by = Limites(maya);
        if (by.size.y > 0.0001f && bm.size.y > 0.0001f)
        {
            float escala = bm.size.y / by.size.y;
            maya.transform.localScale *= escala;
            by = Limites(maya);
        }
        Vector3 mover = new Vector3(bm.center.x - by.center.x, bm.min.y - by.min.y, bm.center.z - by.center.z);
        maya.transform.position += mover;
    }

    static Bounds Limites(GameObject go)
    {
        Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }

    // Cada hitbox/hurtbox que colgaba de un hueso del muñeco pasa al mismo hueso de Maya.
    static int PasarHitboxes(Animator viejo, Animator nuevo)
    {
        var huesoDe = new Dictionary<Transform, HumanBodyBones>();
        for (int i = 0; i < (int)HumanBodyBones.LastBone; i++)
        {
            Transform t = viejo.GetBoneTransform((HumanBodyBones)i);
            if (t != null && !huesoDe.ContainsKey(t)) huesoDe[t] = (HumanBodyBones)i;
        }
        var mover = new List<Transform>();
        foreach (Transform t in viejo.GetComponentsInChildren<Transform>(true))
        {
            if (t == viejo.transform || huesoDe.ContainsKey(t)) continue;
            if (t.GetComponent<AttackHitbox>() != null || t.GetComponent<Hurtbox>() != null) mover.Add(t);
        }
        int n = 0;
        foreach (Transform t in mover)
        {
            Transform p = t.parent;
            while (p != null && !huesoDe.ContainsKey(p)) p = p.parent;
            if (p == null) continue;
            Transform destino = nuevo.GetBoneTransform(huesoDe[p]);
            if (destino == null) continue;
            Vector3 lp = t.localPosition; Quaternion lr = t.localRotation;
            t.SetParent(destino, false);
            t.localPosition = lp; t.localRotation = lr;
            n++;
        }
        return n;
    }

    static void PonerTextura(GameObject maya)
    {
        string[] g = AssetDatabase.FindAssets("maya_layout t:Texture2D");
        if (g.Length == 0) return;
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(g[0]));
        Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        string ruta = CARPETA_MODELO + "/Maya.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, ruta); }
        m.shader = s;
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
        EditorUtility.SetDirty(m);
        foreach (Renderer r in maya.GetComponentsInChildren<Renderer>(true))
        {
            Material[] ms = r.sharedMaterials;
            for (int i = 0; i < ms.Length; i++) ms[i] = m;
            r.sharedMaterials = ms;
        }
    }

    static void Aviso(string t) => EditorUtility.DisplayDialog("H-EROE / Maya", t, "OK");
}

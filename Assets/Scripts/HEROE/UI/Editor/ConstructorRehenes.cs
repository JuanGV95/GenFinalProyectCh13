using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// H-EROE > Nivel > Cambiar rehenes por personajes (Floreswa)
// Con Level_01 abierta: a cada objeto con el componente Rehen le esconde el cilindro (su MeshRenderer)
// y le pone dentro uno de los personajes de Assets/Floreswa/Prefabs (male01_1 ... male03_3), alternándolos,
// con los pies en el piso, 1,75 m de alto y mirando hacia un lado al azar.
// No cambia Rehen.cs: el rescate, el aviso y el conteo siguen igual (el rehén sigue siendo el mismo objeto).
// Se puede ejecutar más de una vez (cambia el personaje anterior por uno nuevo). Ctrl + Z lo deshace.
public static class ConstructorRehenes
{
    const string CARPETA = "Assets/Floreswa/Prefabs";
    const string NOMBRE_MODELO = "Modelo rehén";
    const float ALTURA = 1.75f;

    [MenuItem("H-EROE/Nivel/Cambiar rehenes por personajes (Floreswa)")]
    static void Cambiar()
    {
        Rehen[] rehenes = Object.FindObjectsByType<Rehen>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (rehenes.Length == 0) { Aviso("No hay rehenes en la escena abierta. Abre Level_01."); return; }

        List<GameObject> modelos = new List<GameObject>();
        foreach (string g in AssetDatabase.FindAssets("t:Prefab male", new[] { CARPETA }))
        {
            GameObject p = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g));
            if (p != null && p.name.StartsWith("male")) modelos.Add(p);
        }
        if (modelos.Count == 0) { Aviso($"No encontré personajes male* en {CARPETA}."); return; }
        modelos.Sort((a, b) => string.CompareOrdinal(a.name, b.name));

        // Alterna modelo (male01, male02, male03) y variante de color (_1, _2, _3).
        int[] orden = { 0, 4, 8, 1, 5, 6, 2, 3, 7 };
        int n = 0;
        foreach (Rehen r in rehenes)
        {
            Transform t = r.transform;
            Undo.RegisterFullObjectHierarchyUndo(r.gameObject, "Rehenes");

            // Piso: el del personaje anterior si ya se había cambiado; si no, el del cilindro.
            Transform viejo = t.Find(NOMBRE_MODELO);
            float piso;
            if (viejo != null)
            {
                piso = Limites(viejo.gameObject).min.y;
                Undo.DestroyObjectImmediate(viejo.gameObject);
            }
            else
            {
                Bounds b = Limites(r.gameObject);
                piso = b.size.y > 0.001f ? b.min.y : t.position.y;
            }
            foreach (Renderer mr in r.GetComponentsInChildren<Renderer>(true))
            {
                Undo.RecordObject(mr, "Rehenes");
                mr.enabled = false;
            }

            GameObject prefab = modelos[orden[n % orden.Length] % modelos.Count];
            GameObject m = (GameObject)PrefabUtility.InstantiatePrefab(prefab, r.gameObject.scene);
            Undo.RegisterCreatedObjectUndo(m, "Rehenes");
            m.name = NOMBRE_MODELO;
            m.transform.SetParent(t, false);
            m.transform.localPosition = Vector3.zero;
            m.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            // Escala a 1,75 m del mundo, sin importar la escala del cilindro.
            m.transform.localScale = Vector3.one;
            Bounds bm = Limites(m);
            if (bm.size.y > 0.001f)
            {
                float factor = ALTURA / bm.size.y;
                m.transform.localScale = Vector3.Scale(Vector3.one * factor, Inverso(t.lossyScale));
                bm = Limites(m);
            }
            // Pies en el piso del cilindro y centrado en él.
            m.transform.position += new Vector3(t.position.x - bm.center.x, piso - bm.min.y, t.position.z - bm.center.z);
            n++;
        }
        EditorSceneManager.MarkSceneDirty(rehenes[0].gameObject.scene);
        Aviso($"Listo: {n} rehenes ahora son personajes. Guarda la escena (Ctrl + S).\n\n" +
              "El cilindro solo quedó escondido (su collider y el componente Rehen siguen igual).");
    }

    static Vector3 Inverso(Vector3 s) =>
        new Vector3(Mathf.Approximately(s.x, 0f) ? 1f : 1f / s.x, Mathf.Approximately(s.y, 0f) ? 1f : 1f / s.y, Mathf.Approximately(s.z, 0f) ? 1f : 1f / s.z);

    static Bounds Limites(GameObject go)
    {
        Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }

    static void Aviso(string t) => EditorUtility.DisplayDialog("H-EROE / Rehenes", t, "OK");
}

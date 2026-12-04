using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// H-EROE > Nivel > Volver multable (baja $25 / media $75 / alta $200)
// Selecciona en la escena los objetos que Maya puede romper (monitores, sillas, plantas, vitrinas…)
// y elige la multa. A cada uno le agrega:
//   - CombatTarget (de Andrés) + ObjetoMultable (el que cobra la multa),
//   - un hijo "ZonaMulta" con un BoxCollider de disparo del tamaño del objeto, Hurtbox (de Andrés)
//     y la capa HurtBox, que es lo que detectan los golpes de Maya,
//   - quita "Batching Static" para que el objeto se pueda mover al romperse.
// H-EROE > Nivel > Quitar multa de lo seleccionado deshace todo.
public static class ConstructorMultas
{
    [MenuItem("H-EROE/Nivel/Volver multable (baja $25)")]
    static void Baja() => Volver(25);
    [MenuItem("H-EROE/Nivel/Volver multable (media $75)")]
    static void Media() => Volver(75);
    [MenuItem("H-EROE/Nivel/Volver multable (alta $200)")]
    static void Alta() => Volver(200);

    [MenuItem("H-EROE/Nivel/Volver multable (baja $25)", true)]
    [MenuItem("H-EROE/Nivel/Volver multable (media $75)", true)]
    [MenuItem("H-EROE/Nivel/Volver multable (alta $200)", true)]
    [MenuItem("H-EROE/Nivel/Quitar multa de lo seleccionado", true)]
    static bool HaySeleccion() => Selection.gameObjects.Length > 0;

    static void Volver(int multa)
    {
        int capa = LayerMask.NameToLayer("HurtBox");
        if (capa < 0)
        {
            EditorUtility.DisplayDialog("H-EROE", "No existe la capa HurtBox en el proyecto.", "OK");
            return;
        }
        int n = 0;
        foreach (GameObject go in Selection.gameObjects)
        {
            if (EditorUtility.IsPersistent(go)) continue; // solo objetos de la escena
            if (go.GetComponentInParent<HUDJuego>() != null || go.GetComponent<CombateEnemigo>() != null) continue;
            Undo.RegisterFullObjectHierarchyUndo(go, "Volver multable");

            if (go.GetComponent<CombatTarget>() == null) Undo.AddComponent<CombatTarget>(go);
            ObjetoMultable om = go.GetComponent<ObjetoMultable>();
            if (om == null) om = Undo.AddComponent<ObjetoMultable>(go);
            om.Configurar(multa);
            EditorUtility.SetDirty(om);

            Transform zona = go.transform.Find("ZonaMulta");
            if (zona == null)
            {
                GameObject z = new GameObject("ZonaMulta");
                Undo.RegisterCreatedObjectUndo(z, "Volver multable");
                z.transform.SetParent(go.transform, false);
                zona = z.transform;
            }
            zona.gameObject.layer = capa;
            BoxCollider caja = zona.GetComponent<BoxCollider>();
            if (caja == null) caja = Undo.AddComponent<BoxCollider>(zona.gameObject);
            caja.isTrigger = true;
            Bounds b = om.LimitesLocales();
            caja.center = b.center;
            caja.size = b.size + Vector3.one * 0.1f;
            if (zona.GetComponent<Hurtbox>() == null) Undo.AddComponent<Hurtbox>(zona.gameObject);

            StaticEditorFlags f = GameObjectUtility.GetStaticEditorFlags(go);
            GameObjectUtility.SetStaticEditorFlags(go, f & ~StaticEditorFlags.BatchingStatic);
            n++;
        }
        if (n > 0) EditorSceneManager.MarkSceneDirty(Selection.activeGameObject.scene);
        Debug.Log($"[H-EROE] {n} objetos ahora generan una multa de ${multa} al romperse. Guarda la escena.");
    }

    [MenuItem("H-EROE/Nivel/Quitar multa de lo seleccionado")]
    static void Quitar()
    {
        foreach (GameObject go in Selection.gameObjects)
        {
            Transform zona = go.transform.Find("ZonaMulta");
            if (zona != null) Undo.DestroyObjectImmediate(zona.gameObject);
            ObjetoMultable om = go.GetComponent<ObjetoMultable>();
            if (om != null) Undo.DestroyObjectImmediate(om);
            CombatTarget ct = go.GetComponent<CombatTarget>();
            if (ct != null && go.GetComponent<IDamageable>() == null) Undo.DestroyObjectImmediate(ct);
        }
        if (Selection.activeGameObject != null) EditorSceneManager.MarkSceneDirty(Selection.activeGameObject.scene);
    }
}

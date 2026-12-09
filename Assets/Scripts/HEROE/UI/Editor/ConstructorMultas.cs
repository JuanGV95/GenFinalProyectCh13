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
    // Golpes de Maya para romper cualquier objeto multable (se puede cambiar por objeto en el Inspector).
    const int GOLPES = 2;

    // Barra de menú superior: H-EROE > Nivel > ...  (se activan con objetos seleccionados en la escena)
    [MenuItem("H-EROE/Nivel/Volver multable (baja $25)")]
    static void Baja() => Volver(25);
    [MenuItem("H-EROE/Nivel/Volver multable (media $75)")]
    static void Media() => Volver(75);
    [MenuItem("H-EROE/Nivel/Volver multable (alta $200)")]
    static void Alta() => Volver(200);

    // Clic derecho en la Jerarquía: H-EROE > Volver multable > ...
    [MenuItem("GameObject/H-EROE/Volver multable/Baja $25", false, 20)]
    static void BajaJerarquia() => VolverUnaVez(25);
    [MenuItem("GameObject/H-EROE/Volver multable/Media $75", false, 21)]
    static void MediaJerarquia() => VolverUnaVez(75);
    [MenuItem("GameObject/H-EROE/Volver multable/Alta $200", false, 22)]
    static void AltaJerarquia() => VolverUnaVez(200);
    [MenuItem("GameObject/H-EROE/Volver multable/Quitar multa", false, 40)]
    static void QuitarJerarquia() { if (UnaVez()) Quitar(); }

    [MenuItem("H-EROE/Nivel/Volver multable (baja $25)", true)]
    [MenuItem("H-EROE/Nivel/Volver multable (media $75)", true)]
    [MenuItem("H-EROE/Nivel/Volver multable (alta $200)", true)]
    [MenuItem("H-EROE/Nivel/Quitar multa de lo seleccionado", true)]
    [MenuItem("GameObject/H-EROE/Volver multable/Baja $25", true)]
    [MenuItem("GameObject/H-EROE/Volver multable/Media $75", true)]
    [MenuItem("GameObject/H-EROE/Volver multable/Alta $200", true)]
    [MenuItem("GameObject/H-EROE/Volver multable/Quitar multa", true)]
    static bool HaySeleccion() => Selection.gameObjects.Length > 0;

    // El clic derecho con varios objetos seleccionados puede llamar al menú una vez por objeto:
    // con esto se aplica una sola vez a toda la selección.
    static double ultimaVez = -1;
    static bool UnaVez()
    {
        if (EditorApplication.timeSinceStartup - ultimaVez < 0.3) return false;
        ultimaVez = EditorApplication.timeSinceStartup;
        return true;
    }
    static void VolverUnaVez(int multa) { if (UnaVez()) Volver(multa); }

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
            om.Configurar(multa, GOLPES);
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
        Debug.Log($"[H-EROE] {n} objetos ahora se rompen con {GOLPES} golpes y generan una multa de ${multa}. Guarda la escena.");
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

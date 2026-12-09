using UnityEditor;
using UnityEngine;

// GameObject > H-EROE > Mensaje de radio: crea una zona de mensaje frente a la cámara de la escena.
public static class ConstructorRadio
{
    [MenuItem("GameObject/H-EROE/Mensaje de radio", false, 10)]
    private static void Crear(MenuCommand comando)
    {
        GameObject go = new GameObject("MensajeRadio");
        GameObjectUtility.SetParentAndAlign(go, comando.context as GameObject);
        if (comando.context == null && SceneView.lastActiveSceneView != null)
            go.transform.position = SceneView.lastActiveSceneView.pivot;
        BoxCollider caja = go.AddComponent<BoxCollider>();
        caja.isTrigger = true;
        caja.size = new Vector3(4f, 3f, 4f);
        caja.center = new Vector3(0f, 1.5f, 0f);
        go.AddComponent<MensajeRadio>();
        Undo.RegisterCreatedObjectUndo(go, "Mensaje de radio");
        Selection.activeGameObject = go;
    }
}

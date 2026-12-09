using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// H-EROE > Selección de misión > Pestañas con botones y textos nuevos
// Con la escena SeleccionMision abierta:
//   - Pestana1..4 pasan a ser Buttons nativos (el texto PestanaTextoN queda como hijo de su pestaña)
//     y su On Click () llama a PestanasActos.Seleccionar(n).
//   - TeclaQ / TeclaE pasan a ser Buttons con On Click () a Anterior() / Siguiente().
//   - "PAGO POR CORRIDA" -> "RECOMPENSA DEL CONTRATO" y "MEJOR / CORRIDAS" -> "MEJOR / COMPLETADO".
// Se puede ejecutar más de una vez. Después, guardar la escena (Ctrl + S).
public static class ConstructorPestanas
{
    static readonly (string viejo, string nuevo)[] TEXTOS =
    {
        ("PAGO POR CORRIDA", "RECOMPENSA DEL CONTRATO"),
        ("MEJOR / CORRIDAS", "MEJOR / COMPLETADO"),
    };

    [MenuItem("H-EROE/Selección de misión/Pestañas con botones y textos nuevos")]
    static void Construir()
    {
        SeleccionMision seleccion = Object.FindFirstObjectByType<SeleccionMision>(FindObjectsInactive.Include);
        if (seleccion == null)
        {
            EditorUtility.DisplayDialog("H-EROE", "Abre primero la escena SeleccionMision (Assets/Scenes/UI).", "OK");
            return;
        }
        Transform panel = seleccion.transform;

        // 1. Textos de las tarjetas.
        int textos = 0;
        foreach (TextMeshProUGUI t in panel.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            foreach (var (viejo, nuevo) in TEXTOS)
            {
                if (t.text != viejo) continue;
                Undo.RecordObject(t, "Textos de misión");
                t.text = nuevo;
                float ancho = ((RectTransform)t.transform).rect.width;
                if (t.GetPreferredValues(nuevo).x > ancho)
                {
                    // Si no cabe, se achica solo (Auto Size de TextMeshPro) en vez de salirse de la tarjeta.
                    t.fontSizeMax = t.fontSize;
                    t.fontSizeMin = Mathf.Min(8f, t.fontSize);
                    t.enableAutoSizing = true;
                }
                EditorUtility.SetDirty(t);
                textos++;
            }
        }

        // 2. Pestañas.
        PestanasActos pestanas = panel.GetComponent<PestanasActos>();
        if (pestanas == null) pestanas = Undo.AddComponent<PestanasActos>(panel.gameObject);

        Image img1 = Buscar(panel, "Pestana1")?.GetComponent<Image>();
        Image img2 = Buscar(panel, "Pestana2")?.GetComponent<Image>();
        if (img1 == null || img2 == null)
        {
            EditorUtility.DisplayDialog("H-EROE", "No encontré Pestana1 / Pestana2 en la escena.", "OK");
            return;
        }
        // La primera vez, Pestana1 tiene el dibujo de pestaña activa y Pestana2 el de inactiva.
        SerializedObject sp = new SerializedObject(pestanas);
        Sprite activa = sp.FindProperty("spriteActiva").objectReferenceValue as Sprite;
        Sprite inactiva = sp.FindProperty("spriteInactiva").objectReferenceValue as Sprite;
        if (activa == null) activa = img1.sprite;
        if (inactiva == null) inactiva = img2.sprite;

        string idActo = IdMisionDeActo(seleccion);
        string[] nombres = { "ACTO I", "ACTO II", "ACTO III", "REJUGABLES" };
        PestanaActo[] lista = new PestanaActo[4];
        for (int i = 0; i < 4; i++)
        {
            Transform tab = Buscar(panel, "Pestana" + (i + 1));
            if (tab == null) continue;
            Transform tx = Buscar(panel, "PestanaTexto" + (i + 1));
            if (tx != null && tx.parent != tab)
            {
                Undo.SetTransformParent(tx, tab, "Pestañas");
                tx.SetAsLastSibling();
            }
            TextMeshProUGUI texto = tx != null ? tx.GetComponent<TextMeshProUGUI>() : null;
            if (texto != null) { Undo.RecordObject(texto, "Pestañas"); texto.raycastTarget = false; }

            Button b = HacerBoton(tab.gameObject);
            UnityEventTools.AddIntPersistentListener(b.onClick, pestanas.Seleccionar, i);

            PestanaActo p = new PestanaActo { nombre = nombres[i], boton = b, texto = texto };
            switch (i)
            {
                case 0: p.desbloqueo = PestanaActo.Desbloqueo.Abierta; break;
                case 1:
                    p.desbloqueo = PestanaActo.Desbloqueo.AlCompletarMision;
                    p.idMisionRequerida = idActo;
                    p.avisoCerrada = "EL ACTO II SE ABRE AL COMPLETAR LA MISIÓN DE ACTO.";
                    break;
                case 2: p.avisoCerrada = "EL ACTO III SE ABRE AL TERMINAR EL ACTO II."; break;
                case 3: p.avisoCerrada = "LAS MISIONES REJUGABLES SE ABREN AL TERMINAR EL ACTO I."; break;
            }
            lista[i] = p;
        }

        Undo.RecordObject(pestanas, "Pestañas");
        pestanas.Configurar(seleccion, lista, activa, inactiva);
        EditorUtility.SetDirty(pestanas);

        // 3. Teclas [Q] y [E] como botones.
        Transform q = Buscar(panel, "TeclaQ");
        if (q != null) UnityEventTools.AddVoidPersistentListener(HacerBoton(q.gameObject).onClick, pestanas.Anterior);
        Transform e = Buscar(panel, "TeclaE");
        if (e != null) UnityEventTools.AddVoidPersistentListener(HacerBoton(e.gameObject).onClick, pestanas.Siguiente);

        // 4. SeleccionMision conoce las pestañas (para la ayuda [Q/E] PESTAÑA de la barra inferior).
        SerializedObject ss = new SerializedObject(seleccion);
        ss.FindProperty("pestanas").objectReferenceValue = pestanas;
        ss.ApplyModifiedProperties();

        pestanas.Mostrar();
        EditorSceneManager.MarkSceneDirty(seleccion.gameObject.scene);
        Selection.activeGameObject = pestanas.gameObject;
        EditorUtility.DisplayDialog("H-EROE",
            $"Listo: 4 pestañas y las teclas Q / E ahora son Buttons, y se cambiaron {textos} textos.\n\nGuarda la escena (Ctrl + S).", "OK");
    }

    // Button nativo: clic con el mouse, tinte al pasar por encima, sin navegación con flechas.
    // Los listeners anteriores se quitan para que ejecutar el menú dos veces no los duplique.
    static Button HacerBoton(GameObject go)
    {
        Image img = go.GetComponent<Image>();
        if (img != null) { Undo.RecordObject(img, "Pestañas"); img.raycastTarget = true; }
        Button b = go.GetComponent<Button>();
        if (b == null) b = Undo.AddComponent<Button>(go);
        Undo.RecordObject(b, "Pestañas");
        b.targetGraphic = img;
        b.transition = Selectable.Transition.ColorTint;
        ColorBlock c = ColorBlock.defaultColorBlock;
        c.normalColor = Color.white;
        c.highlightedColor = new Color32(255, 205, 204, 255); // toque del rojo #C33A37
        c.pressedColor = new Color32(195, 58, 55, 255);
        c.selectedColor = Color.white;
        c.fadeDuration = 0.08f;
        b.colors = c;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        for (int i = b.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(b.onClick, i);
        EditorUtility.SetDirty(b);
        return b;
    }

    static string IdMisionDeActo(SeleccionMision seleccion)
    {
        SerializedProperty misiones = new SerializedObject(seleccion).FindProperty("misiones");
        for (int i = 0; misiones != null && i < misiones.arraySize; i++)
        {
            SerializedProperty m = misiones.GetArrayElementAtIndex(i);
            if (m.FindPropertyRelative("misionDeActo").boolValue) return m.FindPropertyRelative("id").stringValue;
        }
        return "";
    }

    static Transform Buscar(Transform t, string nombre)
    {
        if (t.name == nombre) return t;
        foreach (Transform h in t)
        {
            Transform r = Buscar(h, nombre);
            if (r != null) return r;
        }
        return null;
    }
}

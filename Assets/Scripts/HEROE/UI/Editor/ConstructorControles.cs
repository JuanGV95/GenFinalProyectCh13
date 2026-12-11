using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// H-EROE > Configuración > Actualizar tabla de controles
// Rehace la pestaña CONTROLES con las teclas reales, sin choques entre teclado y mando:
//  - en el prefab PanelConfiguracion (el de la pausa), siempre;
//  - en la escena abierta si tiene su propio panel (MainMenu). Ejecutar con MainMenu abierta y guardar.
// Las filas nuevas se copian de una existente (mismo estilo). Se puede ejecutar más de una vez.
public static class ConstructorControles
{
    const string PREFAB = "Assets/Prefabs/UI/PanelConfiguracion.prefab";

    // (sección, acción, teclado, mando). Debe coincidir con HeroControls de Andrés y con nuestros scripts.
    static readonly string[][] TABLA =
    {
        new[] { "MOVIMIENTO", "MOVERSE", "W A S D", "STICK IZQ" },
        new[] { "MOVIMIENTO", "SALTAR", "ESPACIO", "A" },
        new[] { "MOVIMIENTO", "CORRER", "SHIFT", "L3" },
        new[] { "COMBATE", "ATACAR", "CLIC IZQ", "RT" },
        new[] { "COMBATE", "ATAQUE PESADO", "F", "LT" },
        new[] { "COMBATE", "DEFENDER", "CLIC DER", "RB" },
        new[] { "COMBATE", "BOLA DE ENERGÍA", "Q", "LB" },
        new[] { "COMBATE", "REGENERACIÓN", "R", "B" },
        new[] { "INTERFAZ", "RESCATAR REHÉN", "G", "X" },
        new[] { "INTERFAZ", "INYECTAR GEN H", "H", "CRUCETA ARRIBA" },
        new[] { "INTERFAZ", "PAUSA", "ESC", "START" },
    };

    // Mismo arranque que la tabla original (sección en -33, primera fila en -59). 11 filas caben en 590 px.
    const float ALTO_FILA = 40f, PASO_FILA = 42f, PASO_SECCION = 26f, INICIO = 33f, AIRE_SECCION = 6f;

    [MenuItem("H-EROE/Configuración/Actualizar tabla de controles")]
    static void Actualizar()
    {
        GameObject raiz = PrefabUtility.LoadPrefabContents(PREFAB);
        string r1;
        try
        {
            r1 = Rehacer(raiz.transform) ? "Prefab PanelConfiguracion (pausa): actualizado." : "Prefab: no encontré ContenidoCONTROLES.";
            PrefabUtility.SaveAsPrefabAsset(raiz, PREFAB);
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }

        string r2 = "Escena abierta: no tiene su propia tabla (abre MainMenu y ejecuta otra vez).";
        foreach (GameObject go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (PrefabUtility.IsPartOfPrefabInstance(go)) continue;
            if (Rehacer(go.transform, true))
            {
                EditorSceneManager.MarkSceneDirty(go.scene);
                r2 = $"Escena {go.scene.name}: actualizada. Guárdala (Ctrl + S).";
                break;
            }
        }
        EditorUtility.DisplayDialog("H-EROE / Controles", r1 + "\n" + r2, "OK");
    }

    static bool Rehacer(Transform raiz, bool conUndo = false)
    {
        Transform cont = Buscar(raiz, "ContenidoCONTROLES");
        if (cont == null) return false;
        if (PrefabUtility.IsPartOfPrefabInstance(cont.gameObject)) return false; // la pausa usa el prefab
        if (conUndo) Undo.RegisterFullObjectHierarchyUndo(cont.gameObject, "Controles");

        // Filas actuales y plantilla.
        var filas = new List<FilaConfiguracion>();
        foreach (Transform h in cont) { var f = h.GetComponent<FilaConfiguracion>(); if (f != null) filas.Add(f); }
        if (filas.Count == 0) return false;
        FilaConfiguracion plantilla = filas.Find(f => f.name == "FilaATACAR") ?? filas[0];
        Navigation navPrimera = filas[0].navigation;
        Navigation navUltima = filas[filas.Count - 1].navigation;
        string descripcion = new SerializedObject(plantilla).FindProperty("descripcion").stringValue;

        var porNombre = new Dictionary<string, FilaConfiguracion>();
        foreach (var f in filas) porNombre[f.name] = f;

        float y = -INICIO;
        string seccion = null;
        var nuevas = new List<FilaConfiguracion>();
        var usadas = new HashSet<FilaConfiguracion>();
        var seccionesUsadas = new HashSet<Transform>();

        foreach (string[] t in TABLA)
        {
            if (t[0] != seccion)
            {
                if (seccion != null) y -= AIRE_SECCION;
                seccion = t[0];
                Transform s = cont.Find("Seccion" + seccion);
                if (s != null)
                {
                    seccionesUsadas.Add(s);
                    ((RectTransform)s).anchoredPosition = new Vector2(((RectTransform)s).anchoredPosition.x, y);
                }
                y -= PASO_SECCION;
            }

            string nombre = "Fila" + t[1].Replace(" ", "").Replace("É", "E").Replace("Ó", "O").Replace("Í", "I");
            if (!porNombre.TryGetValue(nombre, out FilaConfiguracion fila) || usadas.Contains(fila))
            {
                // Reusar una fila sobrante o copiar la plantilla.
                fila = filas.Find(f => !usadas.Contains(f) && !EnTabla(f.name));
                if (fila == null)
                {
                    fila = Object.Instantiate(plantilla, cont);
                    if (conUndo) Undo.RegisterCreatedObjectUndo(fila.gameObject, "Controles");
                }
                fila.name = nombre;
            }
            usadas.Add(fila);

            RectTransform rt = (RectTransform)fila.transform;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, ALTO_FILA);
            fila.transform.SetSiblingIndex(cont.childCount - 1);

            Texto(fila.transform, "Nombre", t[1]);
            Texto(fila.transform, "Teclado/Texto", t[2]);
            Texto(fila.transform, "Mando/Texto", t[3]);

            SerializedObject so = new SerializedObject(fila);
            so.FindProperty("titulo").stringValue = t[1];
            if (string.IsNullOrEmpty(so.FindProperty("descripcion").stringValue)) so.FindProperty("descripcion").stringValue = descripcion;
            so.ApplyModifiedPropertiesWithoutUndo();

            nuevas.Add(fila);
            y -= PASO_FILA;
        }

        // Filas que ya no van (habilidades viejas): se borran.
        foreach (var f in filas) if (!usadas.Contains(f)) Object.DestroyImmediate(f.gameObject);

        // Orden visual: cabeceras, y secciones antes de sus filas.
        seccion = null; int i = 3;
        for (int k = 0; k < TABLA.Length; k++)
        {
            if (TABLA[k][0] != seccion)
            {
                seccion = TABLA[k][0];
                Transform s = cont.Find("Seccion" + seccion);
                if (s != null) s.SetSiblingIndex(Mathf.Min(i++, cont.childCount - 1));
            }
            nuevas[k].transform.SetSiblingIndex(Mathf.Min(i++, cont.childCount - 1));
        }

        // Navegación arriba / abajo en cadena; la primera y la última conservan sus salidas.
        for (int k = 0; k < nuevas.Count; k++)
        {
            Navigation n = new Navigation { mode = Navigation.Mode.Explicit };
            n.selectOnUp = k == 0 ? navPrimera.selectOnUp : nuevas[k - 1];
            n.selectOnDown = k == nuevas.Count - 1 ? navUltima.selectOnDown : nuevas[k + 1];
            nuevas[k].navigation = n;
            EditorUtility.SetDirty(nuevas[k]);
        }
        return true;
    }

    static bool EnTabla(string nombreFila)
    {
        foreach (string[] t in TABLA)
            if ("Fila" + t[1].Replace(" ", "").Replace("É", "E").Replace("Ó", "O").Replace("Í", "I") == nombreFila) return true;
        return false;
    }

    static void Texto(Transform fila, string ruta, string valor)
    {
        Transform t = fila.Find(ruta);
        TMP_Text tx = t != null ? t.GetComponent<TMP_Text>() : null;
        if (tx == null) return;
        tx.text = valor;
        EditorUtility.SetDirty(tx);
    }

    static Transform Buscar(Transform t, string n)
    {
        if (t.name == n) return t;
        foreach (Transform h in t) { Transform r = Buscar(h, n); if (r != null) return r; }
        return null;
    }
}

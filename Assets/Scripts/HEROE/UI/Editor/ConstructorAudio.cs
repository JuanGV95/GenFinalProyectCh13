using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

// H-EROE > Audio > Preparar sonidos de interfaz
// 1. Ajusta la importación de los WAV de Assets/Audio/SFX_UI (Decompress On Load: son cortos).
// 2. Crea un AudioData (el ScriptableObject de Andrés) por sonido en Assets/Audio/SFX_UI/Datos,
//    con el mismo nombre del sonido, que es como el AudioManager los busca.
// 3. Crea o actualiza el prefab Assets/Resources/HEROE/AudioManagerHEROE con el AudioManager de Andrés
//    y esos AudioData en su lista. Si el prefab ya tenía otros AudioData (música…), se conservan.
// Todos los sonidos salen por el grupo "Efectos" de Assets/Resources/HEROE/Mezclador.mixer, y los AudioData
// de tipo Music que haya en el prefab, por el grupo "Musica". Así funcionan los sliders MÚSICA y EFECTOS.
// No cambia ningún script de Andrés.
public static class ConstructorAudio
{
    const string CARPETA = "Assets/Audio/SFX_UI";
    const string DATOS = CARPETA + "/Datos";
    const string PREFAB = "Assets/Resources/HEROE/AudioManagerHEROE.prefab";
    const string MEZCLADOR = "Assets/Resources/HEROE/Mezclador.mixer";

    // Volumen de cada sonido (los de navegación más bajos, para que no cansen).
    static readonly Dictionary<string, float> volumen = new Dictionary<string, float>
    {
        { Sonidos.NAVEGAR, 0.45f }, { Sonidos.TICK, 0.4f }, { Sonidos.CONFIRMAR, 0.7f },
        { Sonidos.TRANSICION, 0.6f }, { Sonidos.CONTEO, 0.5f }, { Sonidos.BARRA, 0.6f },
        { Sonidos.COMPLETADA, 0.85f }, { Sonidos.DESPLEGAR, 0.85f },
    };

    [MenuItem("H-EROE/Audio/Preparar sonidos de interfaz")]
    static void Preparar()
    {
        if (!AssetDatabase.IsValidFolder(DATOS)) AssetDatabase.CreateFolder(CARPETA, "Datos");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/HEROE")) AssetDatabase.CreateFolder("Assets/Resources", "HEROE");

        AudioMixer mezclador = AssetDatabase.LoadAssetAtPath<AudioMixer>(MEZCLADOR);
        AudioMixerGroup efectos = AssetDatabase.LoadAllAssetsAtPath(MEZCLADOR).OfType<AudioMixerGroup>()
            .FirstOrDefault(g => g.name == "Efectos");
        AudioMixerGroup musica = AssetDatabase.LoadAllAssetsAtPath(MEZCLADOR).OfType<AudioMixerGroup>()
            .FirstOrDefault(g => g.name == "Musica");

        List<AudioData> datos = new List<AudioData>();
        List<string> faltan = new List<string>();
        foreach (string nombre in Sonidos.TODOS)
        {
            string rutaWav = $"{CARPETA}/{nombre}.wav";
            AudioImporter imp = AssetImporter.GetAtPath(rutaWav) as AudioImporter;
            if (imp == null) { faltan.Add(nombre); continue; }
            AudioImporterSampleSettings ss = imp.defaultSampleSettings;
            if (ss.loadType != AudioClipLoadType.DecompressOnLoad)
            {
                ss.loadType = AudioClipLoadType.DecompressOnLoad;
                imp.defaultSampleSettings = ss;
                imp.SaveAndReimport();
            }
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(rutaWav);

            string rutaDato = $"{DATOS}/{nombre}.asset";
            AudioData d = AssetDatabase.LoadAssetAtPath<AudioData>(rutaDato);
            if (d == null) { d = ScriptableObject.CreateInstance<AudioData>(); AssetDatabase.CreateAsset(d, rutaDato); }
            d.clips = new[] { clip };
            d.volume = volumen.TryGetValue(nombre, out float v) ? v : 0.8f;
            d.loop = false;
            d.cooldown = 0f;          // la pausa congela Time.time: con cooldown los sonidos no sonarían en pausa
            d.priority = 8;           // por encima de los efectos de combate: la interfaz siempre debe oírse
            d.audioType = AudioType.SFX;
            if (efectos != null) d.mixerGroup = efectos;
            EditorUtility.SetDirty(d);
            datos.Add(d);
        }
        AssetDatabase.SaveAssets();

        // Prefab con el AudioManager de Andrés.
        bool existe = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB) != null;
        GameObject raiz = existe ? PrefabUtility.LoadPrefabContents(PREFAB) : new GameObject("AudioManagerHEROE");
        AudioManager am = raiz.GetComponent<AudioManager>();
        if (am == null) am = raiz.AddComponent<AudioManager>();

        SerializedObject so = new SerializedObject(am);
        SerializedProperty lista = so.FindProperty("audioData");
        HashSet<AudioData> todos = new HashSet<AudioData>();
        for (int i = 0; i < lista.arraySize; i++)
            if (lista.GetArrayElementAtIndex(i).objectReferenceValue is AudioData existente) todos.Add(existente);
        foreach (AudioData d in datos) todos.Add(d);
        // Lo que no es de interfaz (música, voces, efectos de juego que Andrés agregue) también va al mezclador.
        foreach (AudioData d in todos)
        {
            if (d == null || d.mixerGroup != null) continue;
            d.mixerGroup = d.audioType == AudioType.Music ? musica : efectos;
            EditorUtility.SetDirty(d);
        }
        AssetDatabase.SaveAssets();
        lista.arraySize = todos.Count;
        int k = 0;
        foreach (AudioData d in todos) lista.GetArrayElementAtIndex(k++).objectReferenceValue = d;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(raiz, PREFAB);
        if (existe) PrefabUtility.UnloadPrefabContents(raiz);
        else Object.DestroyImmediate(raiz);

        string msg = $"{datos.Count} sonidos listos en el AudioManager ({PREFAB}).";
        if (faltan.Count > 0) msg += "\n\nNo encontré: " + string.Join(", ", faltan);
        bool ok = mezclador != null && efectos != null && musica != null
                  && mezclador.GetFloat("VolumenMusica", out _) && mezclador.GetFloat("VolumenEfectos", out _);
        msg += ok ? "\n\nMezclador conectado: los sonidos salen por 'Efectos' y la música por 'Musica'. Los sliders MÚSICA y EFECTOS ya los controlan."
                  : "\n\nNo pude leer el mezclador " + MEZCLADOR + " (grupos Musica / Efectos y parámetros expuestos VolumenMusica / VolumenEfectos). Avísame.";
        EditorUtility.DisplayDialog("H-EROE / Audio", msg, "OK");
    }
}

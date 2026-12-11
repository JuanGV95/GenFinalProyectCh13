using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Sonidos de interfaz y HUD. Suenan con el AudioManager de Andrés (AudioManager.Instance.Play),
// sin cambiar su script: los AudioData están en el prefab Assets/Resources/HEROE/AudioManagerHEROE,
// que se crea solo al iniciar el juego si no hay otro AudioManager.
//
// Desde cualquier script nuestro:   Sonidos.Reproducir(Sonidos.PAUSA);
//
// "Suaves" (navegar, confirmar, transición): si en el mismo cuadro suena algo más específico,
// el suave se calla. Así un clic en DESPLEGAR no suena dos veces.
public static class Sonidos
{
    public const string NAVEGAR = "UI_Navegar_Resaltar_Opcion";
    public const string CONFIRMAR = "UI_Confirmar_Seleccion";
    public const string VOLVER = "UI_Volver_Cancelar";
    public const string ABRIR_PANEL = "UI_Abrir_Panel";
    public const string CERRAR_PANEL = "UI_Cerrar_Panel";
    public const string PESTANA = "UI_Cambiar_Pestana_Config";
    public const string TICK = "UI_Slider_Volumen_Tick";
    public const string ACTIVAR = "UI_Toggle_Activar";
    public const string DESACTIVAR = "UI_Toggle_Desactivar";
    public const string DESPLEGABLE = "UI_Desplegable_Abrir";
    public const string BLOQUEADA = "UI_Accion_Bloqueada";
    public const string PAUSA = "UI_Pausa_Abrir";
    public const string DESPLEGAR = "Mision_Boton_Desplegar";
    public const string TRANSICION = "Escena_Transicion";
    public const string COMPLETADA = "Resultado_Mision_Completada";
    public const string FALLIDA = "Resultado_Mision_Fallida";
    public const string CONTEO = "Liquidacion_Conteo_Puntos";
    public const string BARRA = "Progreso_Barra_Llenar";
    public const string RESCATADO = "HUD_Rehen_Rescatado";
    public const string RADIO = "HUD_Radio_Coordinadora";
    public const string AVISO = "HUD_Aviso_Interactuar";
    public const string HABILIDAD_LISTA = "HUD_Habilidad_Lista";
    public const string HABILIDAD_RECARGANDO = "HUD_Habilidad_Recargando";
    public const string ALERTA = "HUD_Alerta_Enemigos";

    public static readonly string[] TODOS =
    {
        NAVEGAR, CONFIRMAR, VOLVER, ABRIR_PANEL, CERRAR_PANEL, PESTANA, TICK, ACTIVAR, DESACTIVAR,
        DESPLEGABLE, BLOQUEADA, PAUSA, DESPLEGAR, TRANSICION, COMPLETADA, FALLIDA, CONTEO, BARRA,
        RESCATADO, RADIO, AVISO, HABILIDAD_LISTA, HABILIDAD_RECARGANDO, ALERTA,
    };

    const string RUTA_PREFAB = "HEROE/AudioManagerHEROE";
    const float SILENCIO_AL_CARGAR = 0.3f; // al abrir una escena, los paneles se acomodan: sin sonidos

    static int cuadroFuerte = -1;
    static float cargaEscena;

    // Sonido específico de una acción.
    public static void Reproducir(string nombre, bool aunAlCargar = false)
    {
        if (!aunAlCargar && Time.unscaledTime - cargaEscena < SILENCIO_AL_CARGAR) return;
        cuadroFuerte = Time.frameCount;
        Tocar(nombre);
    }

    // Navegar, confirmar o transición: solo suena si nada más específico sonó en este cuadro.
    public static void Suave(string nombre) => SonidosUI.Encolar(nombre);

    internal static bool HuboFuerte => cuadroFuerte == Time.frameCount;
    internal static bool AlCargar => Time.unscaledTime - cargaEscena < SILENCIO_AL_CARGAR;

    internal static void Tocar(string nombre)
    {
        AudioManager am = AudioManager.Instance;
        if (am == null || string.IsNullOrEmpty(nombre)) return;
        // En la pausa el juego hace AudioListener.pause = true: los sonidos de interfaz deben oírse igual.
        foreach (AudioSource s in am.GetComponentsInChildren<AudioSource>(true))
            if (s.gameObject != am.gameObject) s.ignoreListenerPause = true;
        am.Play(nombre);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        cuadroFuerte = -1;
        cargaEscena = 0f;
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        if (AudioManager.Instance == null)
        {
            GameObject prefab = Resources.Load<GameObject>(RUTA_PREFAB);
            if (prefab != null) { GameObject am = Object.Instantiate(prefab); am.name = "AudioManager"; }
            else Debug.LogWarning("[Sonidos] Falta Resources/" + RUTA_PREFAB + ". Usa H-EROE > Audio > Preparar sonidos de interfaz.");
        }
        GameObject go = new GameObject("[SonidosUI]");
        go.hideFlags = HideFlags.HideInHierarchy;
        Object.DontDestroyOnLoad(go);
        go.AddComponent<SonidosUI>();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        cargaEscena = Time.unscaledTime;
        SonidosUI.ConectarBotones();
    }
}

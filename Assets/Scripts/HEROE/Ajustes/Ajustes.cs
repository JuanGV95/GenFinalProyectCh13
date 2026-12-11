using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

// Todos los ajustes de Configuración en un solo lugar.
//
// Cómo funciona:
//   - Los controles de la pantalla (Slider, Dropdown, Toggle) llaman a Ajustes.Fijar(clave, valor).
//     Eso deja el cambio PENDIENTE: todavía no se guarda ni se aplica (salvo el volumen,
//     que se escucha al instante para poder probarlo).
//   - El botón GUARDAR llama a Ajustes.Guardar(): escribe en PlayerPrefs y aplica todo
//     (idioma, subtítulos, resolución y modo de pantalla, audio).
//   - Salir sin guardar llama a Ajustes.Descartar(): todo vuelve a lo guardado.
//   - Al abrir el juego se aplica lo que el jugador dejó guardado la vez anterior.
//
// Para leer un ajuste desde cualquier script: Ajustes.Guardado(Ajustes.SUBTITULOS) > 0.5f
// Para enterarse cuando se guardan cambios: Ajustes.alAplicar += MiMetodo;
public static class Ajustes
{
    // ---------- claves ----------
    public const string VOLUMEN_GENERAL = "volumen_general";   // 0 a 100
    public const string MUSICA = "musica";                     // 0 a 100
    public const string EFECTOS = "efectos";                   // 0 a 100
    public const string SILENCIAR_FONDO = "silenciar_fondo";   // 1 sí / 0 no
    public const string IDIOMA_INTERFAZ = "idioma_interfaz";   // 0 español / 1 inglés
    public const string IDIOMA_SUBTITULOS = "idioma_subtitulos";
    public const string SUBTITULOS = "subtitulos";             // 1 sí / 0 no
    public const string FONDO_SUBTITULOS = "fondo_subtitulos"; // 1 sí / 0 no
    public const string RESOLUCION = "resolucion";             // índice en AjustesPantalla.Resoluciones (-1 = la del monitor)
    public const string MODO_PANTALLA = "modo_pantalla";       // 0 completa / 1 sin bordes / 2 ventana

    const string PREFIJO = "heroe.cfg.";

    static readonly Dictionary<string, float> porDefecto = new Dictionary<string, float>
    {
        { VOLUMEN_GENERAL, 80f }, { MUSICA, 70f }, { EFECTOS, 90f }, { SILENCIAR_FONDO, 1f },
        { IDIOMA_INTERFAZ, 0f }, { IDIOMA_SUBTITULOS, 0f }, { SUBTITULOS, 1f }, { FONDO_SUBTITULOS, 1f },
        { RESOLUCION, -1f }, { MODO_PANTALLA, 0f },
    };

    static readonly HashSet<string> deAudio = new HashSet<string> { VOLUMEN_GENERAL, MUSICA, EFECTOS, SILENCIAR_FONDO };

    static readonly Dictionary<string, float> guardados = new Dictionary<string, float>();
    static readonly Dictionary<string, float> pendientes = new Dictionary<string, float>();
    static bool cargado;
    static bool enFoco = true;

    // Después de Guardar (y al iniciar el juego).
    public static event Action alAplicar;
    // Cada vez que cambia un valor pendiente (para refrescar los controles y el botón GUARDAR).
    public static event Action alCambiarPendiente;

    public static bool HayCambios => pendientes.Count > 0;

    // ---------- lectura ----------
    public static float PorDefecto(string clave) => porDefecto.TryGetValue(clave, out float v) ? v : 0f;

    public static float Guardado(string clave)
    {
        Cargar();
        return guardados.TryGetValue(clave, out float v) ? v : PorDefecto(clave);
    }

    // Lo que muestra la pantalla: lo pendiente si hay, si no lo guardado.
    public static float Valor(string clave) => pendientes.TryGetValue(clave, out float v) ? v : Guardado(clave);

    public static bool Activo(string clave) => Guardado(clave) > 0.5f;

    // ¿El jugador ya guardó este ajuste alguna vez?
    public static bool EsGuardado(string clave)
    {
        Cargar();
        return guardados.ContainsKey(clave);
    }

    // ---------- escritura ----------
    public static void Fijar(string clave, float valor)
    {
        if (string.IsNullOrEmpty(clave)) return;
        if (Mathf.Approximately(Guardado(clave), valor)) pendientes.Remove(clave);
        else pendientes[clave] = valor;
        if (deAudio.Contains(clave)) AplicarAudio(true);
        alCambiarPendiente?.Invoke();
    }

    public static void Restablecer(IEnumerable<string> claves)
    {
        foreach (string c in claves) Fijar(c, PorDefecto(c));
    }

    public static void Guardar()
    {
        Cargar();
        foreach (var kv in pendientes)
        {
            guardados[kv.Key] = kv.Value;
            PlayerPrefs.SetFloat(PREFIJO + kv.Key, kv.Value);
        }
        PlayerPrefs.Save();
        pendientes.Clear();
        AplicarTodo();
        alCambiarPendiente?.Invoke();
    }

    public static void Descartar()
    {
        if (pendientes.Count == 0) return;
        pendientes.Clear();
        AplicarAudio(false);
        alCambiarPendiente?.Invoke();
    }

    // ---------- aplicar ----------
    static void AplicarTodo()
    {
        AplicarAudio(false);
        Localizacion.Fijar((Localizacion.Idioma)Mathf.RoundToInt(Guardado(IDIOMA_INTERFAZ)),
                           (Localizacion.Idioma)Mathf.RoundToInt(Guardado(IDIOMA_SUBTITULOS)));
        AjustesPantalla.Aplicar();
        alAplicar?.Invoke();
    }

    // Volumen general: AudioListener (funciona siempre).
    // Música y efectos: si existe Assets/Resources/HEROE/Mezclador.mixer con los parámetros expuestos
    // "VolumenMusica" y "VolumenEfectos", se ajustan ahí (lo arma quien maneje el AudioManager).
    static void AplicarAudio(bool conPendientes)
    {
        Func<string, float> leer = conPendientes ? (Func<string, float>)Valor : Guardado;
        bool silenciar = leer(SILENCIAR_FONDO) > 0.5f && !enFoco;
        AudioListener.volume = silenciar ? 0f : Mathf.Clamp01(leer(VOLUMEN_GENERAL) / 100f);

        AudioMixer mezclador = Mezclador;
        if (mezclador == null) return;
        mezclador.SetFloat("VolumenMusica", ADecibeles(leer(MUSICA)));
        mezclador.SetFloat("VolumenEfectos", ADecibeles(leer(EFECTOS)));
    }

    static AudioMixer mezcladorCache;
    static bool mezcladorBuscado;
    public static AudioMixer Mezclador
    {
        get
        {
            if (!mezcladorBuscado) { mezcladorBuscado = true; mezcladorCache = Resources.Load<AudioMixer>("HEROE/Mezclador"); }
            return mezcladorCache;
        }
        set { mezcladorCache = value; mezcladorBuscado = true; AplicarAudio(true); }
    }

    static float ADecibeles(float porcentaje) => Mathf.Log10(Mathf.Max(porcentaje / 100f, 0.0001f)) * 20f;

    // ---------- inicio ----------
    static void Cargar()
    {
        if (cargado) return;
        cargado = true;
        // Mientras el jugador no elija, el modo de pantalla por defecto es el que ya tiene el juego.
        porDefecto[MODO_PANTALLA] = AjustesPantalla.ModoActual();
        foreach (string c in porDefecto.Keys)
            if (PlayerPrefs.HasKey(PREFIJO + c)) guardados[c] = PlayerPrefs.GetFloat(PREFIJO + c);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() // para que funcione con "Enter Play Mode" sin recargar el dominio
    {
        guardados.Clear(); pendientes.Clear(); cargado = false; enFoco = true;
        mezcladorBuscado = false; mezcladorCache = null;
        alAplicar = null; alCambiarPendiente = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        Cargar();
        GameObject go = new GameObject("[AjustesHEROE]");
        go.hideFlags = HideFlags.HideInHierarchy;
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<VigiaAjustes>();
        AplicarTodo();
    }

    // Lo llama VigiaAjustes cuando la ventana pierde o recupera el foco (SILENCIAR EN SEGUNDO PLANO).
    internal static void CambioDeFoco(bool foco)
    {
        enFoco = foco;
        AplicarAudio(true);
    }
}

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

// Menú de pausa de las misiones. Va en la raíz del prefab PausePanel (que trae su propio Canvas),
// así que basta con arrastrar el prefab a cualquier escena de nivel.
// - ESC o Start abre y cierra la pausa (detiene el tiempo con Time.timeScale = 0).
// - CONTINUAR, REINICIAR MISIÓN y SALIR A MISIONES se conectan en el On Click () de cada botón.
//   REINICIAR y SALIR preguntan antes "¿Estás seguro?" (VentanaConfirmacion), si está asignada.
// - El panel de la derecha muestra los contadores de ResultadoMision y el tiempo de la misión.
// - Mientras está en pausa se apagan los controles del héroe (HeroInputReader), para que el clic
//   en un botón no sea un ataque ni B (volver) un esquive. Al continuar se vuelven a prender.
public class PanelPausa : MonoBehaviour
{
    [SerializeField] GameObject contenido;

    [Header("Estado de la misión")]
    [SerializeField] TextMeshProUGUI titulo;
    [SerializeField] TextMeshProUGUI rehenes;
    [SerializeField] TextMeshProUGUI ciborgs;
    [SerializeField] TextMeshProUGUI viales;
    [SerializeField] TextMeshProUGUI danos;
    [SerializeField] TextMeshProUGUI tiempo;
    [SerializeField] TextMeshProUGUI agente;

    [Tooltip("Ventana \"¿Estás seguro?\" para REINICIAR y SALIR. Vacío = actúan sin preguntar.")]
    [SerializeField] VentanaConfirmacion confirmacion;

    [Tooltip("Panel de Configuración dentro de la pausa (copia del de MainMenu). Vacío = sin opción CONFIGURACIÓN.")]
    [SerializeField] PanelConfiguracion configuracion;

    [Tooltip("Escena a la que lleva SALIR A MISIONES.")]
    [SerializeField] string escenaSalir = ResultadoMision.ESCENA_SELECCION;

    public UnityEvent alPausar;
    public UnityEvent alReanudar;

    public static bool EnPausa { get; private set; }

    readonly System.Collections.Generic.List<HeroInputReader> controlesApagados = new System.Collections.Generic.List<HeroInputReader>();
    CursorLockMode cursorAntes;
    int cuadroCierreConfig = -1;
    bool cursorVisibleAntes;

    public void Configurar(GameObject cont, TextMeshProUGUI tit, TextMeshProUGUI reh, TextMeshProUGUI cib,
        TextMeshProUGUI via, TextMeshProUGUI dan, TextMeshProUGUI tie, TextMeshProUGUI age)
    {
        contenido = cont; titulo = tit; rehenes = reh; ciborgs = cib;
        viales = via; danos = dan; tiempo = tie; agente = age;
    }

    void Awake()
    {
        if (contenido != null) contenido.SetActive(false);
        if (configuracion != null)
        {
            configuracion.gameObject.SetActive(false);
            configuracion.alVolver.AddListener(CerrarConfiguracion);
        }
        EnPausa = false;
        AsegurarEventSystem();
        ClicUI.Conectar(transform, "AyudaContinuar", Reanudar);
    }

    void OnDestroy()
    {
        if (!EnPausa) return;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        EnPausa = false;
    }

    void Update()
    {
        // Con Configuración abierta, ese panel maneja las teclas (ESC vuelve a la pausa).
        // En el cuadro en que se cierra con ESC tampoco se reanuda.
        if (configuracion != null && (configuracion.gameObject.activeSelf || cuadroCierreConfig == Time.frameCount)) return;

        // Con la ventana de confirmación abierta (o recién cerrada con ESC), ESC no reanuda.
        if (confirmacion != null && (confirmacion.Abierta || confirmacion.CuadroCierre == Time.frameCount))
        {
            if (EnPausa) ActualizarEstado();
            return;
        }
        if (EntradaUI.Pausa())
        {
            if (EnPausa) Reanudar();
            else Pausar();
        }
        if (EnPausa) ActualizarEstado();
    }

    public void Pausar()
    {
        if (EnPausa) return;
        EnPausa = true;
        cursorAntes = Cursor.lockState;
        cursorVisibleAntes = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        ApagarControlesHeroe();
        ActualizarEstado();
        if (contenido != null) contenido.SetActive(true);
        Sonidos.Reproducir(Sonidos.PAUSA);
        alPausar?.Invoke();
    }

    public void Reanudar()
    {
        if (!EnPausa) return;
        EnPausa = false;
        if (configuracion != null) configuracion.gameObject.SetActive(false);
        if (contenido != null) contenido.SetActive(false);
        Sonidos.Reproducir(Sonidos.CERRAR_PANEL);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        PrenderControlesHeroe();
        Cursor.lockState = cursorAntes;
        Cursor.visible = cursorVisibleAntes;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        alReanudar?.Invoke();
    }

    // On Click () de CONFIGURACIÓN: abre el mismo panel del menú principal sin salir de la misión.
    public void AbrirConfiguracion()
    {
        if (configuracion == null || !EnPausa) return;
        if (contenido != null) contenido.SetActive(false);
        configuracion.gameObject.SetActive(true);
        Sonidos.Reproducir(Sonidos.ABRIR_PANEL);
    }

    // Lo llama el panel de Configuración al volver (ESC / B / [ESC] VOLVER).
    void CerrarConfiguracion()
    {
        if (configuracion != null) configuracion.gameObject.SetActive(false);
        cuadroCierreConfig = Time.frameCount;
        if (EnPausa && contenido != null) contenido.SetActive(true);
    }

    public void ReiniciarMision()
    {
        if (confirmacion == null) { Reiniciar(); return; }
        confirmacion.Mostrar("¿REINICIAR LA MISIÓN?",
            "Empiezas de nuevo y se pierde el progreso de esta corrida.", "REINICIAR", Reiniciar);
    }

    public void SalirDeLaMision()
    {
        if (confirmacion == null) { Salir(); return; }
        confirmacion.Mostrar("¿SALIR DE LA MISIÓN?",
            "Vuelves a la Selección de misión y se pierde el progreso de esta corrida.", "SALIR", Salir);
    }

    void Reiniciar()
    {
        EnPausa = false;
        ResultadoMision.RepetirMision();
    }

    void Salir()
    {
        EnPausa = false;
        ResultadoMision.IrA(escenaSalir);
    }

    void ApagarControlesHeroe()
    {
        controlesApagados.Clear();
        foreach (HeroInputReader h in Object.FindObjectsByType<HeroInputReader>(FindObjectsSortMode.None))
            if (h.enabled) { h.enabled = false; controlesApagados.Add(h); }
    }

    void PrenderControlesHeroe()
    {
        foreach (HeroInputReader h in controlesApagados) if (h != null) h.enabled = true;
        controlesApagados.Clear();
    }

    void ActualizarEstado()
    {
        if (titulo != null) titulo.text = "MISIÓN: " + ResultadoMision.nombreMision;
        if (rehenes != null) rehenes.text = $"{ResultadoMision.rehenesRescatados}/{ResultadoMision.rehenesTotales}";
        if (ciborgs != null) ciborgs.text = ResultadoMision.ciborgsDesactivados.ToString();
        if (viales != null) viales.text = $"{Progreso.Viales}/{Progreso.VialesMaximos}";
        if (danos != null) danos.text = "$" + ResultadoMision.danos;
        if (tiempo != null)
        {
            int s = Mathf.FloorToInt(Time.timeSinceLevelLoad);
            tiempo.text = $"{s / 60:00}:{s % 60:00}";
        }
        if (agente != null) agente.text = ResultadoMision.agente;
    }

    // Si el nivel no tiene EventSystem, el menú no respondería al teclado ni al mouse.
    static void AsegurarEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;
        GameObject es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Control de la pantalla de Configuración (Sonido / Idioma / Controles / Gráficos).
//   Q / E  o  LB / RB   cambian de pestaña (también con clic en la pestaña)
//   W / S, flechas, stick o cruceta   recorren las filas
//   A / D o izquierda / derecha   cambian el valor de la fila activa
//   ENTER  abre una lista (Dropdown) o marca una opción
//   G  o  Start   GUARDAR: aplica y guarda los cambios (también con el botón)
//   F  o  Y   restablecen los valores de la pestaña actual (quedan pendientes hasta GUARDAR)
//   ESC  o  B   volver. Si hay cambios sin guardar, pregunta antes: GUARDAR o DESCARTAR.
// Los cambios no se aplican hasta GUARDAR (el volumen sí se escucha al moverlo, para probarlo).
public class PanelConfiguracion : MonoBehaviour
{
    [Header("Pestañas (mismo orden en todos los arreglos)")]
    [SerializeField] GameObject[] pestanasNormal;
    [SerializeField] GameObject[] pestanasActiva;
    [SerializeField] TextMeshProUGUI[] pestanasTexto;
    [SerializeField] GameObject[] contenidos;
    [Tooltip("Solo para la pestaña Controles (filas de la tabla de acciones).")]
    [SerializeField] FilaConfiguracion[] primeraFila;
    [SerializeField] int pestanaInicial = 0;

    [Header("Descripción")]
    [SerializeField] TextMeshProUGUI descTitulo;
    [SerializeField] TextMeshProUGUI descTexto;

    [Header("Ayudas de la barra inferior")]
    [SerializeField] GameObject ayudaAjustar;     // A/D AJUSTAR (se oculta en Controles: ahí no hay nada que ajustar)
    [Tooltip("Ya no se usa: los controles no se pueden reasignar por ahora.")]
    [SerializeField] GameObject ayudaReasignar;
    [SerializeField] int indiceControles = 2;

    [Header("Guardar")]
    [SerializeField] Button botonGuardar;
    [SerializeField] TextMeshProUGUI textoGuardar;
    [Tooltip("Ventana 'TIENES CAMBIOS SIN GUARDAR' (empieza oculta).")]
    [SerializeField] GameObject confirmarSalida;
    [SerializeField] Button confirmarGuardar;
    [SerializeField] Button confirmarDescartar;

    [Header("Eventos")]
    public UnityEvent alVolver = new UnityEvent();
    [Tooltip("Se dispara al cambiar de fila o de pestaña. Útil para conectar un sonido.")]
    public UnityEvent alCambiarSeleccion = new UnityEvent();
    [Tooltip("Se dispara después de GUARDAR. Útil para un sonido de confirmación.")]
    public UnityEvent alGuardar = new UnityEvent();

    static readonly Color HUESO = new Color32(0xD5, 0xD9, 0xDC, 0xFF);
    static readonly Color AZUL = new Color32(0x87, 0x99, 0xAB, 0xFF);

    int actual;
    GameObject ultima;
    GameObject antesDeConfirmar;

    public int PestanaActual => actual;
    bool Confirmando => confirmarSalida != null && confirmarSalida.activeSelf;

    TMP_Dropdown[] listas;
    bool listaAbiertaAntes;

    public bool HayListaAbierta
    {
        get
        {
            if (listas == null) listas = GetComponentsInChildren<TMP_Dropdown>(true);
            foreach (TMP_Dropdown d in listas)
                if (d != null && d.IsExpanded) return true;
            return false;
        }
    }

    public void Configurar(GameObject[] normal, GameObject[] activa, TextMeshProUGUI[] textos, GameObject[] conts,
        FilaConfiguracion[] primeras, TextMeshProUGUI titulo, TextMeshProUGUI texto, GameObject ayAjustar, GameObject ayReasignar)
    {
        pestanasNormal = normal; pestanasActiva = activa; pestanasTexto = textos; contenidos = conts;
        primeraFila = primeras; descTitulo = titulo; descTexto = texto;
        ayudaAjustar = ayAjustar; ayudaReasignar = ayReasignar;
    }

    public void ConfigurarGuardar(Button guardar, TextMeshProUGUI texto, GameObject confirmar, Button confGuardar, Button confDescartar)
    {
        botonGuardar = guardar; textoGuardar = texto; confirmarSalida = confirmar;
        confirmarGuardar = confGuardar; confirmarDescartar = confDescartar;
    }

    void Awake()
    {
        // Mouse: las teclas dibujadas y las ayudas de la barra inferior también se pueden clicar.
        ClicUI.Conectar(transform, "TeclaQ", PestanaAnterior);
        ClicUI.Conectar(transform, "TeclaE", PestanaSiguiente);
        ClicUI.Conectar(transform, "AyudaPestana", PestanaSiguiente);
        ClicUI.Conectar(transform, "AyudaVolver", Volver);
        ClicUI.Conectar(transform, "AyudaRestablecer", RestablecerPestana);

        if (botonGuardar != null) botonGuardar.onClick.AddListener(Guardar);
        if (confirmarGuardar != null) confirmarGuardar.onClick.AddListener(() => { Guardar(); CerrarConfirmacion(); alVolver?.Invoke(); });
        if (confirmarDescartar != null) confirmarDescartar.onClick.AddListener(() => { Ajustes.Descartar(); CerrarConfirmacion(); alVolver?.Invoke(); });

        // La descripción se escribe en español: estos componentes la traducen.
        foreach (TextMeshProUGUI t in new[] { descTitulo, descTexto, textoGuardar })
            if (t != null && t.GetComponent<TextoLocalizado>() == null) t.gameObject.AddComponent<TextoLocalizado>();
    }

    public void PestanaAnterior() { if (Cantidad > 0 && !Confirmando) CambiarPestana((actual - 1 + Cantidad) % Cantidad); }
    public void PestanaSiguiente() { if (Cantidad > 0 && !Confirmando) CambiarPestana((actual + 1) % Cantidad); }

    // ESC / B / clic en VOLVER.
    public void Volver()
    {
        if (Confirmando) { CerrarConfirmacion(); return; }
        if (HayListaAbierta) return; // la lista abierta se cierra sola con ESC
        if (Ajustes.HayCambios && confirmarSalida != null) { AbrirConfirmacion(); return; }
        Ajustes.Descartar();
        Sonidos.Reproducir(Sonidos.VOLVER);
        alVolver?.Invoke();
    }

    public void Guardar()
    {
        if (!Ajustes.HayCambios) { Sonidos.Reproducir(Sonidos.BLOQUEADA); return; }
        Ajustes.Guardar();
        Sonidos.Reproducir(Sonidos.CONFIRMAR);
        alGuardar?.Invoke();
    }

    void OnEnable()
    {
        Ajustes.Descartar(); // siempre se abre con lo guardado
        Ajustes.alCambiarPendiente += ActualizarGuardar;
        DispositivoEntrada.alCambiar += ActualizarGuardar;
        if (confirmarSalida != null) confirmarSalida.SetActive(false);
        ActualizarGuardar();
        if (Cantidad == 0) return;
        actual = Mathf.Clamp(pestanaInicial, 0, Cantidad - 1);
        MostrarPestana(actual);
        if (Application.isPlaying) { StartCoroutine(SeleccionarPrimera()); Sonidos.Reproducir(Sonidos.ABRIR_PANEL); }
    }

    void OnDisable()
    {
        Ajustes.alCambiarPendiente -= ActualizarGuardar;
        DispositivoEntrada.alCambiar -= ActualizarGuardar;
        if (Application.isPlaying) Ajustes.Descartar(); // si alguien cierra el panel por otro camino
    }

    int Cantidad => contenidos != null ? contenidos.Length : 0;

    IEnumerator SeleccionarPrimera()
    {
        yield return null; // esperar a que el EventSystem esté listo
        SeleccionarPrimeraFila();
    }

    void Update()
    {
        if (Cantidad == 0) return;
        bool abierta = HayListaAbierta;
        bool antes = listaAbiertaAntes;
        listaAbiertaAntes = abierta;
        if (EntradaUI.Volver()) { if (!abierta && !antes) Volver(); return; }
        if (Confirmando || abierta) return;
        if (EntradaUI.PestanaAnterior()) PestanaAnterior();
        else if (EntradaUI.PestanaSiguiente()) PestanaSiguiente();
        if (EntradaUI.Restablecer()) RestablecerPestana();
        if (EntradaUI.Guardar()) Guardar();

        // Si se hace clic en un espacio vacío, el teclado y el mando no pierden el foco.
        EventSystem es = EventSystem.current;
        if (es != null && es.currentSelectedGameObject == null && ultima != null && ultima.activeInHierarchy)
            es.SetSelectedGameObject(ultima);
    }

    public void CambiarPestana(int i)
    {
        if (Cantidad == 0) return;
        i = Mathf.Clamp(i, 0, Cantidad - 1);
        bool cambio = i != actual;
        actual = i;
        MostrarPestana(i);
        SeleccionarPrimeraFila();
        if (cambio) { Sonidos.Reproducir(Sonidos.PESTANA); alCambiarSeleccion?.Invoke(); }
    }

    void MostrarPestana(int i)
    {
        for (int p = 0; p < Cantidad; p++)
        {
            bool on = p == i;
            if (contenidos[p] != null) contenidos[p].SetActive(on);
            if (pestanasNormal != null && p < pestanasNormal.Length && pestanasNormal[p] != null) pestanasNormal[p].SetActive(!on);
            if (pestanasActiva != null && p < pestanasActiva.Length && pestanasActiva[p] != null) pestanasActiva[p].SetActive(on);
            if (pestanasTexto != null && p < pestanasTexto.Length && pestanasTexto[p] != null) pestanasTexto[p].color = on ? HUESO : AZUL;
        }
        bool controles = i == indiceControles;
        if (ayudaAjustar != null) ayudaAjustar.SetActive(!controles);
        if (ayudaReasignar != null) ayudaReasignar.SetActive(false);
        if (botonGuardar != null) botonGuardar.gameObject.SetActive(!controles || Ajustes.HayCambios);
        ActualizarNavegacion();
    }

    // Filas de la pestaña actual hechas con controles nativos, de arriba hacia abajo.
    List<ControlAjuste> FilasActuales()
    {
        List<ControlAjuste> l = new List<ControlAjuste>();
        if (actual < Cantidad && contenidos[actual] != null)
            l.AddRange(contenidos[actual].GetComponentsInChildren<ControlAjuste>(false));
        l.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));
        return l;
    }

    // Arriba/abajo entre filas (y hasta GUARDAR); izquierda/derecha la manejan las filas.
    void ActualizarNavegacion()
    {
        List<ControlAjuste> filas = FilasActuales();
        Selectable guardar = botonGuardar != null && botonGuardar.gameObject.activeInHierarchy ? botonGuardar : null;
        for (int f = 0; f < filas.Count; f++)
        {
            Selectable arriba = f > 0 ? filas[f - 1].Principal : null;
            Selectable abajo = f < filas.Count - 1 ? filas[f + 1].Principal : guardar;
            foreach (Selectable s in filas[f].Controles)
            {
                Navigation n = s.navigation;
                n.mode = Navigation.Mode.Explicit;
                n.selectOnUp = arriba;
                n.selectOnDown = abajo;
                n.selectOnLeft = null;
                n.selectOnRight = null;
                s.navigation = n;
            }
        }
        if (guardar != null)
        {
            Navigation n = guardar.navigation;
            n.mode = Navigation.Mode.Explicit;
            n.selectOnUp = filas.Count > 0 ? filas[filas.Count - 1].Principal : null;
            n.selectOnDown = filas.Count > 0 ? filas[0].Principal : null;
            n.selectOnLeft = null;
            n.selectOnRight = null;
            guardar.navigation = n;
        }
    }

    void SeleccionarPrimeraFila()
    {
        EventSystem es = EventSystem.current;
        List<ControlAjuste> filas = FilasActuales();
        if (filas.Count > 0)
        {
            Selectable p = filas[0].Principal;
            if (es != null && p != null) { es.SetSelectedGameObject(null); es.SetSelectedGameObject(p.gameObject); }
            Notificar(filas[0]);
            return;
        }
        if (primeraFila == null || actual >= primeraFila.Length || primeraFila[actual] == null) return;
        FilaConfiguracion f = primeraFila[actual];
        if (es != null) { es.SetSelectedGameObject(null); es.SetSelectedGameObject(f.gameObject); }
        Notificar(f);
    }

    public void RestablecerPestana()
    {
        if (actual >= Cantidad || contenidos[actual] == null) return;
        foreach (ControlAjuste c in contenidos[actual].GetComponentsInChildren<ControlAjuste>(true)) c.Restablecer();
        foreach (FilaConfiguracion f in contenidos[actual].GetComponentsInChildren<FilaConfiguracion>(true)) f.Restablecer();
    }

    void ActualizarGuardar()
    {
        bool hay = Ajustes.HayCambios;
        if (botonGuardar != null)
        {
            botonGuardar.interactable = hay;
            if (actual == indiceControles) botonGuardar.gameObject.SetActive(hay);
        }
        if (textoGuardar != null)
        {
            textoGuardar.text = !hay ? "SIN CAMBIOS" : DispositivoEntrada.UsandoMando ? "GUARDAR  [START]" : "GUARDAR  [G]";
            textoGuardar.color = hay ? HUESO : AZUL;
        }
        if (isActiveAndEnabled) ActualizarNavegacion(); // las opciones cambian cuál es su control principal
    }

    void AbrirConfirmacion()
    {
        EventSystem es = EventSystem.current;
        antesDeConfirmar = es != null ? es.currentSelectedGameObject : null;
        confirmarSalida.SetActive(true);
        Sonidos.Reproducir(Sonidos.ABRIR_PANEL);
        confirmarSalida.transform.SetAsLastSibling();
        if (es != null && confirmarGuardar != null) es.SetSelectedGameObject(confirmarGuardar.gameObject);
    }

    void CerrarConfirmacion()
    {
        if (confirmarSalida != null && confirmarSalida.activeSelf && !Sonidos.HuboFuerte) Sonidos.Reproducir(Sonidos.VOLVER);
        if (confirmarSalida != null) confirmarSalida.SetActive(false);
        EventSystem es = EventSystem.current;
        if (es != null && antesDeConfirmar != null && antesDeConfirmar.activeInHierarchy) es.SetSelectedGameObject(antesDeConfirmar);
    }

    // Lo llama cada fila al quedar seleccionada. Los textos van en español; TextoLocalizado los traduce.
    public void Notificar(ControlAjuste fila) => MostrarDescripcion(fila.gameObject, fila.Titulo, fila.Descripcion);
    public void Notificar(FilaConfiguracion fila) => MostrarDescripcion(fila.gameObject, fila.Titulo, fila.Descripcion);

    void MostrarDescripcion(GameObject fila, string titulo, string texto)
    {
        bool cambio = ultima == null || !ultima.transform.IsChildOf(fila.transform);
        EventSystem es = EventSystem.current;
        ultima = es != null && es.currentSelectedGameObject != null ? es.currentSelectedGameObject : fila;
        if (descTitulo != null) descTitulo.text = titulo;
        if (descTexto != null) descTexto.text = texto;
        if (cambio) alCambiarSeleccion?.Invoke();
    }
}

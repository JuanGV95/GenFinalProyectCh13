using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Una fila de Configuración hecha con controles nativos de Unity:
//   Deslizador  Slider de Unity (volúmenes). 0 a 1 en el Slider = 0 a 100 en el ajuste.
//   Lista       TMP_Dropdown (idioma, resolución, modo de pantalla).
//   Opciones    Toggles en un ToggleGroup (SÍ / NO).
// La fila no guarda nada por su cuenta: deja el cambio pendiente en Ajustes y el botón
// GUARDAR del panel lo aplica. Lo arma el menú H-EROE > Configuración > Convertir a controles nativos.
//
// Teclado y mando: W/S cambian de fila; A/D (o izquierda/derecha) cambian el valor,
// también en las listas sin abrirlas. ENTER abre la lista.
public class ControlAjuste : MonoBehaviour, IPointerEnterHandler
{
    public enum Tipo { Deslizador, Lista, Opciones }
    public enum Fuente { Fijas, Resoluciones }

    [Header("Datos")]
    [SerializeField] Tipo tipo = Tipo.Lista;
    [SerializeField] string clave;
    [SerializeField] string titulo;
    [SerializeField, TextArea(2, 6)] string descripcion;
    [Tooltip("Fijas = usa 'opciones'. Las demás se llenan solas con lo que tenga el equipo.")]
    [SerializeField] Fuente fuente = Fuente.Fijas;
    [Tooltip("Textos en español (la tabla de idioma los traduce).")]
    [SerializeField] string[] opciones;
    [Tooltip("Valor que se guarda para cada opción. Vacío = la posición (0, 1, 2…).")]
    [SerializeField] float[] valores;

    [Header("Piezas")]
    [SerializeField] PanelConfiguracion panel;
    [SerializeField] GameObject fondoNormal;
    [SerializeField] GameObject fondoActivo;
    [SerializeField] Slider deslizador;
    [SerializeField] Image relleno;
    [SerializeField] TextMeshProUGUI porcentaje;
    [SerializeField] TMP_Dropdown lista;
    [SerializeField] Toggle[] botones;
    [SerializeField] TextMeshProUGUI[] botonesTexto;

    static readonly Color HUESO = new Color32(0xD5, 0xD9, 0xDC, 0xFF);
    static readonly Color AZUL = new Color32(0x87, 0x99, 0xAB, 0xFF);
    static readonly Color ROJO = new Color32(0xC3, 0x3A, 0x37, 0xFF);

    bool activa;
    bool refrescando;
    bool abiertaAntes;
    float ultimoTick;

    public string Clave => clave;
    public string Titulo => titulo;
    public string Descripcion => descripcion;
    public Tipo TipoControl => tipo;
    public bool Abierta => lista != null && lista.IsExpanded;

    // El control que recibe el foco del teclado o del mando.
    public Selectable Principal
    {
        get
        {
            switch (tipo)
            {
                case Tipo.Deslizador: return deslizador;
                case Tipo.Lista: return lista;
                default:
                    if (botones == null || botones.Length == 0) return null;
                    return botones[Mathf.Clamp(IndiceActual(), 0, botones.Length - 1)];
            }
        }
    }

    public IEnumerable<Selectable> Controles
    {
        get
        {
            if (deslizador != null) yield return deslizador;
            if (lista != null) yield return lista;
            if (botones != null) foreach (Toggle t in botones) if (t != null) yield return t;
        }
    }

    // ---------- lo llama el constructor del Editor ----------
    public void Configurar(Tipo t, string c, string tit, string desc, Fuente f, string[] ops, float[] vals,
        PanelConfiguracion p, GameObject normal, GameObject activo)
    {
        tipo = t; clave = c; titulo = tit; descripcion = desc; fuente = f; opciones = ops; valores = vals;
        panel = p; fondoNormal = normal; fondoActivo = activo;
    }

    public void ConfigurarDeslizador(Slider s, Image r, TextMeshProUGUI pct) { deslizador = s; relleno = r; porcentaje = pct; }
    public void ConfigurarLista(TMP_Dropdown d) { lista = d; }
    public void ConfigurarOpciones(Toggle[] t, TextMeshProUGUI[] textos) { botones = t; botonesTexto = textos; }

    // ---------- ciclo de vida ----------
    void Awake()
    {
        if (!Application.isPlaying) return;
        if (deslizador != null) deslizador.onValueChanged.AddListener(v =>
        {
            if (refrescando) return;
            Ajustes.Fijar(clave, Mathf.Round(v * 100f));
            if (Time.unscaledTime - ultimoTick > 0.06f) { ultimoTick = Time.unscaledTime; Sonidos.Reproducir(Sonidos.TICK); }
        });
        if (lista != null) lista.onValueChanged.AddListener(i =>
        {
            if (refrescando) return;
            Ajustes.Fijar(clave, ValorDe(i));
            Sonidos.Suave(Sonidos.CONFIRMAR);
        });
        if (botones != null)
            for (int i = 0; i < botones.Length; i++)
            {
                int n = i;
                if (botones[i] != null) botones[i].onValueChanged.AddListener(on =>
                {
                    if (!on || refrescando) return;
                    Ajustes.Fijar(clave, ValorDe(n));
                    SonarOpcion(ValorDe(n));
                });
            }
        foreach (Selectable s in Controles)
        {
            if (s.GetComponent<AjusteLateral>() == null) s.gameObject.AddComponent<AjusteLateral>();
            s.GetComponent<AjusteLateral>().fila = this;
        }
        if (lista != null && AjustesPantalla.EsWeb && fuente == Fuente.Resoluciones) lista.interactable = false;
    }

    void OnEnable()
    {
        Ajustes.alCambiarPendiente += Refrescar;
        Localizacion.alCambiar += RefrescarOpciones;
        RefrescarOpciones();
        activa = EstaActiva();
        Refrescar();
    }

    void OnDisable()
    {
        Ajustes.alCambiarPendiente -= Refrescar;
        Localizacion.alCambiar -= RefrescarOpciones;
    }

    void Update()
    {
        bool abierta = Abierta;
        if (abierta && !abiertaAntes) Sonidos.Reproducir(Sonidos.DESPLEGABLE);
        abiertaAntes = abierta;

        bool a = EstaActiva();
        if (a == activa) return;
        activa = a;
        if (a && panel != null) panel.Notificar(this);
        Refrescar();
    }

    bool EstaActiva()
    {
        EventSystem es = EventSystem.current;
        GameObject sel = es != null ? es.currentSelectedGameObject : null;
        return sel != null && sel.transform.IsChildOf(transform);
    }

    // El mouse selecciona la fila al pasar por encima (como en el menú principal).
    public void OnPointerEnter(PointerEventData datos)
    {
        EventSystem es = EventSystem.current;
        if (es == null || EstaActiva() || (panel != null && panel.HayListaAbierta)) return;
        Selectable p = Principal;
        if (p != null && p.IsInteractable()) es.SetSelectedGameObject(p.gameObject);
    }

    // ---------- valor ----------
    int Cantidad => tipo == Tipo.Lista && lista != null ? lista.options.Count : (botones != null ? botones.Length : 0);

    float ValorDe(int i) => valores != null && i < valores.Length && fuente == Fuente.Fijas ? valores[i] : i;

    int IndiceActual()
    {
        float v = Ajustes.Valor(clave);
        switch (fuente)
        {
            case Fuente.Resoluciones: return AjustesPantalla.IndiceResolucion(v);
        }
        if (valores != null && valores.Length > 0)
        {
            int mejor = 0;
            for (int i = 1; i < valores.Length; i++)
                if (Mathf.Abs(valores[i] - v) < Mathf.Abs(valores[mejor] - v)) mejor = i;
            return mejor;
        }
        return Mathf.RoundToInt(v);
    }

    // A/D o izquierda/derecha sobre una lista o unas opciones. (El Slider ya lo hace solo.)
    public void Ajustar(int dir)
    {
        if (tipo == Tipo.Deslizador || Abierta) return;
        int n = Cantidad;
        if (n == 0) return;
        int actual = IndiceActual();
        int i = Mathf.Clamp(actual + dir, 0, n - 1);
        if (tipo == Tipo.Lista && lista != null && !lista.interactable) return;
        if (i == actual) { Sonidos.Reproducir(Sonidos.BLOQUEADA); return; }
        Ajustes.Fijar(clave, ValorDe(i));
        if (tipo == Tipo.Opciones) SonarOpcion(ValorDe(i));
        else Sonidos.Suave(Sonidos.NAVEGAR);
        if (tipo == Tipo.Opciones && EventSystem.current != null && Principal != null)
            EventSystem.current.SetSelectedGameObject(Principal.gameObject);
    }

    // SÍ suena a "activar", NO a "desactivar".
    void SonarOpcion(float valor) => Sonidos.Reproducir(valor > 0.5f ? Sonidos.ACTIVAR : Sonidos.DESACTIVAR);

    public void Restablecer() => Ajustes.Fijar(clave, Ajustes.PorDefecto(clave));

    // ---------- visual ----------
    void RefrescarOpciones()
    {
        if (lista == null) return;
        string[] fuenteTextos;
        switch (fuente)
        {
            case Fuente.Resoluciones: fuenteTextos = AjustesPantalla.OpcionesResolucion(); break;
            default: fuenteTextos = opciones ?? new string[0]; break;
        }
        List<TMP_Dropdown.OptionData> datos = new List<TMP_Dropdown.OptionData>();
        foreach (string t in fuenteTextos) datos.Add(new TMP_Dropdown.OptionData(Localizacion.T(t)));
        refrescando = true;
        lista.ClearOptions();
        lista.AddOptions(datos);
        refrescando = false;
        Refrescar();
    }

    public void Refrescar()
    {
        if (string.IsNullOrEmpty(clave)) return;
        refrescando = true;
        switch (tipo)
        {
            case Tipo.Deslizador:
                if (deslizador != null)
                {
                    deslizador.SetValueWithoutNotify(Mathf.Clamp01(Ajustes.Valor(clave) / 100f));
                    if (porcentaje != null)
                    {
                        porcentaje.text = Mathf.RoundToInt(deslizador.normalizedValue * 100f) + "%";
                        porcentaje.color = activa ? HUESO : AZUL;
                    }
                    if (relleno != null) relleno.color = activa ? HUESO : ROJO;
                }
                break;

            case Tipo.Lista:
                if (lista != null && lista.options.Count > 0)
                {
                    int indice = IndiceActual();
                    if (fuente == Fuente.Resoluciones)
                    {
                        // En SIN BORDES la resolución es la del monitor y no se puede cambiar.
                        bool sinBordes = AjustesPantalla.SinBordes(Ajustes.Valor(Ajustes.MODO_PANTALLA));
                        lista.interactable = !sinBordes && !AjustesPantalla.EsWeb;
                        if (sinBordes)
                        {
                            int nativa = AjustesPantalla.Resoluciones.IndexOf(AjustesPantalla.Nativa);
                            if (nativa >= 0) indice = nativa;
                        }
                    }
                    lista.SetValueWithoutNotify(Mathf.Clamp(indice, 0, lista.options.Count - 1));
                }
                break;

            case Tipo.Opciones:
                int sel = IndiceActual();
                if (botones != null)
                    for (int i = 0; i < botones.Length; i++)
                    {
                        if (botones[i] != null) botones[i].SetIsOnWithoutNotify(i == sel);
                        if (botonesTexto != null && i < botonesTexto.Length && botonesTexto[i] != null)
                            botonesTexto[i].color = i == sel ? HUESO : AZUL;
                    }
                break;
        }
        refrescando = false;

        if (fondoNormal != null && fondoNormal.activeSelf == activa) fondoNormal.SetActive(!activa);
        if (fondoActivo != null && fondoActivo.activeSelf != activa) fondoActivo.SetActive(activa);
    }
}

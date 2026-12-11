using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ventana "¿Estás seguro?" reutilizable. Empieza oculta.
//   ventana.Mostrar("¿SALIR DE LA MISIÓN?", "Se pierde el progreso…", "SALIR", () => Salir());
// - Al abrir, el foco queda en CANCELAR (para no aceptar por accidente).
// - ESC, B o Start cancelan. ENTER / A sobre el botón elegido lo pulsan.
// - Los textos van en español; TextoLocalizado los traduce.
// La arma el menú H-EROE > Pausa > Agregar confirmaciones.
public class VentanaConfirmacion : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI titulo;
    [SerializeField] TextMeshProUGUI texto;
    [SerializeField] Button aceptar;
    [SerializeField] TextMeshProUGUI textoAceptar;
    [SerializeField] Button cancelar;

    Action accion;
    GameObject antes;
    bool conectada;

    public bool Abierta => gameObject.activeSelf;
    // Cuadro en que se cerró: así ESC no cierra la ventana y además reanuda en el mismo cuadro.
    public int CuadroCierre { get; private set; } = -1;

    public void Configurar(TextMeshProUGUI tit, TextMeshProUGUI txt, Button si, TextMeshProUGUI txtSi, Button no)
    {
        titulo = tit; texto = txt; aceptar = si; textoAceptar = txtSi; cancelar = no;
    }

    public void Mostrar(string tituloEs, string textoEs, string aceptarEs, Action alAceptar)
    {
        if (!conectada)
        {
            conectada = true;
            if (aceptar != null) aceptar.onClick.AddListener(Aceptar);
            if (cancelar != null) cancelar.onClick.AddListener(() => { Sonidos.Reproducir(Sonidos.VOLVER); Cerrar(); });
        }
        accion = alAceptar;
        if (titulo != null) titulo.text = tituloEs;
        if (texto != null) texto.text = textoEs;
        if (textoAceptar != null) textoAceptar.text = aceptarEs;

        EventSystem es = EventSystem.current;
        antes = es != null ? es.currentSelectedGameObject : null;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        Sonidos.Reproducir(Sonidos.ABRIR_PANEL);
        if (es != null && cancelar != null) { es.SetSelectedGameObject(null); es.SetSelectedGameObject(cancelar.gameObject); }
    }

    public void Cerrar()
    {
        if (!Abierta) return;
        gameObject.SetActive(false);
        CuadroCierre = Time.frameCount;
        accion = null;
        EventSystem es = EventSystem.current;
        if (es != null && antes != null && antes.activeInHierarchy) es.SetSelectedGameObject(antes);
    }

    void Aceptar()
    {
        Action a = accion;
        Cerrar();
        a?.Invoke();
    }

    void Update()
    {
        if (EntradaUI.Volver() || EntradaUI.Pausa()) { Sonidos.Reproducir(Sonidos.VOLVER); Cerrar(); return; }

        // Si se hace clic en el fondo, el foco vuelve a CANCELAR.
        EventSystem es = EventSystem.current;
        if (es != null && es.currentSelectedGameObject == null && cancelar != null) es.SetSelectedGameObject(cancelar.gameObject);
    }
}

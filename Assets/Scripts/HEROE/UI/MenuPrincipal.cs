using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

// Control del menú principal.
// - Al abrirse, selecciona la primera opción (teclado y mando funcionan de inmediato).
// - Si se hace clic en un espacio vacío, recupera la última opción seleccionada,
//   para que el teclado o el mando nunca se queden "sin foco".
// - Cambia el texto de descripción según la opción activa.
// - Al iniciar, oculta los paneles de "panelesOcultosAlIniciar" (Configuración, Créditos).
// No depende de GameManager, UIManager ni AudioManager: las acciones de cada opción
// se conectan en el On Click () de su Button.
public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] OpcionMenu[] opciones;
    [SerializeField] TextMeshProUGUI descripcion;

    [Tooltip("Paneles que deben empezar ocultos al darle Play (Configuración, Créditos…). " +
             "Así se pueden dejar visibles en el Editor mientras se trabaja en ellos.")]
    [SerializeField] GameObject[] panelesOcultosAlIniciar;

    [Tooltip("Se dispara cada vez que cambia la opción activa. Útil para conectar un sonido.")]
    public UnityEvent alCambiarOpcion;

    GameObject ultima;

    public void Configurar(OpcionMenu[] ops, TextMeshProUGUI desc)
    {
        opciones = ops;
        descripcion = desc;
    }

    void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        QuitarSalirEnWeb();
#endif
        if (panelesOcultosAlIniciar == null) return;
        foreach (GameObject p in panelesOcultosAlIniciar)
            if (p != null && p != gameObject) p.SetActive(false);
    }

    void OnEnable()
    {
        StartCoroutine(SeleccionarPrimera());
    }

    IEnumerator SeleccionarPrimera()
    {
        yield return null; // esperar a que el EventSystem esté listo
        if (opciones == null || opciones.Length == 0 || EventSystem.current == null) yield break;
        GameObject primera = ultima != null ? ultima : opciones[0].gameObject;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(primera);
    }

    void Update()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return;
        if (es.currentSelectedGameObject == null && ultima != null && ultima.activeInHierarchy)
            es.SetSelectedGameObject(ultima);
    }

    // En la versión web no se puede cerrar el juego (Application.Quit no hace nada en el navegador):
    // se oculta la opción SALIR (la que llama a Salir en su On Click) y la ayuda "ESC SALIR",
    // y la navegación con teclado o mando salta por encima de ella.
    void QuitarSalirEnWeb()
    {
        if (opciones == null) return;
        List<OpcionMenu> quedan = new List<OpcionMenu>();
        foreach (OpcionMenu op in opciones)
        {
            if (op == null) continue;
            Button bt = op.GetComponent<Button>();
            bool esSalir = false;
            if (bt != null)
                for (int i = 0; i < bt.onClick.GetPersistentEventCount(); i++)
                    if (bt.onClick.GetPersistentMethodName(i) == nameof(Salir)) esSalir = true;
            if (!esSalir) { quedan.Add(op); continue; }

            // Unir a los vecinos de SALIR entre sí antes de ocultarla.
            if (bt.navigation.mode == Navigation.Mode.Explicit)
            {
                Selectable arriba = bt.navigation.selectOnUp, abajo = bt.navigation.selectOnDown;
                foreach (OpcionMenu otra in opciones)
                {
                    Button ob = otra != null ? otra.GetComponent<Button>() : null;
                    if (ob == null || ob == bt || ob.navigation.mode != Navigation.Mode.Explicit) continue;
                    Navigation n = ob.navigation;
                    if (n.selectOnDown == bt) n.selectOnDown = abajo == bt ? null : abajo;
                    if (n.selectOnUp == bt) n.selectOnUp = arriba == bt ? null : arriba;
                    ob.navigation = n;
                }
            }
            op.gameObject.SetActive(false);
        }
        opciones = quedan.ToArray();

        Transform ayuda = BuscarEnEscena(transform.root, "AyudaSALIR");
        if (ayuda != null)
        {
            ayuda.gameObject.SetActive(false);
            Transform tecla = ayuda.parent != null ? ayuda.parent.Find("TeclaESC") : null;
            if (tecla != null) tecla.gameObject.SetActive(false);
        }
    }

    static Transform BuscarEnEscena(Transform t, string nombre)
    {
        if (t.name == nombre) return t;
        foreach (Transform h in t) { Transform r = BuscarEnEscena(h, nombre); if (r != null) return r; }
        return null;
    }

    // Para el On Click () de SALIR: cierra el juego (en el Editor detiene el Play).
    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Notificar(OpcionMenu opcion)
    {
        bool cambio = ultima != opcion.gameObject;
        ultima = opcion.gameObject;
        if (descripcion != null) descripcion.text = opcion.Descripcion;
        if (cambio) alCambiarOpcion?.Invoke();
    }
}

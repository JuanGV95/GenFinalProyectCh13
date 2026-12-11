using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Objeto invisible que crea Sonidos al iniciar. No se pone a mano.
//   - Suena NAVEGAR cuando cambia la opción seleccionada (teclado, mando o mouse), en cualquier menú.
//   - Suena CONFIRMAR al pulsar cualquier Button de la escena.
//   - Reproduce los sonidos "suaves" al final del cuadro, si nada más específico sonó.
[AddComponentMenu("")]
[DefaultExecutionOrder(2000)]
public class SonidosUI : MonoBehaviour
{
    static SonidosUI instancia;
    static readonly HashSet<int> conectados = new HashSet<int>();
    static readonly Dictionary<string, int> prioridad = new Dictionary<string, int>
    {
        { Sonidos.NAVEGAR, 1 }, { Sonidos.TRANSICION, 2 }, { Sonidos.CONFIRMAR, 3 },
    };

    string pendiente;
    GameObject ultima;

    void Awake() => instancia = this;

    public static void Encolar(string nombre)
    {
        if (instancia == null || Sonidos.AlCargar) return;
        int p = prioridad.TryGetValue(nombre, out int v) ? v : 2;
        int actual = instancia.pendiente != null && prioridad.TryGetValue(instancia.pendiente, out int a) ? a : 0;
        if (p >= actual) instancia.pendiente = nombre;
    }

    // Todos los Button de las escenas abiertas suenan al pulsarse (también los que están ocultos).
    public static void ConectarBotones()
    {
        foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!conectados.Add(b.GetInstanceID())) continue;
            b.onClick.AddListener(() => Sonidos.Suave(Sonidos.CONFIRMAR));
        }
    }

    void LateUpdate()
    {
        EventSystem es = EventSystem.current;
        GameObject sel = es != null ? es.currentSelectedGameObject : null;
        if (sel != ultima)
        {
            if (sel != null && ultima != null) Encolar(Sonidos.NAVEGAR);
            ultima = sel;
        }

        if (pendiente != null)
        {
            if (!Sonidos.HuboFuerte) Sonidos.Tocar(pendiente);
            pendiente = null;
        }
    }
}

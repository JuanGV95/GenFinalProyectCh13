using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Pestañas de actos de la Selección de misión (ACTO I, ACTO II, ACTO III, REJUGABLES).
// Cada pestaña es un Button nativo con su texto como hijo; su On Click () llama a Seleccionar(n)
// y las teclas [Q] / [E] (también Buttons) llaman a Anterior() / Siguiente().
// En teclado y mando: Q / E o LB / RB. Las pestañas no entran en la navegación con flechas,
// para que izquierda / derecha sigan moviéndose entre las tarjetas.
// Lo arma H-EROE > Selección de misión > Pestañas con botones (con la escena SeleccionMision abierta).
[System.Serializable]
public class PestanaActo
{
    public enum Desbloqueo { Abierta, AlCompletarMision, Cerrada }

    public string nombre = "ACTO";
    public Button boton;
    public TextMeshProUGUI texto;
    public Desbloqueo desbloqueo = Desbloqueo.Cerrada;
    [Tooltip("Solo con AlCompletarMision: id de la misión que hay que completar (la misión de acto).")]
    public string idMisionRequerida;
    [Tooltip("Lo que se muestra mientras la pestaña está abierta. Vacío = esta pestaña todavía no tiene misiones.")]
    public GameObject contenido;
    [Tooltip("Aviso al intentar abrirla mientras está cerrada.")]
    public string avisoCerrada = "ESTE ACTO TODAVÍA ESTÁ CERRADO.";

    public bool Abierta =>
        desbloqueo == Desbloqueo.Abierta ||
        (desbloqueo == Desbloqueo.AlCompletarMision && !string.IsNullOrEmpty(idMisionRequerida) &&
         Progreso.MejorCalificacion(idMisionRequerida) != "-");
}

public class PestanasActos : MonoBehaviour
{
    [SerializeField] SeleccionMision seleccion;
    [SerializeField] PestanaActo[] pestanas;
    [Tooltip("Sprite de la pestaña activa y de las demás.")]
    [SerializeField] Sprite spriteActiva;
    [SerializeField] Sprite spriteInactiva;
    [SerializeField] Color textoAbierta = new Color32(213, 217, 220, 255);
    [SerializeField] Color textoCerrada = new Color32(135, 153, 171, 140);
    [SerializeField] string avisoSinMisiones = "ESTE ACTO ESTARÁ DISPONIBLE PRONTO.";

    int actual;

    public int Actual => actual;

    public void Configurar(SeleccionMision sel, PestanaActo[] p, Sprite activa, Sprite inactiva)
    {
        seleccion = sel; pestanas = p; spriteActiva = activa; spriteInactiva = inactiva;
    }

    void OnEnable() => Mostrar();

    void Update()
    {
        if (EntradaUI.PestanaAnterior()) Anterior();
        else if (EntradaUI.PestanaSiguiente()) Siguiente();
    }

    // On Click () de [Q].
    public void Anterior() => Seleccionar(actual - 1);

    // On Click () de [E] y de la ayuda [Q/E] PESTAÑA.
    public void Siguiente() => Seleccionar(actual + 1);

    // On Click () de cada pestaña.
    public void Seleccionar(int indice)
    {
        if (pestanas == null || indice < 0 || indice >= pestanas.Length) return;
        if (indice == actual) return;
        PestanaActo p = pestanas[indice];

        if (!p.Abierta) { Avisar(p.avisoCerrada); return; }
        if (p.contenido == null && indice != 0) { Avisar(avisoSinMisiones); return; }

        actual = indice;
        Sonidos.Reproducir(Sonidos.PESTANA);
        Mostrar();
    }

    public void Mostrar()
    {
        if (pestanas == null) return;
        for (int i = 0; i < pestanas.Length; i++)
        {
            PestanaActo p = pestanas[i];
            if (p == null) continue;
            if (p.boton != null && p.boton.image != null && spriteActiva != null && spriteInactiva != null)
                p.boton.image.sprite = i == actual ? spriteActiva : spriteInactiva;
            if (p.texto != null) p.texto.color = p.Abierta ? textoAbierta : textoCerrada;
            if (p.contenido != null) p.contenido.SetActive(i == actual);
        }
    }

    void Avisar(string texto)
    {
        if (seleccion != null) seleccion.Avisar(texto);
        else Sonidos.Reproducir(Sonidos.BLOQUEADA);
    }
}

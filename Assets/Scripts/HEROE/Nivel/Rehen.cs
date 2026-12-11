using System.Collections;
using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Rehén que el jugador libera acercándose y presionando G (o X / cuadrado en el mando).
// (F es el ataque pesado de Andrés: por eso se libera con G.)
// Al liberarlo suma al contador de rehenes del HUD; al liberar a todos, la misión se gana.
// El HUD cuenta solo cuántos rehenes hay en la escena, así que basta con poner este componente.
public class Rehen : MonoBehaviour
{
    [Tooltip("Distancia a la que aparece el aviso y se puede liberar.")]
    [SerializeField] float distancia = 2f;
    [SerializeField] string tecla = "F";
    [SerializeField] string textoAviso = "LIBERAR REHÉN";

    [Header("Opcional")]
    [Tooltip("Si se asigna y está en alerta, no se puede liberar hasta despejar la habitación.")]
    [SerializeField] ZonaPatrulla zona;
    [SerializeField] bool bloquearConEnemigosEnAlerta = true;
    [Tooltip("Segundos hasta que el rehén desaparece después de liberarlo. Negativo = se queda.")]
    [SerializeField] float desaparecerTras = 1.5f;
    [Tooltip("Para animaciones, sonidos o diálogos de la Coordinadora al liberarlo.")]
    [SerializeField] UnityEvent alLiberar;

    // Teclas fijas (no dependen del valor guardado en la escena).
    const string TECLA = "G";
    const string BOTON_MANDO = "X";

    Transform jugador;
    bool avisoVisible;

    public bool Liberado { get; private set; }

    void Update()
    {
        if (Liberado) return;
        if (jugador == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go == null) return;
            jugador = go.transform;
        }

        bool cerca = Vector3.Distance(transform.position, jugador.position) <= distancia;
        bool bloqueado = zona != null && bloquearConEnemigosEnAlerta && zona.Alerta;

        if (cerca && !bloqueado)
        {
            if (!avisoVisible) { HUDJuego.Instancia?.MostrarAviso(this, TECLA, textoAviso, BOTON_MANDO); avisoVisible = true; }
            if (PresionoInteractuar()) Liberar();
        }
        else if (avisoVisible)
        {
            HUDJuego.Instancia?.OcultarAviso(this);
            avisoVisible = false;
        }
    }

    public void Liberar()
    {
        if (Liberado) return;
        Liberado = true;
        if (avisoVisible) { HUDJuego.Instancia?.OcultarAviso(this); avisoVisible = false; }
        HUDJuego.Instancia?.RescatarRehen();
        alLiberar?.Invoke();
        if (desaparecerTras >= 0f) StartCoroutine(Desaparecer());
    }

    IEnumerator Desaparecer()
    {
        yield return new WaitForSeconds(desaparecerTras);
        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        if (avisoVisible) HUDJuego.Instancia?.OcultarAviso(this);
        avisoVisible = false;
    }

    static bool PresionoInteractuar()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.G);
#endif
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Liberado ? Color.green : new Color(0.3f, 0.7f, 1f, 1f);
        Gizmos.DrawWireSphere(transform.position, distancia);
    }
}

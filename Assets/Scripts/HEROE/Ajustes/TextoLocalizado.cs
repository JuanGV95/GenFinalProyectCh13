using TMPro;
using UnityEngine;

// Traduce un texto de TextMeshPro al idioma elegido en Configuración.
// El texto se sigue escribiendo en español (en el Inspector o desde código);
// este componente lo cambia por su traducción cuando el idioma es inglés.
// Lo agrega solo el menú H-EROE > Idioma > Agregar textos localizados.
[DisallowMultipleComponent]
[DefaultExecutionOrder(1000)] // después de los scripts que escriben textos en Update
[RequireComponent(typeof(TMP_Text))]
public class TextoLocalizado : MonoBehaviour
{
    [Tooltip("Actívalo en textos de diálogo o radio: usan el idioma de SUBTÍTULOS en vez del de la interfaz.")]
    public bool esSubtitulo;

    TMP_Text texto;
    string fuente;   // el texto en español
    string escrito;  // lo último que escribió este componente

    void Awake() => texto = GetComponent<TMP_Text>();

    void OnEnable()
    {
        Localizacion.alCambiar += Retraducir;
        // Mientras estuvo oculto no escuchó los cambios de idioma: se pone al día al aparecer.
        Revisar();
        Retraducir();
    }

    void OnDisable() => Localizacion.alCambiar -= Retraducir;

    void LateUpdate() => Revisar();

    // Si alguien (Inspector o código) cambió el texto, ese es el nuevo texto en español.
    void Revisar()
    {
        if (texto == null) return;
        string actual = texto.text;
        if (ReferenceEquals(actual, escrito) || actual == escrito) return;
        fuente = actual;
        Escribir();
    }

    void Retraducir()
    {
        if (texto == null) return;
        if (fuente == null) fuente = texto.text;
        Escribir();
    }

    void Escribir()
    {
        string traducido = Localizacion.T(fuente, esSubtitulo ? Localizacion.Subtitulos : Localizacion.Interfaz);
        if (texto.text != traducido) texto.text = traducido;
        escrito = texto.text;
    }

    // El texto original en español (útil para depurar).
    public string Fuente => fuente;
}

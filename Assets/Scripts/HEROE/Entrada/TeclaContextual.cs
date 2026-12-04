using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Texto de una tecla dibujada en la interfaz (ENTER, ESC, Q/E, CLIC…).
// Con teclado muestra la tecla (traducida si hace falta: ESPACIO -> SPACE);
// con mando muestra el botón equivalente (A, B, LB/RB, RT…).
// El texto se sigue escribiendo como tecla de teclado, en el Inspector o desde código.
// Lo agrega el menú H-EROE > Controles > Agregar botones de mando.
[DisallowMultipleComponent]
[DefaultExecutionOrder(1001)]
[RequireComponent(typeof(TMP_Text))]
public class TeclaContextual : MonoBehaviour
{
    [Tooltip("Botón de mando para esta tecla. Vacío = se usa la tabla general (ENTER -> A, ESC -> B…).")]
    public string mando;

    // Equivalencias generales en los menús (las mismas que usa EntradaUI).
    static readonly Dictionary<string, string> tabla = new Dictionary<string, string>
    {
        { "ENTER", "A" }, { "ESC", "B" }, { "ESPACIO", "A" },
        { "W/S", "STICK" }, { "A/D", "STICK" }, { "W A S D", "STICK IZQ" },
        { "Q/E", "LB/RB" }, { "Q", "LB" }, { "E", "RB" },
        { "F", "Y" }, { "R", "X" }, { "G", "START" },
        { "CLIC", "RT" }, { "CLIC IZQ", "RT" }, { "CTRL", "B" }, { "SHIFT", "L3" },
    };

    public static string Mando(string tecla) =>
        tecla != null && tabla.TryGetValue(tecla.Trim().ToUpperInvariant(), out string b) ? b : tecla;

    TMP_Text texto;
    string fuente;
    string escrito;

    void Awake()
    {
        texto = GetComponent<TMP_Text>();
        // Los botones de mando pueden ser más largos que la tecla: el texto se encoge si no cabe.
        if (!texto.enableAutoSizing)
        {
            texto.fontSizeMax = texto.fontSize;
            texto.fontSizeMin = Mathf.Max(8f, texto.fontSize * 0.5f);
            texto.enableAutoSizing = true;
        }
        texto.textWrappingMode = TextWrappingModes.NoWrap;
    }

    void OnEnable()
    {
        DispositivoEntrada.alCambiar += Escribir;
        Localizacion.alCambiar += Escribir;
        // Mientras estuvo oculto no escuchó los cambios: se pone al día al aparecer.
        Revisar();
        Escribir();
    }

    void OnDisable()
    {
        DispositivoEntrada.alCambiar -= Escribir;
        Localizacion.alCambiar -= Escribir;
    }

    void LateUpdate() => Revisar();

    void Revisar()
    {
        if (texto == null) return;
        string actual = texto.text;
        if (ReferenceEquals(actual, escrito) || actual == escrito) return;
        fuente = actual;
        Escribir();
    }

    void Escribir()
    {
        if (texto == null) return;
        if (fuente == null) fuente = texto.text;
        string nuevo = DispositivoEntrada.UsandoMando
            ? (string.IsNullOrEmpty(mando) ? Mando(fuente) : mando)
            : Localizacion.T(fuente);
        if (texto.text != nuevo) texto.text = nuevo;
        escrito = texto.text;
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

// Idioma del juego (español / inglés).
// Los textos se escriben en español, como siempre; la traducción sale de la tabla
// Assets/Resources/HEROE/Idioma.txt (una línea por texto: ESPAÑOL<TAB>ENGLISH).
//
// - En la interfaz no hay que hacer nada: cada texto con el componente TextoLocalizado
//   se traduce solo, también los que cambia el código (contadores, avisos, nombres de misión).
// - Desde código: Localizacion.T("VOLVER") o Localizacion.F("TE FALTAN {0} PUNTOS", n).
// - Si un texto no está en la tabla, se muestra en español (no se rompe nada).
public static class Localizacion
{
    public enum Idioma { Espanol = 0, Ingles = 1 }

    public static Idioma Interfaz { get; private set; } = Idioma.Espanol;
    public static Idioma Subtitulos { get; private set; } = Idioma.Espanol;

    // Se dispara cuando cambia el idioma de la interfaz o el de subtítulos.
    public static event Action alCambiar;

    const string RUTA_TABLA = "HEROE/Idioma";

    static Dictionary<string, string> exactos;
    static Dictionary<string, string> mayusculas;
    static List<(Regex patron, string traduccion)> patrones;

    public static void Fijar(Idioma interfaz, Idioma subtitulos)
    {
        if (interfaz == Interfaz && subtitulos == Subtitulos) return;
        Interfaz = interfaz;
        Subtitulos = subtitulos;
        alCambiar?.Invoke();
    }

    public static string T(string texto) => T(texto, Interfaz);

    public static string F(string plantilla, params object[] datos) => string.Format(T(plantilla), datos);

    public static string T(string texto, Idioma idioma)
    {
        if (idioma == Idioma.Espanol || string.IsNullOrEmpty(texto)) return texto;
        Cargar();

        string limpio = texto.Replace("\r\n", "\n");
        string clave = limpio.Trim();
        if (clave.Length == 0) return texto;

        string resultado;
        if (exactos.TryGetValue(clave, out resultado)) return Envolver(limpio, clave, resultado);
        if (mayusculas.TryGetValue(clave.ToUpperInvariant(), out resultado))
        {
            if (clave == clave.ToUpperInvariant()) resultado = resultado.ToUpperInvariant();
            return Envolver(limpio, clave, resultado);
        }

        foreach (var (patron, traduccion) in patrones)
        {
            Match m = patron.Match(clave);
            if (!m.Success) continue;
            string salida = traduccion;
            for (int g = 1; g < m.Groups.Count; g++)
                salida = salida.Replace("{" + (g - 1) + "}", T(m.Groups[g].Value, idioma));
            return Envolver(limpio, clave, salida);
        }
        return texto;
    }

    // Conserva los espacios o saltos de línea que el texto tenía al principio y al final.
    static string Envolver(string original, string clave, string traducido)
    {
        int ini = original.IndexOf(clave, StringComparison.Ordinal);
        if (ini <= 0 && original.Length == clave.Length) return traducido;
        return original.Substring(0, Mathf.Max(ini, 0)) + traducido + original.Substring(Mathf.Max(ini, 0) + clave.Length);
    }

    // Para el Editor: vuelve a leer la tabla (por ejemplo después de editarla con el juego corriendo).
    public static void Recargar()
    {
        exactos = null;
        Cargar();
        alCambiar?.Invoke();
    }

    static void Cargar()
    {
        if (exactos != null) return;
        exactos = new Dictionary<string, string>(StringComparer.Ordinal);
        mayusculas = new Dictionary<string, string>(StringComparer.Ordinal);
        patrones = new List<(Regex, string)>();

        TextAsset tabla = Resources.Load<TextAsset>(RUTA_TABLA);
        if (tabla == null)
        {
            Debug.LogWarning("[Localizacion] No se encontró Resources/" + RUTA_TABLA + ".txt. Los textos quedan en español.");
            return;
        }

        foreach (string bruta in tabla.text.Split('\n'))
        {
            string linea = bruta.TrimEnd('\r');
            if (linea.Length == 0 || linea.StartsWith("#")) continue;
            int tab = linea.IndexOf('\t');
            if (tab <= 0) continue;
            string es = linea.Substring(0, tab).Replace("\\n", "\n").Trim();
            string en = linea.Substring(tab + 1).TrimStart('\t').Replace("\\n", "\n").Trim();
            if (es.Length == 0 || en.Length == 0) continue;

            if (es.Contains("{0}")) patrones.Add((CrearPatron(es), en));
            else
            {
                exactos[es] = en;
                mayusculas[es.ToUpperInvariant()] = en;
            }
        }
    }

    static Regex CrearPatron(string plantilla)
    {
        StringBuilder sb = new StringBuilder("^");
        int i = 0;
        while (i < plantilla.Length)
        {
            int abre = plantilla.IndexOf('{', i);
            if (abre < 0) { sb.Append(Regex.Escape(plantilla.Substring(i))); break; }
            int cierra = plantilla.IndexOf('}', abre);
            if (cierra < 0 || !int.TryParse(plantilla.Substring(abre + 1, cierra - abre - 1), out _))
            {
                sb.Append(Regex.Escape(plantilla.Substring(i, abre - i + 1)));
                i = abre + 1;
                continue;
            }
            sb.Append(Regex.Escape(plantilla.Substring(i, abre - i)));
            sb.Append("(.+?)");
            i = cierra + 1;
        }
        sb.Append("$");
        return new Regex(sb.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant);
    }
}

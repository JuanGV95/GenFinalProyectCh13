using System.Collections.Generic;
using UnityEngine;

// Aplica los ajustes de GRÁFICOS guardados: resolución y modo de pantalla.
// Lo llama Ajustes al iniciar el juego y al GUARDAR.
// En la versión web (WebGL) la resolución la decide la ventana del navegador:
// ahí no se cambia la resolución y el modo de pantalla solo activa o quita la pantalla completa.
// En el Editor no se toca la ventana, para no desarmar el Game view (se prueba en una build).
//
// (El componente que había en la escena puede quedarse: sus métodos ahora solo dejan el cambio pendiente.)
public class AjustesPantalla : MonoBehaviour
{
    public static readonly string[] Modos = { "PANTALLA COMPLETA", "SIN BORDES", "VENTANA" };
    static readonly FullScreenMode[] modosUnity =
    {
        FullScreenMode.ExclusiveFullScreen,
        FullScreenMode.FullScreenWindow,
        FullScreenMode.Windowed,
    };

    public static bool EsWeb => Application.platform == RuntimePlatform.WebGLPlayer;

    // ---------- listas para los Dropdown ----------
    static List<Vector2Int> resoluciones;

    // Resoluciones del monitor (sin repetir, de mayor a menor). Si el monitor no informa ninguna,
    // se usan 1920x1080, 1600x900 y 1280x720.
    public static List<Vector2Int> Resoluciones
    {
        get
        {
            if (resoluciones != null) return resoluciones;
            resoluciones = new List<Vector2Int>();
            foreach (Resolution r in Screen.resolutions)
            {
                Vector2Int v = new Vector2Int(r.width, r.height);
                if (v.x >= 1024 && !resoluciones.Contains(v)) resoluciones.Add(v);
            }
            if (resoluciones.Count == 0)
            {
                resoluciones.Add(new Vector2Int(1920, 1080));
                resoluciones.Add(new Vector2Int(1600, 900));
                resoluciones.Add(new Vector2Int(1280, 720));
            }
            resoluciones.Sort((a, b) => (b.x * b.y).CompareTo(a.x * a.y));
            return resoluciones;
        }
    }

    public static string[] OpcionesResolucion()
    {
        List<Vector2Int> l = Resoluciones;
        string[] o = new string[l.Count];
        for (int i = 0; i < l.Count; i++) o[i] = l[i].x + " X " + l[i].y;
        return o;
    }

    // El ajuste guarda -1 = "la del monitor": se traduce a su posición en la lista.
    public static int IndiceResolucion(float valor)
    {
        List<Vector2Int> l = Resoluciones;
        int i = Mathf.RoundToInt(valor);
        if (i >= 0 && i < l.Count) return i;
        Vector2Int actual = new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
        int j = l.IndexOf(actual);
        return j >= 0 ? j : 0;
    }

    // Resolución real del monitor (no la de la ventana del juego).
    public static Vector2Int Nativa
    {
        get
        {
            int w = Display.main != null ? Display.main.systemWidth : Screen.currentResolution.width;
            int h = Display.main != null ? Display.main.systemHeight : Screen.currentResolution.height;
            return new Vector2Int(w, h);
        }
    }

    public static bool SinBordes(float modo) => Mathf.RoundToInt(modo) == 1;

    public static float ModoActual()
    {
        switch (Screen.fullScreenMode)
        {
            case FullScreenMode.ExclusiveFullScreen: return 0f;
            case FullScreenMode.Windowed: return 2f;
            default: return 1f;
        }
    }

    // ---------- aplicar ----------
    public static void Aplicar()
    {
        if (Application.isEditor) return;
        // Si el jugador nunca tocó la pantalla, se respeta como arrancó el juego.
        if (!Ajustes.EsGuardado(Ajustes.MODO_PANTALLA) && !Ajustes.EsGuardado(Ajustes.RESOLUCION)) return;

        int modo = Mathf.Clamp(Mathf.RoundToInt(Ajustes.Guardado(Ajustes.MODO_PANTALLA)), 0, modosUnity.Length - 1);
        if (EsWeb)
        {
            Screen.fullScreen = modo != 2;
            return;
        }

        // SIN BORDES siempre usa la resolución nativa del monitor: si se escala una resolución menor,
        // Windows estira la imagen y los colores se ven lavados o raros.
        Vector2Int r = modo == 1 ? Nativa : Resoluciones[IndiceResolucion(Ajustes.Guardado(Ajustes.RESOLUCION))];
        if (Screen.width != r.x || Screen.height != r.y || Screen.fullScreenMode != modosUnity[modo])
            Screen.SetResolution(r.x, r.y, modosUnity[modo]);
    }

    // ---------- compatibilidad con la escena anterior ----------
    public void ModoPantalla(float i) => Ajustes.Fijar(Ajustes.MODO_PANTALLA, i);
    public void Resolucion(float i) => Ajustes.Fijar(Ajustes.RESOLUCION, i);
}

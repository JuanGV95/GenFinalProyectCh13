using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Hace que los menús (diseñados a 1920 x 1080) se vean completos en cualquier pantalla,
// por ejemplo en el navegador a 960 x 600, sin recortarse.
//
// Se aplica SOLO al cargar cada escena (no hay que ponerlo a mano ni tocar las escenas):
//  1. Cada Canvas en pantalla pasa a "Expand": todo el diseño de 1920 x 1080 siempre cabe.
//  2. Los paneles de menú que ocupan toda la pantalla (MainMenuPanel, SettingsPanel,
//     MissionSelectPanel, VictoryPanel...) quedan como un área fija de 1920 x 1080 centrada.
//     El fondo de cada panel (hijo llamado "Background") sí se estira hasta los bordes,
//     así que no quedan franjas vacías y nunca se corta nada.
// El HUD de juego no se toca: sus cajas ya están ancladas a las esquinas.
public static class PantallaAdaptable
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Instalar()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
            foreach (CanvasScaler escalador in raiz.GetComponentsInChildren<CanvasScaler>(true))
                Adaptar(escalador);
    }

    public static void Adaptar(CanvasScaler escalador)
    {
        Canvas canvas = escalador.GetComponent<Canvas>();
        if (canvas == null || !canvas.isRootCanvas || canvas.renderMode == RenderMode.WorldSpace) return;
        if (escalador.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) return;

        escalador.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        // El HUD de juego se queda a pantalla completa (sus cajas van ancladas a las esquinas).
        if (escalador.GetComponent<HUDJuego>() != null) return;

        Vector2 diseno = escalador.referenceResolution;
        foreach (Transform hijo in escalador.transform)
        {
            if (!(hijo is RectTransform rt)) continue;
            bool ocupaTodo = rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one;
            if (!ocupaTodo) continue;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = diseno;
            rt.anchoredPosition = Vector2.zero;
            if (rt.GetComponent<FondoAPantallaCompleta>() == null)
                rt.gameObject.AddComponent<FondoAPantallaCompleta>().Configurar(diseno);
        }
    }
}

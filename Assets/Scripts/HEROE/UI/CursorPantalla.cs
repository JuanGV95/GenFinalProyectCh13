using UnityEngine;

// En PANTALLA COMPLETA (exclusiva) el mouse queda confinado a la pantalla del juego,
// para que no se escape a otro monitor. En SIN BORDES y VENTANA queda libre.
// Cuando la cámara de Andrés lo bloquea para jugar (Locked) no se toca; cuando un menú
// lo suelta (None), aquí se vuelve a confinar si el juego está en pantalla completa.
// Se crea solo al iniciar el juego: no hay que ponerlo en ninguna escena.
// En la versión web no aplica: el navegador maneja la pantalla completa.
public class CursorPantalla : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        if (Application.isEditor || Application.platform == RuntimePlatform.WebGLPlayer) return;
        GameObject go = new GameObject("CursorPantalla");
        go.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(go);
        go.AddComponent<CursorPantalla>();
    }

    void LateUpdate()
    {
        bool exclusiva = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen;
        if (exclusiva && Cursor.lockState == CursorLockMode.None) Cursor.lockState = CursorLockMode.Confined;
        else if (!exclusiva && Cursor.lockState == CursorLockMode.Confined) Cursor.lockState = CursorLockMode.None;
    }
}

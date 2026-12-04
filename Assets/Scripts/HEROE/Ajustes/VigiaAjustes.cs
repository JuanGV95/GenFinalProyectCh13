using UnityEngine;

// Objeto invisible que crea Ajustes al iniciar el juego: avisa cuando la ventana
// pierde o recupera el foco, para SILENCIAR EN SEGUNDO PLANO. No se pone a mano.
[AddComponentMenu("")]
public class VigiaAjustes : MonoBehaviour
{
    // En el primer cuadro el mezclador ya está cargado: se vuelven a poner los volúmenes guardados.
    void Start() => Ajustes.CambioDeFoco(true);

    void OnApplicationFocus(bool foco) => Ajustes.CambioDeFoco(foco);
}

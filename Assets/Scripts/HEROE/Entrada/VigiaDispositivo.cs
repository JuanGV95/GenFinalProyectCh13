using UnityEngine;
using UnityEngine.InputSystem;

// Objeto invisible que crea DispositivoEntrada: detecta los sticks y la cruceta del mando
// (que no cuentan como "botón") y el movimiento del mouse. No se pone a mano.
[AddComponentMenu("")]
public class VigiaDispositivo : MonoBehaviour
{
    const float UMBRAL_STICK = 0.5f;
    const float UMBRAL_MOUSE = 4f; // píxeles por cuadro: evita que un temblor del mouse cambie los botones

    void Update()
    {
        Gamepad g = Gamepad.current;
        if (g != null && (g.leftStick.ReadValue().sqrMagnitude > UMBRAL_STICK * UMBRAL_STICK
                       || g.rightStick.ReadValue().sqrMagnitude > UMBRAL_STICK * UMBRAL_STICK
                       || g.dpad.ReadValue().sqrMagnitude > 0.25f))
        {
            DispositivoEntrada.Fijar(true);
            return;
        }
        Mouse m = Mouse.current;
        if (m != null && m.delta.ReadValue().sqrMagnitude > UMBRAL_MOUSE * UMBRAL_MOUSE)
            DispositivoEntrada.Fijar(false);
    }
}

using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Sabe si el jugador está usando teclado/mouse o un mando, para que las teclas dibujadas
// en la interfaz (TeclaContextual) muestren el botón correcto.
//   - Al conectar un mando: se pasa a botones de mando.
//   - Al desconectar el último mando: se vuelve a teclado.
//   - Después manda lo último que se usó: un botón o stick del mando -> mando;
//     una tecla, un clic o mover el mouse -> teclado.
// Solo escucha: no cambia controles, bindings ni el cursor (eso es de HeroControls y de la cámara).
public static class DispositivoEntrada
{
    public static bool UsandoMando { get; private set; }

    // Se dispara cada vez que cambia entre teclado y mando.
    public static event Action alCambiar;

    static IDisposable escucha;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        escucha?.Dispose();
        escucha = null;
        alCambiar = null;
        UsandoMando = false;
        InputSystem.onDeviceChange -= CambioDeDispositivo;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        UsandoMando = Gamepad.all.Count > 0;
        InputSystem.onDeviceChange += CambioDeDispositivo;
        escucha = InputSystem.onAnyButtonPress.Call(c => Fijar(c.device is Gamepad));

        GameObject go = new GameObject("[DispositivoEntrada]");
        go.hideFlags = HideFlags.HideInHierarchy;
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<VigiaDispositivo>();
    }

    static void CambioDeDispositivo(InputDevice dispositivo, InputDeviceChange cambio)
    {
        if (!(dispositivo is Gamepad)) return;
        if (cambio == InputDeviceChange.Added || cambio == InputDeviceChange.Reconnected)
            Fijar(true);
        else if (cambio == InputDeviceChange.Removed || cambio == InputDeviceChange.Disconnected)
        {
            bool quedaOtro = false;
            foreach (Gamepad g in Gamepad.all) if (g != dispositivo) quedaOtro = true;
            if (!quedaOtro) Fijar(false);
        }
    }

    internal static void Fijar(bool mando)
    {
        if (mando == UsandoMando) return;
        UsandoMando = mando;
        alCambiar?.Invoke();
    }
}

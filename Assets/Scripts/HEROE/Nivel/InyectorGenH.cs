using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Vial de Gen H: H en teclado / cruceta arriba en el mando.
// Gasta un vial (Progreso.Viales) y cura un porcentaje de la vida máxima del héroe.
// Usa HealthSystem.Heal() de Andrés tal como está: no cambia nada de sus scripts
// ni agrega acciones a HeroControls.
// HUDJuego lo agrega solo si no está en la escena, así que no hace falta ponerlo a mano.
public class InyectorGenH : MonoBehaviour
{
    [Tooltip("Parte de la vida máxima que cura un vial (0.4 = 40 %).")]
    [Range(0.05f, 1f)] [SerializeField] private float curacion = 0.4f;
    [Tooltip("Segundos mínimos entre dos inyecciones.")]
    [SerializeField] private float espera = 1f;
    [Tooltip("Vida del héroe. Vacío = se busca HeroHealth en la escena.")]
    [SerializeField] private HealthSystem salud;

    public enum Resultado { Inyectado, SinViales, VidaLlena, NoDisponible }

    // Lo escucha RadioCoordinadora para comentar. El int son los viales que quedan.
    public static event Action<Resultado, int> AlIntentar;

    private float listoEn;

    private void Update()
    {
        if (PanelPausa.EnPausa || Time.timeScale <= 0f) return;
        if (Presiono()) Inyectar();
    }

    public Resultado Inyectar()
    {
        if (Time.unscaledTime < listoEn) return Resultado.NoDisponible;
        if (salud == null) salud = FindFirstObjectByType<HeroHealth>();
        if (salud == null || !salud.IsAlive || !salud.isActiveAndEnabled) return Resultado.NoDisponible;

        Resultado r;
        if (Progreso.Viales <= 0) r = Resultado.SinViales;
        else if (salud.CurrentHealth >= salud.MaxHealth) r = Resultado.VidaLlena;
        else if (salud.Heal(salud.MaxHealth * curacion) <= 0f) r = Resultado.NoDisponible;
        else
        {
            Progreso.Viales--;
            ResultadoMision.vialesUsados++;
            listoEn = Time.unscaledTime + espera;
            Sonidos.Reproducir(Sonidos.HABILIDAD_LISTA);
            if (HUDJuego.Instancia != null) HUDJuego.Instancia.ActualizarViales();
            r = Resultado.Inyectado;
        }

        if (r == Resultado.SinViales || r == Resultado.VidaLlena)
        {
            Sonidos.Reproducir(Sonidos.BLOQUEADA);
            listoEn = Time.unscaledTime + 0.4f;
        }
        AlIntentar?.Invoke(r, Progreso.Viales);
        return r;
    }

    private static bool Presiono()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.dpad.up.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.H);
#endif
    }

    [ContextMenu("Prueba/Inyectar")] private void Prueba() => Inyectar();
}

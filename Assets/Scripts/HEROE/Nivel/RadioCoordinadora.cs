using UnityEngine;

// Comentarios automáticos de la Coordinadora durante la misión.
// Solo escucha eventos (rehenes, alertas de las salas de Richard, vida del héroe, viales):
// no cambia ningún script de los compañeros. Los textos se editan en el Inspector
// y se traducen con la tabla de idioma (Resources/HEROE/Idioma.txt).
// HUDJuego lo agrega solo si no está en la escena.
// Para mensajes en un lugar concreto del nivel, usar MensajeRadio (GameObject > H-EROE > Mensaje de radio).
public class RadioCoordinadora : MonoBehaviour
{
    [Header("Inicio")]
    [SerializeField] private float segundosAntesDelInicio = 1.5f;
    [TextArea] [SerializeField] private string inicio = "Agente, entra, saca a los científicos y no rompas nada que no puedas pagar.";

    [Header("Rehenes")]
    [TextArea] [SerializeField] private string primerRehen = "Uno fuera. Sigue así y quizá cobres completo.";
    [TextArea] [SerializeField] private string faltaUno = "Queda uno. No lo arruines ahora.";

    [Header("Alertas (se elige una al azar)")]
    [SerializeField] private float esperaEntreAlertas = 20f;
    [TextArea] [SerializeField] private string[] alertas =
    {
        "Te vieron. Ahora sí, cuidado con la mercancía.",
        "Alarma activada. El seguro no cubre tu torpeza.",
    };

    [Header("Salud y Gen H")]
    [Range(0.05f, 0.9f)] [SerializeField] private float saludBajaPorcentaje = 0.3f;
    [TextArea] [SerializeField] private string saludBaja = "Tu salud está en rojo. Usa un vial de Gen H.";
    [TextArea] [SerializeField] private string vialUsado = "Gen H aplicado. Va por cuenta de tu sueldo.";
    [TextArea] [SerializeField] private string ultimoVial = "Ese era tu último vial de Gen H.";
    [TextArea] [SerializeField] private string sinViales = "No te quedan viales. Aguanta como puedas.";
    [TextArea] [SerializeField] private string vidaLlena = "Estás entero. El Gen H no se desperdicia.";

    private ZonaPatrulla[] zonas;
    private HealthSystem salud;
    private bool avisoSaludBaja;
    private float proximaAlerta;
    private float proximoQueja;

    private void OnEnable()
    {
        HUDJuego.AlRescatarRehen += AlRescatar;
        InyectorGenH.AlIntentar += AlIntentarVial;
    }

    private void OnDisable()
    {
        HUDJuego.AlRescatarRehen -= AlRescatar;
        InyectorGenH.AlIntentar -= AlIntentarVial;
        if (zonas != null) foreach (ZonaPatrulla z in zonas) if (z != null) z.AlPrimeraAlerta -= AlAlertar;
        if (salud != null) salud.OnHealthChanged -= AlCambiarSalud;
    }

    private void Start()
    {
        zonas = FindObjectsByType<ZonaPatrulla>(FindObjectsSortMode.None);
        foreach (ZonaPatrulla z in zonas) z.AlPrimeraAlerta += AlAlertar;

        salud = FindFirstObjectByType<HeroHealth>();
        if (salud != null) salud.OnHealthChanged += AlCambiarSalud;

        if (!string.IsNullOrEmpty(inicio)) Invoke(nameof(DecirInicio), segundosAntesDelInicio);
    }

    private void DecirInicio() => Decir(inicio);

    private static void Decir(string texto)
    {
        if (!string.IsNullOrEmpty(texto) && HUDJuego.Instancia != null) HUDJuego.Instancia.Radio(texto);
    }

    private void AlRescatar(int rescatados, int totales)
    {
        if (totales <= 1 || rescatados >= totales) return; // al rescatar al último se gana y cambia la escena
        if (rescatados == 1) Decir(primerRehen);
        else if (rescatados == totales - 1) Decir(faltaUno);
    }

    private void AlAlertar()
    {
        if (alertas == null || alertas.Length == 0 || Time.time < proximaAlerta) return;
        proximaAlerta = Time.time + esperaEntreAlertas;
        Decir(alertas[Random.Range(0, alertas.Length)]);
    }

    private void AlCambiarSalud(float actual, float maximo)
    {
        if (maximo <= 0f || actual <= 0f) return;
        float p = actual / maximo;
        if (!avisoSaludBaja && p <= saludBajaPorcentaje)
        {
            avisoSaludBaja = true;
            Decir(Progreso.Viales > 0 ? saludBaja : sinViales);
        }
        else if (avisoSaludBaja && p >= saludBajaPorcentaje * 2f) avisoSaludBaja = false;
    }

    private void AlIntentarVial(InyectorGenH.Resultado r, int quedan)
    {
        switch (r)
        {
            case InyectorGenH.Resultado.Inyectado:
                Decir(quedan == 0 ? ultimoVial : vialUsado);
                break;
            case InyectorGenH.Resultado.SinViales:
            case InyectorGenH.Resultado.VidaLlena:
                if (Time.time < proximoQueja) return;
                proximoQueja = Time.time + 8f;
                Decir(r == InyectorGenH.Resultado.SinViales ? sinViales : vidaLlena);
                break;
        }
    }
}

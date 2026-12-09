using UnityEngine;

// Punto de entrada único del HUD durante la misión.
// Los demás scripts (jugador, enemigos, rehenes) solo llaman a HUDJuego.Instancia;
// no necesitan saber en qué caja ni en qué lugar de la pantalla está cada cosa.
// Las cajas se pueden mover, reorganizar o quitar: si una falta, su parte simplemente no se muestra.
//
// Ejemplos:
//   HUDJuego.Instancia.MostrarSalud(vida, vidaMaxima);
//   HUDJuego.Instancia.RescatarRehen();
//   HUDJuego.Instancia.SumarDanos(50);
//   if (HUDJuego.Instancia.UsarHabilidad(2)) { /* activar tiempo bala */ }
//   HUDJuego.Instancia.Radio("Ese ciborg tiene seguro. Tú no.");
//   HUDJuego.Instancia.ActualizarViales();   // después de cambiar Progreso.Viales
public class HUDJuego : MonoBehaviour
{
    public static HUDJuego Instancia { get; private set; }

    [Header("Cajas (todas opcionales)")]
    [SerializeField] private CajaAgente agente;
    [SerializeField] private CajaObjetivo objetivo;
    [SerializeField] private CajaMarcador marcador;
    [SerializeField] private CajaRadio radio;
    [Tooltip("En orden: 0 = Ataque, 1 = Dash, 2 = Tiempo bala...")]
    [SerializeField] private CajaHabilidad[] habilidades;
    [Tooltip("Aviso de interacción: [E] LIBERAR REHÉN.")]
    [SerializeField] private CajaAviso aviso;

    [Header("Héroe")]
    [Tooltip("Vida del héroe (HeroHealth). Vacío = se busca solo en la escena.")]
    [SerializeField] private HealthSystem saludHeroe;
    [Tooltip("Segundos entre la muerte del héroe y la pantalla de Derrota.")]
    [SerializeField] private float segundosAntesDeDerrota = 1.5f;

    [Header("Misión")]
    [TextArea] [SerializeField] private string textoObjetivo = "Rescata a los científicos del laboratorio";
    [Tooltip("Ganar automáticamente al rescatar a todos los rehenes.")]
    [SerializeField] private bool ganarAlRescatarTodos = true;
    [Tooltip("Ajustar las casillas de rehenes a los Rehen que haya en la escena.")]
    [SerializeField] private bool contarRehenesDeLaEscena = true;

    private object duenoAviso;
    private bool terminada;

    // Lo escucha RadioCoordinadora: (rescatados, totales).
    public static event System.Action<int, int> AlRescatarRehen;

    private void Awake()
    {
        Instancia = this;
        // Vial de Gen H (H / cruceta arriba) y comentarios de la Coordinadora.
        if (FindFirstObjectByType<InyectorGenH>() == null) gameObject.AddComponent<InyectorGenH>();
        if (FindFirstObjectByType<RadioCoordinadora>() == null) gameObject.AddComponent<RadioCoordinadora>();
    }

    // Salas de Richard (ZonaPatrulla): solo se escucha su evento, no se cambia nada.
    private ZonaPatrulla[] zonas;

    private void AlertaEnSala() => Sonidos.Reproducir(Sonidos.ALERTA);

    private void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
        if (zonas != null) foreach (ZonaPatrulla z in zonas) if (z != null) z.AlPrimeraAlerta -= AlertaEnSala;
        if (saludHeroe != null)
        {
            saludHeroe.OnHealthChanged -= MostrarSalud;
            saludHeroe.OnDeath -= AlMorirHeroe;
        }
    }

    private void Start()
    {
        zonas = FindObjectsByType<ZonaPatrulla>(FindObjectsSortMode.None);
        foreach (ZonaPatrulla z in zonas) z.AlPrimeraAlerta += AlertaEnSala;

        // Vida del héroe -> barra de salud; muerte -> Derrota.
        if (saludHeroe == null) saludHeroe = FindFirstObjectByType<HeroHealth>();
        if (saludHeroe != null)
        {
            saludHeroe.OnHealthChanged += MostrarSalud;
            saludHeroe.OnDeath += AlMorirHeroe;
            MostrarSalud(saludHeroe.CurrentHealth, saludHeroe.MaxHealth);
        }

        if (objetivo != null)
        {
            if (contarRehenesDeLaEscena)
            {
                int enEscena = FindObjectsByType<Rehen>(FindObjectsSortMode.None).Length;
                if (enEscena > 0) objetivo.DefinirTotalRehenes(enEscena);
            }
            objetivo.MostrarObjetivo(textoObjetivo);
            ResultadoMision.rehenesTotales = objetivo.RehenesTotales;
            objetivo.MostrarRehenes(ResultadoMision.rehenesRescatados);
        }
        if (marcador != null) marcador.MostrarDanos(ResultadoMision.danos);
        ActualizarHabilidades();
    }

    // ---------- Agente ----------

    public void MostrarSalud(float actual, float maximo)
    {
        if (agente != null) agente.MostrarSalud(actual, maximo);
    }

    // ---------- Objetivo ----------

    public void MostrarObjetivo(string texto)
    {
        if (objetivo != null) objetivo.MostrarObjetivo(texto);
    }

    public void RescatarRehen()
    {
        Sonidos.Reproducir(Sonidos.RESCATADO);
        ResultadoMision.rehenesRescatados++;
        if (objetivo != null) objetivo.MostrarRehenes(ResultadoMision.rehenesRescatados);
        AlRescatarRehen?.Invoke(ResultadoMision.rehenesRescatados, ResultadoMision.rehenesTotales);

        if (ganarAlRescatarTodos && ResultadoMision.rehenesTotales > 0 &&
            ResultadoMision.rehenesRescatados >= ResultadoMision.rehenesTotales)
        {
            TerminarMision(true);
        }
    }

    public void CiborgDesactivado()
    {
        ResultadoMision.ciborgsDesactivados++;
    }

    // ---------- Marcador ----------

    public void SumarDanos(int dinero)
    {
        ResultadoMision.danos += dinero;
        if (marcador != null) marcador.MostrarDanos(ResultadoMision.danos);
    }

    // ---------- Habilidades y viales ----------

    // Devuelve true si la habilidad se pudo usar (estaba lista y había viales).
    public bool UsarHabilidad(int indice)
    {
        if (habilidades == null || indice < 0 || indice >= habilidades.Length || habilidades[indice] == null) return true;

        CajaHabilidad h = habilidades[indice];
        if (!h.Lista || Progreso.Viales < h.CostoViales) { Sonidos.Reproducir(Sonidos.HABILIDAD_RECARGANDO); return false; }

        h.Usar();
        if (h.CostoViales > 0)
        {
            Progreso.Viales -= h.CostoViales;
            ResultadoMision.vialesUsados += h.CostoViales;
            ActualizarViales();
        }
        return true;
    }

    // Casillas de viales y bloqueo de habilidades según los viales que quedan.
    public void ActualizarViales()
    {
        if (agente != null) agente.MostrarViales(Progreso.Viales);
        ActualizarHabilidades();
    }

    private void ActualizarHabilidades()
    {
        if (habilidades == null) return;
        foreach (CajaHabilidad h in habilidades)
        {
            if (h != null) h.Bloquear(Progreso.Viales < h.CostoViales);
        }
    }

    // ---------- Aviso de interacción ----------

    // "dueno" es quien pide el aviso (por ejemplo un Rehen): solo él lo puede ocultar.
    public void MostrarAviso(object dueno, string tecla, string texto)
    {
        if (duenoAviso == null) Sonidos.Reproducir(Sonidos.AVISO);
        duenoAviso = dueno;
        if (aviso != null) aviso.Mostrar(tecla, texto);
    }

    public void OcultarAviso(object dueno)
    {
        if (duenoAviso != dueno) return;
        duenoAviso = null;
        if (aviso != null) aviso.Ocultar();
    }

    // ---------- Radio ----------

    public void Radio(string texto)
    {
        if (radio != null) radio.Decir(texto);
    }

    public void Radio(string remitente, string texto)
    {
        if (radio != null) radio.Decir(remitente, texto);
    }

    // ---------- Fin ----------

    public void TerminarMision(bool gano)
    {
        if (terminada) return;
        terminada = true;
        if (marcador != null) marcador.Detener();
        ResultadoMision.TerminarMision(gano);
    }

    private void AlMorirHeroe(DamageInfo info)
    {
        if (marcador != null) marcador.Detener();
        StartCoroutine(DerrotaConEspera());
    }

    private System.Collections.IEnumerator DerrotaConEspera()
    {
        yield return new WaitForSeconds(segundosAntesDeDerrota);
        TerminarMision(false);
    }

    // ---------- Pruebas desde el Inspector (clic derecho sobre el componente) ----------

    [ContextMenu("Prueba/Rescatar rehén")] private void PruebaRehen() => RescatarRehen();
    [ContextMenu("Prueba/Recibir 14 de daño")] private void PruebaDano() { pruebaVida = Mathf.Max(0, pruebaVida - 14); MostrarSalud(pruebaVida, 100); }
    [ContextMenu("Prueba/Sumar 120 de daños")] private void PruebaDanos() => SumarDanos(120);
    [ContextMenu("Prueba/Usar ataque")] private void PruebaAtaque() => UsarHabilidad(0);
    [ContextMenu("Prueba/Usar dash")] private void PruebaDash() => UsarHabilidad(1);
    [ContextMenu("Prueba/Usar tiempo bala")] private void PruebaTiempoBala() => UsarHabilidad(2);
    [ContextMenu("Prueba/Mensaje de radio")] private void PruebaRadio() => Radio("Ese ciborg tiene seguro. Tú no. Cuidado con la mercancía.");
    [ContextMenu("Prueba/Restaurar viales")] private void PruebaViales() { Progreso.Viales = Progreso.VialesMaximos; ActualizarViales(); }
    private float pruebaVida = 100f;
}

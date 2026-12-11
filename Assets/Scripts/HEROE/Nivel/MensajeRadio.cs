using UnityEngine;

// Zona invisible del nivel: cuando el héroe entra, la Coordinadora dice un mensaje por radio.
// Crear con GameObject > H-EROE > Mensaje de radio, mover a donde se quiera y escribir el texto.
// Los textos se escriben en español; la tabla de idioma los traduce (agregar la línea en Idioma.txt).
[RequireComponent(typeof(Collider))]
public class MensajeRadio : MonoBehaviour
{
    [TextArea(2, 4)] [SerializeField] private string mensaje = "Escribe aquí lo que dice la Coordinadora.";
    [SerializeField] private string remitente = "COORDINADORA";
    [SerializeField] private bool soloUnaVez = true;
    [Tooltip("Segundos de espera después de entrar en la zona.")]
    [SerializeField] private float retraso = 0f;

    private bool dicho;

    private void Reset()
    {
        Collider c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (dicho && soloUnaVez) return;
        if (!EsHeroe(otro)) return;
        dicho = true;
        if (retraso > 0f) Invoke(nameof(Decir), retraso); else Decir();
    }

    private void Decir()
    {
        if (HUDJuego.Instancia != null) HUDJuego.Instancia.Radio(remitente, mensaje);
    }

    private static bool EsHeroe(Collider c)
    {
        if (c.GetComponentInParent<HeroController>() != null) return true;
        if (c.CompareTag("Player")) return true;
        return c.attachedRigidbody != null && c.attachedRigidbody.CompareTag("Player");
    }

    private void OnDrawGizmos()
    {
        BoxCollider b = GetComponent<BoxCollider>();
        if (b == null) return;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = dicho ? new Color(0.53f, 0.6f, 0.67f, 0.15f) : new Color(0.76f, 0.23f, 0.22f, 0.2f);
        Gizmos.DrawCube(b.center, b.size);
        Gizmos.color = new Color(0.76f, 0.23f, 0.22f, 0.9f);
        Gizmos.DrawWireCube(b.center, b.size);
    }
}

using TMPro;
using UnityEngine;

// Caja del objetivo: texto de la misión y fila de rehenes.
public class CajaObjetivo : MonoBehaviour
{
    [SerializeField] private TMP_Text descripcion;
    [SerializeField] private FilaCasillas rehenes;

    public int RehenesTotales => rehenes != null ? rehenes.Total : 0;
    public int RehenesRescatados => rehenes != null ? rehenes.Llenas : 0;

    public void MostrarObjetivo(string texto) { if (descripcion != null) descripcion.text = texto; }
    public void MostrarRehenes(int rescatados) { if (rehenes != null) rehenes.Mostrar(rescatados); }
    public void DefinirTotalRehenes(int total) { if (rehenes != null) rehenes.DefinirTotal(total); }
}

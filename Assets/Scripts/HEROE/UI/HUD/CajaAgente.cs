using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Caja del agente: retrato, nombre, alias, salud y viales de Gen H.
// Todos los campos son opcionales: si un elemento no existe en tu diseño, déjalo vacío.
public class CajaAgente : MonoBehaviour
{
    [SerializeField] private Image retrato;
    [SerializeField] private TMP_Text nombre;
    [SerializeField] private TMP_Text alias;
    [SerializeField] private BarraValor salud;
    [SerializeField] private FilaCasillas viales;

    private void Start()
    {
        if (nombre != null) nombre.text = ResultadoMision.agente;
        if (alias != null) alias.text = ResultadoMision.alias;
        MostrarViales(Progreso.Viales);
    }

    public void MostrarRetrato(Sprite sprite) { if (retrato != null && sprite != null) retrato.sprite = sprite; }
    public void MostrarSalud(float actual, float maximo) { if (salud != null) salud.Mostrar(actual, maximo); }
    public void MostrarViales(int cantidad) { if (viales != null) viales.Mostrar(cantidad); }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Fila de casillas que se llenan de izquierda a derecha (rehenes, viales, cargas...).
// Toma como casillas las Images hijas del objeto "contenedor" (o de este objeto),
// así que para cambiar el total solo se agregan o quitan Images en la jerarquía.
public class FilaCasillas : MonoBehaviour
{
    [Tooltip("Objeto que tiene las casillas como hijos. Vacío = este mismo objeto.")]
    [SerializeField] private Transform contenedor;

    [Header("Sprites")]
    [SerializeField] private Sprite spriteVacia;
    [SerializeField] private Sprite spriteLlena;

    [Header("Texto opcional (ej. 2/5)")]
    [SerializeField] private TMP_Text valor;

    private Image[] casillas;
    private int llenas;

    public int Total { get { Buscar(); return casillas.Length; } }
    public int Llenas => llenas;

    private void Awake()
    {
        Buscar();
        Mostrar(llenas);
    }

    private void Buscar()
    {
        if (casillas != null) return;
        Transform raiz = contenedor != null ? contenedor : transform;
        var lista = new System.Collections.Generic.List<Image>();
        for (int i = 0; i < raiz.childCount; i++)
        {
            Image img = raiz.GetChild(i).GetComponent<Image>();
            if (img != null) lista.Add(img);
        }
        casillas = lista.ToArray();
    }

    public void Mostrar(int cantidad)
    {
        Buscar();
        llenas = Mathf.Clamp(cantidad, 0, casillas.Length);
        for (int i = 0; i < casillas.Length; i++)
        {
            casillas[i].sprite = i < llenas ? spriteLlena : spriteVacia;
        }
        if (valor != null) valor.text = $"{llenas}/{casillas.Length}";
    }

    // Ajusta cuántas casillas se ven (por ejemplo, según los rehenes que haya en la escena).
    // Si faltan, copia la última; si sobran, las oculta.
    public void DefinirTotal(int total)
    {
        if (total < 1) return;
        Transform raiz = contenedor != null ? contenedor : transform;
        var todas = new System.Collections.Generic.List<Image>();
        for (int i = 0; i < raiz.childCount; i++)
        {
            Image img = raiz.GetChild(i).GetComponent<Image>();
            if (img != null) todas.Add(img);
        }
        if (todas.Count == 0) return;
        while (todas.Count < total)
        {
            Image copia = Instantiate(todas[todas.Count - 1], raiz);
            copia.name = "Casilla" + (todas.Count + 1);
            todas.Add(copia);
        }
        for (int i = 0; i < todas.Count; i++) todas[i].gameObject.SetActive(i < total);
        casillas = todas.GetRange(0, total).ToArray();
        Mostrar(llenas);
    }

    public void Sumar(int cantidad = 1) => Mostrar(llenas + cantidad);
    public void Restar(int cantidad = 1) => Mostrar(llenas - cantidad);
}

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Muestra en una barra superior los datos guardados del jugador (Progreso):
// fondos, reputación y viales de Gen H.
//
// Se agrega SOLA a todo objeto llamado "BarraSuperior" en cada escena que se carga
// (menú principal, selección de misión, victoria, derrota...), así que no hay que ponerla a mano.
// Busca dentro de la barra los hijos FondosValor, RepValor, GenHValor y Vial1..Vial3.
public class BarraProgreso : MonoBehaviour
{
    [SerializeField] TMP_Text fondos;
    [SerializeField] TMP_Text reputacion;
    [SerializeField] TMP_Text viales;
    [SerializeField] Image[] vialesImagenes;
    [Tooltip("Color de un vial gastado (el lleno usa el color original de la imagen).")]
    [SerializeField] Color vialVacio = new Color(1f, 1f, 1f, 0.18f);

    Color[] coloresLlenos;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Instalar()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
            foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == "BarraSuperior" && t.GetComponent<BarraProgreso>() == null)
                    t.gameObject.AddComponent<BarraProgreso>();
    }

    void Awake()
    {
        if (fondos == null) fondos = Buscar<TMP_Text>("FondosValor");
        if (reputacion == null) reputacion = Buscar<TMP_Text>("RepValor");
        if (viales == null) viales = Buscar<TMP_Text>("GenHValor");
        if (vialesImagenes == null || vialesImagenes.Length == 0)
        {
            var lista = new System.Collections.Generic.List<Image>();
            for (int i = 1; i <= Progreso.VialesMaximos; i++)
            {
                Image img = Buscar<Image>("Vial" + i);
                if (img != null) lista.Add(img);
            }
            vialesImagenes = lista.ToArray();
        }
        coloresLlenos = new Color[vialesImagenes.Length];
        for (int i = 0; i < vialesImagenes.Length; i++) coloresLlenos[i] = vialesImagenes[i].color;
    }

    void OnEnable() => Refrescar();

    public void Refrescar()
    {
        if (fondos != null) fondos.text = "$" + Progreso.Fondos.ToString("N0").Replace(",", ".");
        if (reputacion != null) reputacion.text = Progreso.Reputacion.ToString("000");
        int v = Progreso.Viales;
        if (viales != null) viales.text = $"{v}/{Progreso.VialesMaximos}";
        if (vialesImagenes != null && coloresLlenos != null)
            for (int i = 0; i < vialesImagenes.Length; i++)
                if (vialesImagenes[i] != null) vialesImagenes[i].color = i < v ? coloresLlenos[i] : vialVacio;
    }

    T Buscar<T>(string nombre) where T : Component
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            if (t.name == nombre) return t.GetComponent<T>();
        return null;
    }
}

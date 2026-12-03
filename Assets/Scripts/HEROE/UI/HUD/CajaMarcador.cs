using TMPro;
using UnityEngine;

// Caja de tiempo y daños. El cronómetro usa el tiempo del juego, así que se detiene en pausa.
public class CajaMarcador : MonoBehaviour
{
    [SerializeField] private TMP_Text tiempo;
    [SerializeField] private TMP_Text danos;

    [Tooltip("Si es mayor que 0, el reloj cuenta hacia atrás desde estos segundos.")]
    [SerializeField] private float limiteSegundos;

    [SerializeField] private bool corriendo = true;

    private float segundos;

    public float Segundos => segundos;
    public bool SeAcaboElTiempo => limiteSegundos > 0f && segundos >= limiteSegundos;

    private void Start()
    {
        MostrarDanos(0);
        MostrarTiempo();
    }

    private void Update()
    {
        if (!corriendo) return;
        segundos += Time.deltaTime;
        MostrarTiempo();
    }

    public void Detener() => corriendo = false;
    public void Reanudar() => corriendo = true;

    public void MostrarDanos(int dinero)
    {
        if (danos != null) danos.text = dinero > 0 ? $"-${dinero}" : "$0";
    }

    private void MostrarTiempo()
    {
        if (tiempo == null) return;
        float t = limiteSegundos > 0f ? Mathf.Max(0f, limiteSegundos - segundos) : segundos;
        int total = Mathf.FloorToInt(t);
        tiempo.text = $"{total / 60:00}:{total % 60:00}";
    }
}

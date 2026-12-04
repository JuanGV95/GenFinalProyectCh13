using TMPro;
using UnityEngine;

// Texto "-$75" de ObjetoMultable: mira a la cámara, sube y se desvanece. No se pone a mano.
[AddComponentMenu("")]
public class MultaFlotante : MonoBehaviour
{
    const float DURACION = 1.4f;
    TextMeshPro texto;
    float t;

    void Awake() => texto = GetComponent<TextMeshPro>();

    void LateUpdate()
    {
        t += Time.deltaTime;
        transform.position += Vector3.up * (0.8f * Time.deltaTime);
        Camera cam = Camera.main;
        if (cam != null) transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);
        if (texto != null) { Color c = texto.color; c.a = 1f - Mathf.Clamp01((t - 0.6f) / (DURACION - 0.6f)); texto.color = c; }
        if (t >= DURACION) Destroy(gameObject);
    }
}

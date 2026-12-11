using UnityEngine;
using UnityEngine.EventSystems;

// Va en cada control de una fila: convierte izquierda/derecha en "cambiar valor".
[AddComponentMenu("")]
public class AjusteLateral : MonoBehaviour, IMoveHandler
{
    [HideInInspector] public ControlAjuste fila;

    public void OnMove(AxisEventData datos)
    {
        if (fila == null || fila.TipoControl == ControlAjuste.Tipo.Deslizador) return;
        if (datos.moveDir == MoveDirection.Left) { fila.Ajustar(-1); datos.Use(); }
        else if (datos.moveDir == MoveDirection.Right) { fila.Ajustar(1); datos.Use(); }
    }
}

using UnityEditor;
using UnityEngine;

// Menú para revisar y reiniciar el progreso guardado mientras se prueba el juego.
public static class HerramientasProgreso
{
    [MenuItem("H-EROE/Progreso/Mostrar en la consola")]
    static void Mostrar()
    {
        Debug.Log($"[H-EROE] Fondos: ${Progreso.Fondos}  /  Reputación: {Progreso.Reputacion}  /  Viales: {Progreso.Viales}/{Progreso.VialesMaximos}  /  " +
                  $"Laboratorios Alfa: mejor {Progreso.MejorCalificacion("laboratorios-alfa")}, corridas {Progreso.Corridas("laboratorios-alfa")}");
    }

    [MenuItem("H-EROE/Progreso/Reiniciar (fondos, reputación y viales)")]
    static void Reiniciar()
    {
        if (!EditorUtility.DisplayDialog("Reiniciar progreso",
                "Vuelve a $1.240, reputación 0 y 3 viales. Las calificaciones por misión se conservan.", "Reiniciar", "Cancelar"))
            return;
        Progreso.Reiniciar();
        Mostrar();
    }

    [MenuItem("H-EROE/Progreso/Sumar 100 de reputación (prueba)")]
    static void SumarReputacion()
    {
        Progreso.Reputacion += 100;
        Mostrar();
    }
}

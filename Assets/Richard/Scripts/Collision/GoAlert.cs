using UnityEngine;

public class GoAlert : MonoBehaviour
{
    private bool isAlerted = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isAlerted = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isAlerted = false;
        }
    }
        

    public bool IsAlerted()
    {
        return isAlerted;
    }
}

using UnityEngine;

public class EnergyBallsManager : MonoBehaviour
{
    Rigidbody rb;
    private GameObject player;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player");
    }
   
    void FixedUpdate()
    {
        Vector3 direction = (player.transform.position - transform.position).normalized;
        rb.AddForce(direction * 2f, ForceMode.Impulse);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Player hit by energy ball");   
        }
            
    }

}

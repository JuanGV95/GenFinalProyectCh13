using UnityEngine;

public class EnergyBallsManager : MonoBehaviour
{
    Rigidbody rb;
    private GameObject player;
     Vector3 direction;
    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Start()
    {
         direction = (player.transform.position - transform.position).normalized;
        
     }
    void FixedUpdate()
    {
        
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

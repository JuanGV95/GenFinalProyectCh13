using System.Collections;
using UnityEngine;

public class MiniBossManager : MonoBehaviour, IBehaviors, IProperties
{
    public int life { get; set; }
    public float radioAtack { get ; set ; }
    public int damage { get ; set ; }
    public Vector3 position { get ; set ; }
    private SphereCollider collider;

    private GoAlert goAlert;

    private Coroutine StartingDetecting;

    private GameObject player;


    void Awake() //Instantiate the properties of the MiniBoss when the game starts
    {
        life = 100;
        radioAtack = 10f;
        damage = 20;
        position = transform.position;
        collider = gameObject.GetComponentInChildren<SphereCollider>();
        goAlert = gameObject.GetComponentInChildren<GoAlert>();
        player = GameObject.FindGameObjectWithTag("Player");

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartingDetecting = StartCoroutine(DetectingTime());// Start the coroutine to check for player detection
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void StartAttack(bool alert)
    {
        
    }

    public void StartDetecting()//Function to check if the player is detected by the MiniBoss
    {
    
        collider.radius = radioAtack;
        if (goAlert.IsAlerted())
        {
            Debug.Log("Player detected");
            StartAttack(true);
        }
        else
        {
            Debug.Log("Player not detected");
            StartAttack(false);
        }
       
    }

    public void StartGettingDamage()
    {
        
    }

    public void StartMoving()
    {
        
    }

    IEnumerator DetectingTime()   //Coroutine to check for player detection every 0.2 seconds
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);
         while (true)
        {
            yield return wait;
            StartDetecting();
        }   
        
    
    }
}

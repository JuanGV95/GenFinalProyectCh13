using System.Collections;
using UnityEngine;

public class MiniBossManager : MonoBehaviour, IBehaviors, IProperties,IDamageable
{
    public int life { get; set; }
    public float radioAtack { get ; set ; }
    public int damage { get ; set ; }
    public Vector3 position { get ; set ; }

    //private float radioSpecialAttack ;
    private SphereCollider collider;

    private GoAlert goAlert;

    private Coroutine StartingDetecting;

    private GameObject player;
    private Rigidbody rigidbody;

    

    private Animator animator;

    public ParticleSystem deathEffect;
    public ParticleSystem WaitingEffect;

    private HealthSystem healthSystem;// need to implement

    public GameObject energeticAttack; // energetic balls

    private GameObject firePoint2; // Transform of the fire point

    private GameObject firePoint1;

    private Coroutine energeticAttackCoroutine;

    private GameObject visualEffectPoint;

    public bool IsAlive => life > 0;// Property to check if the MiniBoss is alive


    void Awake() //Instantiate the properties of the MiniBoss when the game starts
    {
        life = 500;
        radioAtack = 8f;
        //radioSpecialAttack = 4f;
        damage = 20;
        position = transform.position;
        collider = gameObject.GetComponentInChildren<SphereCollider>();
        goAlert = gameObject.GetComponentInChildren<GoAlert>();
        player = GameObject.FindGameObjectWithTag("Player");
        rigidbody = gameObject.GetComponent<Rigidbody>();// Get the Rigidbody component of the MiniBoss
        animator = gameObject.GetComponent<Animator>();// Get the Animator component of the MiniBoss
        healthSystem = player.GetComponentInChildren<HealthSystem>();// Get the HealthSystem component of the player
        firePoint2 = GameObject.Find("FirePoint2"); // Find the FirePoint2 child object of the MiniBoss
        firePoint1 = GameObject.Find("FirePoint1"); // Find the FirePoint1 child object of the MiniBoss
        visualEffectPoint = GameObject.Find("VisualEffectPoint"); // Find the VisualEffectPoint child object of the MiniBoss
        Debug.Log("MiniBoss IsAlive: " + IsAlive);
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
        if (alert)
        {
           
            animator.SetBool("Attack", true);
            if (energeticAttackCoroutine == null)
        {
            energeticAttackCoroutine = StartCoroutine(EnergeticAttackSequence());
        }
            //instantiateEnergeticAttack(); // Call the function to instantiate the energetic attack prefab
        }
        else
        {
            //Debug.Log("MiniBoss is not attacking the player");
            //laser.enabled = false;
            animator.SetBool("Attack", false);
             if (energeticAttackCoroutine != null)
        {
            StopCoroutine(energeticAttackCoroutine);
            energeticAttackCoroutine = null;
        }
        }
    }

    public void StartDetecting()//Function to check if the player is detected by the MiniBoss
    {
    
        collider.radius = radioAtack;
        if (goAlert.IsAlerted())
        {
            StartMoving();
            StartAttack(true);
            
        }
        else
        {
            StartAttack(false);
            
            
        }
       
    }

    public void StartGettingDamage()
    {
        //life -= 20; // Decrease the life of the MiniBoss by 5 when it gets damaged
             
        Debug.Log("MiniBoss is getting damage. Current life: " + life);
        if(life <= 0)
        {
            
            Debug.Log("MiniBoss is dead");
            animator.SetBool("Death", true);
            animator.SetBool("Attack", false);
            animator.SetBool("FinalAttack", false);
            StopCoroutine(StartingDetecting); // Stop the coroutine to check for player detection
            StopCoroutine(energeticAttackCoroutine); // Stop the coroutine to instantiate the energetic attack prefab
            Instantiate(deathEffect, transform.position, transform.rotation);
            Destroy(gameObject, 2f); // Destroy the MiniBoss after 2 seconds
         }
            
        

         
    }

    public void StartMoving()
    {
        if(goAlert.IsAlerted())
        {
            Quaternion rotation = Quaternion.LookRotation(player.transform.position - gameObject.transform.position); // Rotate the MiniBoss to face the player
            rigidbody.rotation = rotation * Quaternion.Euler(0, 90, 0);// Rotate the MiniBoss to face the player 
            
        }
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
    

    private void instantiateEnergeticAttack()
    {
        /*GameObject energeticAttackInstance = Instantiate(energeticAttack, firePoint2.transform.position, firePoint2.transform.rotation); // Instantiate the energetic attack prefab at the fire point position and rotation
        GameObject energeticAttackInstance2 = Instantiate(energeticAttack, firePoint1.transform.position, firePoint1.transform.rotation); // Instantiate the energetic attack prefab at the fire point position and rotation
        Destroy(energeticAttackInstance, 1f); // Destroy the energetic attack prefab after 2 seconds
        Destroy(energeticAttackInstance2, 1f); // Destroy the energetic attack prefab after 2 seconds
        CombatTarget propio = GetComponent<CombatTarget>();*/
        CombatTarget propio = GetComponent<CombatTarget>();
        GameObject bola2 = Instantiate(energeticAttack, firePoint2.transform.position, firePoint2.transform.rotation);
        GameObject bola1 = Instantiate(energeticAttack, firePoint1.transform.position, firePoint1.transform.rotation);

        foreach (GameObject bola in new[] { bola1, bola2 })
        {
            BolaEnergiaDano d = bola.GetComponent<BolaEnergiaDano>();
            if (d != null) d.origen = propio;
            Destroy(bola, 1f);
        }
        
    
    }
   


   private IEnumerator EnergeticAttackSequence()
{
    while (true)
    {
        
        for (int i = 0; i < 5; i++)
        {
            instantiateEnergeticAttack();

            yield return new WaitForSeconds(0.2f);
        }
        Instantiate(WaitingEffect, visualEffectPoint.transform.position, visualEffectPoint.transform.rotation*Quaternion.Euler(0,90,0));
        yield return new WaitForSeconds(3f);
    }
}

    public bool TakeDamage(DamageInfo damageInfo)
    {
        Debug.Log("TAKEDAMAGE FUE LLAMADO");
        if (!IsAlive || damageInfo.Amount <= 0)
        return false;

        life = Mathf.Max(0, life - Mathf.CeilToInt(damageInfo.Amount));

        Debug.Log("MiniBoss recibió daño. Vida actual: " + life);

        if (!IsAlive)
        {
            StartGettingDamage();
        }

        return true;
    }
}

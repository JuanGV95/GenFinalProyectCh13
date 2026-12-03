using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class Enemy1Manager : MonoBehaviour, IEnemy
{
    public  Vector3 enemyPosition {get;set;} 
    public int enemyDamage {get;set;} 
    public int enemyAttack {get;set;} 
    public static bool enemyAlert {get;set;} 
    public int enemyLife {get;set;} 

    Collider floorCollider; //collider form the floor
    private NavMeshAgent agent;// to add navmesh by coding
    private const int divided = 2;// Const to divide bounds

    private Vector3 finalPosition ; // Final position to check

    private Coroutine coroutine; //test corrutine

    //Calling animation 

    private Animator animator;

    //test
    private HealthBar healthbar;


    float currentEnemyLife;

    /*public float leftRangeX;
    public float rightRangeX;
    
    public float leftRangeZ;
    public float rightRangeZ;*/

    void Awake()
    {
        healthbar = gameObject.GetComponentInChildren<HealthBar>();
        //Referencin animatior
        animator = gameObject.GetComponent<Animator>();
        //It depends on floor tag
        floorCollider = GameObject.FindGameObjectWithTag("Ground").GetComponent<Collider>();
        
        //instance = this; // proving features to make all methods 
        
        
    }

    void Start()
   {    
        enemyLife = 50;
        enemyAttack = 1;
        enemyAlert = false;
        currentEnemyLife = enemyLife;
        healthbar.HealthBarFill(enemyLife,currentEnemyLife);
        //Created navMEshAgent by coding
        agent = gameObject.AddComponent<NavMeshAgent>();
        //test to check the npc movment   
        
        StartCoroutine(WaitingForSurface());        
    }


    // Update is called once per frame
    void Update()
    {
       EnemyState();
       DetectingZone();
       //IsDead();
    }
    

    public void SetEnemyMove(Vector3 enemyPosition)
    {
       agent.SetDestination(enemyPosition);
    }

        
    
  
    //Function to set a random range Between bounds
    /*private Vector3 setRandomMove()
    {
        //Initial variables to get surface limits
        float x = (floorCollider.bounds.size.x-1)/divided;
        float z = (floorCollider.bounds.size.z-1)/divided;
        //Random variables to  move agent over the surface
        float xPoint = Random.Range(-x,x);
        float zPoint = Random.Range(-z,z);
        return new Vector3(xPoint,0.58f,zPoint);
    }*/


    private Vector3 setRandomMove()
    {
         //Random variables to  move agent over the surface
        float xPoint = Random.Range(AlertManager.instance.leftRangeX,AlertManager.instance.rightRangeX);
        float zPoint = Random.Range(AlertManager.instance.leftRangeZ,AlertManager.instance.rightRangeZ);
        return new Vector3(xPoint,0.58f,zPoint);
    }
    //Funcition to wait until agent is on navmesh
    private IEnumerator WaitingForSurface()
    {
        yield return new WaitUntil(() => agent.isOnNavMesh);
        SetFinalPosition(setRandomMove());
    }

    private IEnumerator WaitingEnemy()
    {
        yield return new WaitForSeconds(3f);
        //Created new random final point
        SetFinalPosition(setRandomMove());
    }
    

    //Function to determine if Enemy arrived to watch point
    public void PlayerArrived()
    {
        float distancia = Vector3.Distance(finalPosition,agent.transform.position);
        if (!agent.pathPending && distancia < 2f && agent.velocity.sqrMagnitude < 0.01f)
        {
            coroutine = StartCoroutine(WaitingEnemy());
        }
    }

     //Function to go to player
    public void StartAttack()
    {
        //float variable to position enemy close to player and stop its movement
        float [] offsetPostitionEnemy = {-1.5f,1.5f};
        float postitionVariation = offsetPostitionEnemy[ Random.Range(0,2)];
        Vector3 vector3 = new Vector3(postitionVariation,0,postitionVariation);
        //adding or removing z and x position to postition enemy next to player
        SetFinalPosition(GetPlayerPosition()-vector3);
    }

      public void DetectingZone()
    {
        //get postition
        float attackingDistance = GetDistance();
        //to modify new position
        if (attackingDistance < 5f )
        {
            StartAttack();    
            
            //the damage will only occure if the distan is fewer than 2 units
            if (attackingDistance<3f && PlayerDamage.instance.GetLife()>=0)
            {                
                //this spot is for running attack animation
                animator.SetBool("CanAttack",true);
                PlayerDamage.instance.setDamage(enemyAttack);
            }
            else
            {
                animator.SetBool("CanAttack",false);
            }
            
            
        }
        
    }


    private void EnemyState()
    {   //to detect when to change
        if (enemyAlert)
        {
            StartAttack();
        }
        else
        {
            PlayerArrived(); // To know when the Enemy arrived
        }
    }
   
        

    private Vector3 GetPlayerPosition()//Function to get the current player postion from AlertMAnager class
    {
        return AlertManager.instance.GetPlayerPosition(); 
           
    }

    private float GetDistance()//To get distance between player and enemies
    {
        return Vector3.Distance(GetPlayerPosition(),agent.transform.position);
    }

    public void  SetFinalPosition(Vector3 finalposition) //To set a Random final position
    {
        this.finalPosition = finalposition;
        // to set first destination
        SetEnemyMove(finalPosition);
    }

    public void IsDead()
    {
        if (enemyLife < 1)
        {
            animator.SetBool("Death",true);
            gameObject.SetActive(false);
        }
    
    }
    
    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "Player")
        {
            enemyLife = enemyLife - 20;//aqui se puede obtener el player attack
            //healthbar.HealthBarFill(enemyLife,currentEnemyLife);
            IsDead();
        }
    }



}

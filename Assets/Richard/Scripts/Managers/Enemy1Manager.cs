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

    [Header("Patrulla")]
    [Tooltip("Habitación donde patrulla. La asigna el SpawnerZona al crearlo.")]
    public ZonaPatrulla zona;
    private bool esperando; // evita lanzar la espera varias veces seguidas
    private bool estabaEnAlerta;
    [Tooltip("Distancia a la que ve al jugador. Si lo ve, alerta a toda su habitación.")]
    public float radioVision = 8f;
    [Tooltip("Capas que tapan la vista (paredes). Vacío = Enviroment.")]
    public LayerMask obstaculosVision;
    [Tooltip("Segundos que espera en cada punto de patrulla (mínimo y máximo, al azar).")]
    public float esperaMinima = 1.5f;
    public float esperaMaxima = 4f;

    public void AsignarZona(ZonaPatrulla nuevaZona)
    {
        zona = nuevaZona;
    }

    // Ve al jugador si está en su habitación, a menos de radioVision y sin pared en medio.
    // Si lo ve, alerta a toda la habitación; mientras alguno lo siga viendo, la alerta se renueva.
    private void Vigilar()
    {
        if (zona == null || !zona.JugadorDentro || zona.Jugador == null) return;
        if (PuedeVer(zona.Jugador)) zona.Alertar();
    }

    private bool PuedeVer(Transform jugador)
    {
        Vector3 ojos = transform.position + Vector3.up * 1.2f;
        Vector3 objetivo = jugador.position + Vector3.up * 1f;
        if (Vector3.Distance(ojos, objetivo) > radioVision) return false;
        return !Physics.Linecast(ojos, objetivo, obstaculosVision, QueryTriggerInteraction.Ignore);
    }

    // Al terminar la alerta, se olvida del jugador y va a un punto nuevo de patrulla.
    private void VolverAPatrullar()
    {
        if (coroutine != null) StopCoroutine(coroutine);
        esperando = false;
        SetFinalPosition(setRandomMove());
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, radioVision);
    }

    // Alerta de su habitación; sin zona usa la alerta global de antes.
    private bool EnAlerta => zona != null ? zona.Alerta : enemyAlert;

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
        if (obstaculosVision.value == 0) obstaculosVision = LayerMask.GetMask("Enviroment");
        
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
       Vigilar();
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
        // Punto al azar dentro de su habitación (ya ajustado a la NavMesh)
        if (zona != null) return zona.PuntoAleatorio(transform.position);
        return transform.position;
    }
    //Funcition to wait until agent is on navmesh
    private IEnumerator WaitingForSurface()
    {
        yield return new WaitUntil(() => agent.isOnNavMesh);
        SetFinalPosition(setRandomMove());
    }

    private IEnumerator WaitingEnemy()
    {
        esperando = true;
        yield return new WaitForSeconds(Random.Range(esperaMinima, esperaMaxima));
        esperando = false;
        //Created new random final point
        if (!EnAlerta) SetFinalPosition(setRandomMove());
    }
    

    //Function to determine if Enemy arrived to watch point
    public void PlayerArrived()
    {
        float distancia = Vector3.Distance(finalPosition,agent.transform.position);
        if (!esperando && !agent.pathPending && distancia < 2f && agent.velocity.sqrMagnitude < 0.01f)
        {
            coroutine = StartCoroutine(WaitingEnemy());
        }
    }

     //Function to go to player
    [Tooltip("Distancia a la que se para frente al jugador para pegarle (se multiplica por su tamaño).")]
    public float distanciaAtaque = 1f;

    public void StartAttack()
    {
        // Antes se paraba a (±1.5, ±1.5) del jugador: unos 2.1 m en diagonal, fuera del alcance de Maya.
        // Ahora se acerca por su lado a distanciaAtaque, mirando al jugador.
        Vector3 jugador = GetPlayerPosition();
        Vector3 desdeJugador = transform.position - jugador;
        desdeJugador.y = 0f;
        if (desdeJugador.sqrMagnitude < 0.01f) desdeJugador = -transform.forward;
        float distancia = distanciaAtaque * Mathf.Max(1f, transform.localScale.x);
        SetFinalPosition(jugador + desdeJugador.normalized * distancia);
    }

      public void DetectingZone()
    {
        //get postition
        if (!EnAlerta) { animator.SetBool("CanAttack", false); return; }
        float attackingDistance = GetDistance();
        //to modify new position
        if (attackingDistance < 5f )
        {
            StartAttack();    
            
            //the damage will only occure if the distan is fewer than 2 units
            if (attackingDistance<3f) //&& PlayerDamage.instance.GetLife()>=0)
            {                
                //this spot is for running attack animation
                animator.SetBool("CanAttack",true);
                //PlayerDamage.instance.setDamage(enemyAttack);
            }
            else
            {
                animator.SetBool("CanAttack",false);
            }
            
            
        }
        
    }


    private void EnemyState()
    {   //to detect when to change
        bool alerta = EnAlerta;
        if (estabaEnAlerta && !alerta) VolverAPatrullar();
        estabaEnAlerta = alerta;

        if (alerta)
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
 
        if (zona != null && zona.Jugador != null) return zona.Jugador.position;
        return AlertManager.instance != null ? AlertManager.instance.GetPlayerPosition() : transform.position;
           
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
            //gameObject.SetActive(false);
            Destroy(gameObject);
        }
    
    }
    
    // Desactivado: con solo tocar al jugador 3 veces (3 x 20 de 50 de vida) el enemigo se destruía.
    // El daño y la muerte ahora vienen de los golpes de Maya (CombatTarget / Hurtbox -> CombateEnemigo),
    // que además descuentan el ciborg en el HUD.
    /*
    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "Player")
        {
            enemyLife = enemyLife - 20;//aqui se puede obtener el player attack
            //healthbar.HealthBarFill(enemyLife,currentEnemyLife);
            IsDead();
        }
    }
    */



}

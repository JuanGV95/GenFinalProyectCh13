using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Enemy2Manager :  MonoBehaviour, IEnemy
{
    public Vector3 enemyPosition { get ; set ; }
    public int enemyDamage { get ; set ; }
    public int enemyAttack { get ; set ; }
    public int enemyLife { get ; set ; }

    private NavMeshAgent agent;

    private Vector3 targetPosition ;//Target position

    void Awake()
    {
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = gameObject.AddComponent<NavMeshAgent>();
        StartCoroutine(WaitingForSurface());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

      public void SetEnemyMove(Vector3 enemyPosition)
    {
        agent.SetDestination(enemyPosition);
    }
     
    IEnumerator WaitingForSurface()
    {
        targetPosition = new Vector3(12,5,12);
        int [] change  = {-10,10};
        int contador = 0;
        yield return new WaitUntil(() => agent.isOnNavMesh);
        SetFinalPosition(targetPosition);
        while (true)
        {
            yield return new WaitForSeconds(5);
            targetPosition = new Vector3(change[contador],5,12);
            SetFinalPosition(targetPosition);
            contador++;
            if (contador == 2)
            {
                contador = 0;
            }
        }
        
    }

    public void SetFinalPosition(Vector3 targetPosition)
    {
        SetEnemyMove(targetPosition);
    }


    
}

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
        yield return new WaitUntil(() => agent.isOnNavMesh);
        SetFinalPosition(targetPosition);
    }

    public void SetFinalPosition(Vector3 targetPosition)
    {
        SetEnemyMove(targetPosition);
    }


    
}

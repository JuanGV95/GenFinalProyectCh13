using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private float radioZone = 5f;

    private Coroutine detectingCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = gameObject.AddComponent<NavMeshAgent>();
        detectingCoroutine = StartCoroutine(DetectingTime());

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ExploreZone()
    {
        
    }
    IEnumerator DetectingTime()
    {
        WaitForSeconds wait = new WaitForSeconds(1f); // Wait for 1 second before checking again
        Vector3 center = transform.position; // Center of the detection zone
        while (true)
        {
            float randomX = Random.Range(-radioZone, radioZone);
            float randomZ = Random.Range(-radioZone, radioZone);
            Vector3 randomPosition = new Vector3(randomX, 0f, randomZ);
            Vector3 targetPosition = center + randomPosition;
            agent.SetDestination(targetPosition);
            yield return wait; // Wait for 1 second before checking again
        }
    }
}

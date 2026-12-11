using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnMananager : MonoBehaviour
{
    public GameObject watchingPoint;
    public GameObject enemies;
    private bool control = true;

    

    // Update is called once per frame
    void Update()
    {
        StartMyCourrutine();
    }

    public void StartMyCourrutine()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        if (Enemy1Manager.enemyAlert && control)
        {
            Enemy1Manager.enemyAlert = false;
            control = false;
            for (int i = 0; i<5; i++)
            {
                //Instantiate(enemies,enemies.transform.position,enemies.transform.rotation); 
                Instantiate(enemies,watchingPoint.transform.position,enemies.transform.rotation);   
                yield return new WaitForSeconds(2.5f); 
            }
            control = true;
        }
    }
}

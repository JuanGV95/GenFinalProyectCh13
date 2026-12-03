using UnityEngine;

public class AlertManager : MonoBehaviour
{
    public GameObject player;// This is the current hero player 
    public GameObject watchingPoint; //this is the watchin point

    private Vector3 playerPositon;// To know where the player is
    private Vector3 watchingPointPosition; //to know where the whacher is
    public static AlertManager instance;
    public int radioDeAlerta = 2;
    public float leftRangeX ;
    public float rightRangeX ;
    
    public float leftRangeZ ;
    public float rightRangeZ = 10;
    void Awake()
    {
        instance = this;

        //get watchingPoint Position
        watchingPointPosition = watchingPoint.transform.position;
        leftRangeX = -50;
        rightRangeX = 50;
        leftRangeZ = -50;
        rightRangeZ = 50;
    }
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        watchingPointPosition = watchingPoint.transform.position;
        //Get player position
        playerPositon = player.transform.position;
        if (Vector3.Distance(playerPositon, watchingPointPosition) < radioDeAlerta)
        {
            //Enemy1Manager.instance.SetAlert(true);
           Enemy1Manager.enemyAlert = true;
           
        }
    }

    public Vector3 GetPlayerPosition()
    {
        return playerPositon;
    }

    public Vector3 GetWatchingPointPosition()
    {
        return  watchingPointPosition;
    }
}

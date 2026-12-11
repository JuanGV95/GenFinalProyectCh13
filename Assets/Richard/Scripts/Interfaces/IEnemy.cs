using UnityEngine;

public interface IEnemy
{
    //Variables in common to enemies
    Vector3 enemyPosition {get; set;}
    int enemyDamage {get; set;}

    int enemyAttack {get; set;}
    //bool enemyAlert   {get; set;}
    int enemyLife {get; set;}

    void SetEnemyMove(Vector3 enemyPosition);

    //methods

}

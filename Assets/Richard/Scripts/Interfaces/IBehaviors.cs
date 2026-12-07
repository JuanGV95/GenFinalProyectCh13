using UnityEngine;

public interface IBehaviors
{
    void StartAttack(bool alert);
    void StartDetecting();
    void StartMoving();
    void StartGettingDamage();
}

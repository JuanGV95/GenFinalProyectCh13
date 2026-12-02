using UnityEngine;

[CreateAssetMenu(fileName = "NewAttack", menuName = "Heroes/Combat/Attack Data")]
public class AttackData : ActionData
{
    [Header("Attack Timing")]

    [Min(0f)] public float startupDuration = 0.15f;

    [Min(0f)] public float activeDuration = 0.1f;

    [Header("Combat")]
    public HitboxSlot hitboxSlots = HitboxSlot.RightHand;
    [Min(0f)] public float damage = 10f;

    [Min(0f)] public float knockbackForce = 0f;
    public float TotalDuration => Mathf.Max(0.01f, duration);

    public float StartupDuration => Mathf.Clamp(startupDuration, 0f, TotalDuration);

    public float ActiveDuration => Mathf.Clamp(activeDuration, 0f, TotalDuration - StartupDuration);

    public float RecoveryDuration => TotalDuration - StartupDuration - ActiveDuration;


    [Header("Action Windows")]

    public ActionWindow comboWindow = new ActionWindow
    {
        start = 0.55f,
        end = 0.90f
    };

    public ActionWindow cancelWindow = new ActionWindow
    {
        start = 0.60f,
        end = 1f
    };
}
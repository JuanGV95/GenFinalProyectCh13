using UnityEngine;

[CreateAssetMenu(fileName = "NewAttack", menuName = "Heroes/Combat/Attack Data")]
public class AttackData : ActionData
{
    [Header("Attack Timing")]

    [Min(0f)] public float startupDuration = 0.15f;

    [Min(0f)] public float activeDuration = 0.1f;

    [Header("Combat")]
    public HitboxSlot hitboxSlots = HitboxSlot.RightHand;

    public HitReactionType hitReaction = HitReactionType.None;
    [Min(0f)] public float damage = 10f;
    public float TotalDuration => Mathf.Max(0.01f, duration);

    public float StartupDuration => Mathf.Clamp(startupDuration, 0f, TotalDuration);

    public float ActiveDuration => Mathf.Clamp(activeDuration, 0f, TotalDuration - StartupDuration);

    public float RecoveryDuration => TotalDuration - StartupDuration - ActiveDuration;

    [Header("Knockback Settings")]

    [Min(0f)]
    public float knockbackForce = 0f;

    [Min(0f)]
    public float knockbackVerticalForce = 0f;

    [Min(0f)]
    public float knockbackDuration = 0.2f;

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

    [Header("Attack Visual Effects")]

    public HitboxSlot trailSlots = HitboxSlot.None;

    public AttackPhase trailStartPhase = AttackPhase.Active;

    public AttackPhase trailStopPhase = AttackPhase.Recovery;
}
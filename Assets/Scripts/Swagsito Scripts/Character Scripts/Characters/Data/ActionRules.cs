using System;
using UnityEngine;

[Serializable]
public class ActionRules
{
    [Header("Movement")]
    [Range(0f, 1f)] public float movementMultiplier = 1f;

    public bool allowRotation = true;
    public bool allowJump = true;
    public bool allowSprint = true;

    [Header("Compatibility")]
    public bool allowInAir = true;

    [Header("Interruption")]
    [Min(0)] public int priority = 0;

    public bool canBeInterrupted = true;

    [Header("Hit Resistance")]

    public HitReactionType reactionResistance = HitReactionType.None;
}
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Heroes/Abilities/Ability Data")]
public class AbilityData : ActionData
{
    [Header("Activation Type")]
    public AbilityActivationType activationType = AbilityActivationType.Instant;

    public bool RequiresHeldInput => activationType == AbilityActivationType.Held || activationType == AbilityActivationType.Channeled || activationType == AbilityActivationType.Charged;

    [Header("Ability Information")]

    [TextArea]
    public string description;

    public Sprite icon;

    [Header("Ability Effects")]

    [SerializeField] private AbilityEffect[] effects = Array.Empty<AbilityEffect>();

    public IReadOnlyList<AbilityEffect> Effects => effects;

    [Header("Ability Timing")]

    [Min(0f)] public float activationTime = 0f;

    public float TotalDuration => Mathf.Max(0.01f, duration);

    public float ActivationTime => Mathf.Clamp(activationTime, 0f, TotalDuration);

    [Header("Ability Cost")]

    [Min(0f)] public float cooldown = 5f;

    [Min(1)] public int maxCharges = 1;

    [Min(0f)] public float resourceCost = 0f;

    public float Cooldown => Mathf.Max(0f, cooldown);

    public int MaxCharges => Mathf.Max(1, maxCharges);

    public float ResourceCost => Mathf.Max(0f, resourceCost);

    [Header("Channel Settings")]

    [Min(0.01f)]
    public float channelInterval = 0.5f;

    [Min(0f)]
    public float channelResourceCost = 5f;

    public float ChannelInterval => Mathf.Max(0.01f, channelInterval);

    public float ChannelResourceCost => Mathf.Max(0f, channelResourceCost);

    public bool IsChanneled => activationType == AbilityActivationType.Channeled;

    [Header("Charge Settings")]
    [Min(0f)] public float minChargeTime = 0.3f;

    [Min(0.01f)] public float maxChargeTime = 2f;

    [Min(0f)] public float minChargeMultiplier = 0.5f;

    [Min(0f)] public float maxChargeMultiplier = 2f;

    [Min(0f)] public float chargeRecoveryDuration = 0.4f;

    public bool autoReleaseAtMaxCharge = false;

    [SerializeField] private AbilityEffect[] chargeEffects = Array.Empty<AbilityEffect>();

    public bool IsCharged => activationType == AbilityActivationType.Charged;

    public float MaxChargeTime => Mathf.Max(0.01f, maxChargeTime);

    public float MinChargeTime => Mathf.Clamp(minChargeTime, 0f, MaxChargeTime);

    public float ChargeRecoveryDuration => Mathf.Max(0f, chargeRecoveryDuration);

    public IReadOnlyList<AbilityEffect> ChargeEffects => chargeEffects;

    public float GetChargeMultiplier(float chargeTime)
    {
        float progress = Mathf.Clamp01(chargeTime / MaxChargeTime);

        return Mathf.Lerp(minChargeMultiplier, maxChargeMultiplier, progress);
    }
}
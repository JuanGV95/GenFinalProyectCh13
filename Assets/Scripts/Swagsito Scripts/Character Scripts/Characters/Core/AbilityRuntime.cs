using System;
using UnityEngine;
using System.Collections.Generic;

public class AbilityRuntime
{

    // Eventos

    public event Action<AbilityRuntime> OnChannelPulse;

    // Variables
    private readonly HeroContext context;

    private readonly HeroResourcePool resourcePool;

    private float rechargeRemaining;

    private bool executing;

    public AbilityData Data { get; }

    public AbilitySlot Slot { get; }

    public int CurrentCharges { get; private set; }

    public int MaxCharges { get; }

    public bool HasCharges => CurrentCharges > 0;

    public bool IsOnCooldown => !HasCharges;

    public bool IsRecharging => CurrentCharges < MaxCharges;

    public float CooldownRemaining => Mathf.Max(0f, rechargeRemaining);

    public float CooldownProgress => !IsRecharging || Data.Cooldown <= 0f ? 1f : Mathf.Clamp01(1f - rechargeRemaining / Data.Cooldown);

    public bool HasEnoughResource => Data.ResourceCost <= 0f || (resourcePool != null && resourcePool.CanSpend(Data.ResourceCost));

    public event Action<AbilityRuntime> OnChanged;

    public event Action<AbilityRuntime> OnActivated;
    private readonly List<AbilityEffectSession> activeEffects = new List<AbilityEffectSession>();

    public bool IsActive { get; private set; }
    private float channelElapsedTime;

    public float ChannelElapsedTime => channelElapsedTime;

    public float ChannelProgress => Data.IsChanneled && IsActive ? Mathf.Clamp01(channelElapsedTime / Data.ChannelInterval) : 0f;

    public bool IsCharging { get; private set; }

    public float ChargeProgress { get; private set; }

    public event Action<AbilityRuntime> OnChargeChanged;

    public AbilityRuntime(HeroContext context, AbilityData data, AbilitySlot slot)
    {
        this.context = context;

        Data = data;
        Slot = slot;

        resourcePool = context.Hero.GetComponent<HeroResourcePool>();

        MaxCharges = Data.MaxCharges;
        CurrentCharges = MaxCharges;
    }

    public bool CanExecute()
    {
        if (executing || IsActive || context.Hero.IsDead || !HasCharges || !HasEnoughResource || Data.Effects == null)
        {
            return false;
        }

        foreach (AbilityEffect effect in Data.Effects)
        {
            if (effect != null)
                return true;
        }

        return false;
    }

    public bool TryExecute(float powerMultiplier = 1f)
    {
        if (!CanExecute())
            return false;

        executing = true;
        IsActive = true;

        channelElapsedTime = 0f;

        powerMultiplier = Mathf.Max(0f, powerMultiplier);

        try
        {
            if (Data.ResourceCost > 0f && !resourcePool.TrySpend(Data.ResourceCost))
            {
                EndActiveEffects();
                return false;
            }

            ConsumeCharge();

            foreach (AbilityEffect effect in Data.Effects)
            {
                if (!IsActive || context.Hero.IsDead)
                    break;

                if (effect == null)
                    continue;

                AbilityEffectSession session = effect.CreateSession( context, powerMultiplier);

                if (session == null || !IsActive)
                    continue;

                activeEffects.Add(session);

                session.Begin();
            }

            OnActivated?.Invoke(this);

            return true;
        }
        catch
        {
            EndActiveEffects();
            throw;
        }
        finally
        {
            executing = false;
        }
    }

    private void ConsumeCharge()
    {
        if (Data.Cooldown <= 0f)
            return;

        bool wasFull = CurrentCharges == MaxCharges;

        CurrentCharges--;

        if (wasFull)
        {
            rechargeRemaining = Data.Cooldown;
        }

        OnChanged?.Invoke(this);
    }

    public void Tick(float deltaTime)
    {
        if (!IsRecharging)
            return;

        if (Data.Cooldown <= 0f)
        {
            CurrentCharges = MaxCharges;
            rechargeRemaining = 0f;

            OnChanged?.Invoke(this);

            return;
        }

        rechargeRemaining -= deltaTime;

        while (rechargeRemaining <= 0f && CurrentCharges < MaxCharges)
        {
            CurrentCharges++;

            if (CurrentCharges < MaxCharges)
            {
                rechargeRemaining += Data.Cooldown;
            }
            else
            {
                rechargeRemaining = 0f;
            }
        }

        OnChanged?.Invoke(this);
    }
    public bool TickActiveEffects(float deltaTime)
    {
        if (!IsActive || context.Hero.IsDead)
            return false;

        for (int i = 0;
             IsActive && i < activeEffects.Count;
             i++)
        {
            activeEffects[i].Tick(deltaTime);
        }

        if (!IsActive || context.Hero.IsDead)
            return false;

        if (!Data.IsChanneled)
            return true;

        return TickChannel(deltaTime);
    }
    private bool TickChannel(float deltaTime)
    {
        channelElapsedTime += deltaTime;

        while (channelElapsedTime >= Data.ChannelInterval)
        {
            channelElapsedTime -= Data.ChannelInterval;

            if (!TryChannelPulse())
                return false;

            if (!IsActive || context.Hero.IsDead)
                return false;
        }

        return true;
    }

    public void SetChargeState(bool isCharging, float progress)
    {
        progress = isCharging ? Mathf.Clamp01(progress) : 0f;

        if (IsCharging == isCharging && Mathf.Approximately(ChargeProgress, progress))
        {
            return;
        }

        IsCharging = isCharging;
        ChargeProgress = progress;

        OnChargeChanged?.Invoke(this);
    }
    private bool TryChannelPulse()
    {
        if (!IsActive || context.Hero.IsDead)
            return false;

        float cost = Data.ChannelResourceCost;

        if (cost > 0f)
        {
            if (resourcePool == null || !resourcePool.TrySpend(cost))
            {
                return false;
            }
        }

        if (!IsActive || context.Hero.IsDead)
            return false;

        for (int i = 0;
             IsActive && i < activeEffects.Count;
             i++)
        {
            if (context.Hero.IsDead)
                return false;

            activeEffects[i].Pulse();
        }

        if (!IsActive || context.Hero.IsDead)
            return false;

        OnChannelPulse?.Invoke(this);

        return IsActive && !context.Hero.IsDead;
    }
    public void EndActiveEffects()
    {
        if (!IsActive)
            return;

        IsActive = false;

        channelElapsedTime = 0f;

        for (int i = activeEffects.Count - 1;
             i >= 0;
             i--)
        {
            activeEffects[i].End();
        }

        activeEffects.Clear();
    }
}
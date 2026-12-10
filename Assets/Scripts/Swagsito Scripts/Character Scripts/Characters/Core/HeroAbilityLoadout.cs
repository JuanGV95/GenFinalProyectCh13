using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HeroController))]
[DisallowMultipleComponent]
public class HeroAbilityLoadout : MonoBehaviour
{
    [Header("Equipped Abilities")]

    [SerializeField] private AbilityData ability1;

    [SerializeField] private AbilityData ability2;

    [SerializeField] private AbilityData ability3;

    private readonly Dictionary<AbilitySlot, AbilityRuntime> abilities = new();
    private readonly Dictionary<AbilitySlot, AbilityState> abilityStates = new();
    public HeroResourcePool ResourcePool { get; private set; }

    public void Initialize(HeroContext context)
    {
        abilities.Clear();
        abilityStates.Clear();

        ResourcePool = GetComponent<HeroResourcePool>();

        RegisterAbility(AbilitySlot.Ability1, ability1, context);

        RegisterAbility(AbilitySlot.Ability2, ability2, context);

        RegisterAbility(AbilitySlot.Ability3, ability3, context);
    }
    public void Tick(float deltaTime)
    {
        ResourcePool?.Tick(deltaTime);

        foreach (AbilityRuntime ability in abilities.Values)
        {
            ability.Tick(deltaTime);
        }
    }
    private void RegisterAbility(AbilitySlot slot, AbilityData data, HeroContext context)
    {
        if (data == null)
            return;

        AbilityRuntime runtime = new AbilityRuntime(context, data, slot);

        abilities[slot] = runtime;

        abilityStates[slot] = new AbilityState(context, runtime);
    }

    public AbilityState GetAbilityState(AbilitySlot slot)
    {
        abilityStates.TryGetValue(slot, out AbilityState state);
        return state;
    }

    public AbilityRuntime GetAbility(AbilitySlot slot)
    {
        abilities.TryGetValue(slot, out AbilityRuntime ability);

        return ability;
    }

    public bool HasAbility(AbilitySlot slot)
    {
        return abilities.ContainsKey(slot);
    }
}
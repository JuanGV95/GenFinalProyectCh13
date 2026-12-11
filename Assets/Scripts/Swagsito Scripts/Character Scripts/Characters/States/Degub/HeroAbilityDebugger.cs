using UnityEngine;

[RequireComponent(typeof(HeroAbilityLoadout))]
public class HeroAbilityDebugger : MonoBehaviour
{
    private HeroAbilityLoadout loadout;

    private void Awake()
    {
        loadout = GetComponent<HeroAbilityLoadout>();
    }

    [ContextMenu("Test Ability 1")]
    private void TestAbility1()
    {
        TestAbility(AbilitySlot.Ability1);
    }

    [ContextMenu("Test Ability 2")]
    private void TestAbility2()
    {
        TestAbility(AbilitySlot.Ability2);
    }

    [ContextMenu("Test Ability 3")]
    private void TestAbility3()
    {
        TestAbility(AbilitySlot.Ability3);
    }

    private void TestAbility(AbilitySlot slot)
    {
        if (!Application.isPlaying)
            return;

        AbilityRuntime ability = loadout.GetAbility(slot);

        if (ability == null)
        {
            Debug.LogWarning(
                $"[Ability] No ability equipped in {slot}.",
                this);

            return;
        }

        bool executed = ability.TryExecute();

        Debug.Log(
            $"[Ability] {slot} | " +
            $"{ability.Data.actionName} | " +
            $"Executed: {executed}",
            this);
    }
}
using UnityEngine;

[RequireComponent(typeof(HeroAbilityLoadout))]
public class AbilityResourceDebugger : MonoBehaviour
{
    private HeroAbilityLoadout loadout;

    private void Awake()
    {
        loadout = GetComponent<HeroAbilityLoadout>();
    }

    [ContextMenu("Print Ability Status")]
    private void PrintAbilityStatus()
    {
        if (!Application.isPlaying)
            return;

        PrintResource();

        PrintAbility(AbilitySlot.Ability1);
        PrintAbility(AbilitySlot.Ability2);
        PrintAbility(AbilitySlot.Ability3);
    }

    private void PrintResource()
    {
        HeroResourcePool pool = loadout.ResourcePool;

        if (pool == null)
            return;

        Debug.Log(
            $"[Resource] " +
            $"{pool.CurrentResource:F1}/" +
            $"{pool.MaxResource:F1}",
            this);
    }

    private void PrintAbility(AbilitySlot slot)
    {
        AbilityRuntime ability =
            loadout.GetAbility(slot);

        if (ability == null)
            return;

        Debug.Log(
            $"[Ability] {slot} | " +
            $"{ability.Data.actionName} | " +
            $"Charges: {ability.CurrentCharges}/" +
            $"{ability.MaxCharges} | " +
            $"Recharge: {ability.CooldownRemaining:F2}s | " +
            $"Enough Resource: {ability.HasEnoughResource} | " +
            $"Available: {ability.CanExecute()}",
            this);
    }
}
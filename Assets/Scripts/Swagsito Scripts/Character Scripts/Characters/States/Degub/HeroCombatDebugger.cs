using UnityEngine;

[RequireComponent(typeof(HeroController))]
public class HeroCombatDebugger : MonoBehaviour
{
    private AttackState primaryAttack;
    private AttackState heavyAttack;

    private void Start()
    {
        HeroController hero = GetComponent<HeroController>();

        primaryAttack = hero.Context.ActionStates.PrimaryAttack;
        heavyAttack = hero.Context.ActionStates.HeavyAttack;

        Subscribe();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        if (primaryAttack != null)
            primaryAttack.OnPhaseChanged -= LogPrimary;

        if (heavyAttack != null)
            heavyAttack.OnPhaseChanged -= LogHeavy;
    }

    private void Subscribe()
    {
        if (primaryAttack != null)
            primaryAttack.OnPhaseChanged += LogPrimary;

        if (heavyAttack != null)
            heavyAttack.OnPhaseChanged += LogHeavy;
    }

    private void LogPrimary(AttackPhase phase)
    {
        if (primaryAttack is ComboState combo)
        {
            Debug.Log(
                $"[Combat] Combo " +
                $"{combo.CurrentAttackIndex + 1}/{combo.AttackCount}" +
                $" -> {phase}", this);

            return;
        }

        Debug.Log(
            $"[Combat] Primary Attack -> {phase}", this);
    }

    private void LogHeavy(AttackPhase phase)
    {
        Debug.Log(
            $"[Combat] Heavy Attack -> {phase}", this);
    }
}
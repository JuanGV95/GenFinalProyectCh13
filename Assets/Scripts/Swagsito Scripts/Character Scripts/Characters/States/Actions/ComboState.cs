public class ComboState : AttackState
{
    private readonly ComboData comboData;

    private int currentAttackIndex;

    public int CurrentAttackIndex => currentAttackIndex;

    public int AttackCount => comboData?.Count ?? 0;

    public override AttackData Attack => comboData?.GetAttack(currentAttackIndex);

    private AttackData NextAttack => comboData?.GetAttack(currentAttackIndex + 1);

    public ComboState(HeroContext context, ComboData comboData) : base(context, null)
    {
        this.comboData = comboData;
    }

    public override void EnterState()
    {
        currentAttackIndex = 0;

        base.EnterState();
    }

    protected override bool TryContinueAttack()
    {
        if (!IsComboWindowOpen)
            return false;

        if (!Resolver.CanStartInEnvironment(NextAttack))
            return false;

        if (!Context.InputBuffer.TryConsume(BufferedInput.PrimaryAttack))
        {
            return false;
        }

        AdvanceCombo();

        return true;
    }

    private void AdvanceCombo()
    {
        base.ExitState();

        currentAttackIndex++;

        base.EnterState();
    }

    public override void ExitState()
    {
        base.ExitState();

        currentAttackIndex = 0;
    }
}
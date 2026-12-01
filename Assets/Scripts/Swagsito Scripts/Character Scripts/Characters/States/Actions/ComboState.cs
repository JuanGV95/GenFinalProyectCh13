public class ComboState : AttackState
{
    private readonly ComboData comboData;

    private int currentAttackIndex;
    private bool nextAttackRequested;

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
        ResetCombo();

        base.EnterState();
    }

    public override void Tick(float deltaTime)
    {
        if (CurrentPhase == AttackPhase.Recovery &&
            Input.AttackPressed &&
            NextAttack != null)
        {
            nextAttackRequested = true;
        }

        base.Tick(deltaTime);
    }

    protected override void OnAttackCompleted()
    {
        if (Resolver.TryHandleActionInput())
            return;

        if (nextAttackRequested &&
            Resolver.CanStartInEnvironment(NextAttack))
        {
            AdvanceCombo();
            return;
        }

        base.OnAttackCompleted();
    }

    private void AdvanceCombo()
    {
        base.ExitState();

        currentAttackIndex++;
        nextAttackRequested = false;

        base.EnterState();
    }

    public override void ExitState()
    {
        base.ExitState();

        ResetCombo();
    }

    private void ResetCombo()
    {
        currentAttackIndex = 0;
        nextAttackRequested = false;
    }
}
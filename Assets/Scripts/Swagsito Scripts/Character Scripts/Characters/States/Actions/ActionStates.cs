public class ActionStates
{
    public NeutralActionState Neutral { get; }

    public ComboState PrimaryAttack { get; }

    public AttackState HeavyAttack { get; }

    public DefenseState Defense { get; }

    public ActionStates(HeroContext context, ComboData primaryAttack, AttackData heavyAttack, DefenseData defense)
    {
        Neutral = new NeutralActionState(context);

        PrimaryAttack = new ComboState(context, primaryAttack);

        HeavyAttack = new AttackState(context, heavyAttack);

        Defense = new DefenseState(context, defense);
    }
}
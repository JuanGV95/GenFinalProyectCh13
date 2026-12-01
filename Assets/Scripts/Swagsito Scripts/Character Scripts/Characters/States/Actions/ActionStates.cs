public class ActionStates
{
    public NeutralActionState Neutral { get; }

    public ComboState PrimaryAttack { get; }

    public AttackState HeavyAttack { get; }

    public ActionStates(HeroContext context, ComboData primaryAttack, AttackData heavyAttack)
    {
        Neutral = new NeutralActionState(context);

        PrimaryAttack = new ComboState(context, primaryAttack);

        HeavyAttack = new AttackState(context, heavyAttack);
    }
}
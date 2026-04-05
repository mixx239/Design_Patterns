using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class BattleAnalystCreature : BaseCreature
{
    public BattleAnalystCreature(Damage damage, Health health) : base(damage, health) { }

    public override void Attack(ICreature creature)
    {
        Damage += new Damage(2);
        base.Attack(creature);
    }

    public override ICreature Clone()
    {
        return new BattleAnalystCreature(Damage, Health);
    }
}
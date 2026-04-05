using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class AngryFighterCreature : BaseCreature
{
    public AngryFighterCreature(Damage damage, Health health) : base(damage, health) { }

    public override void TakeDamage(Damage damage)
    {
        base.TakeDamage(damage);
        if (Health > new Health(0))
        {
            Damage += Damage;
        }
    }

    public override ICreature Clone()
    {
        return new AngryFighterCreature(Damage, Health);
    }
}
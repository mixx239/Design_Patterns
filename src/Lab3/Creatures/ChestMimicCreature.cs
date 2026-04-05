using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class ChestMimicCreature : BaseCreature
{
    public ChestMimicCreature(Damage damage, Health health) : base(damage, health) { }

    public override void Attack(ICreature creature)
    {
        if (Health < creature.Health)
        {
            Health = creature.Health;
        }

        if (Damage < creature.Damage)
        {
            Damage = creature.Damage;
        }

        base.Attack(creature);
    }

    public override ICreature Clone()
    {
        return new ChestMimicCreature(Damage, Health);
    }
}
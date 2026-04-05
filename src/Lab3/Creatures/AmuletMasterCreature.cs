using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class AmuletMasterCreature : BaseCreature
{
    public AmuletMasterCreature(Damage damage, Health health) : base(damage, health) { }

    public override ICreature Clone()
    {
        return new AmuletMasterCreature(Damage, Health);
    }
}
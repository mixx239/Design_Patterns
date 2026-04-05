using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

public class ChestMimicFactory : ICreatureFactory
{
    public ICreature Create(Damage damage, Health health)
    {
        return new ChestMimicCreature(damage, health);
    }
}
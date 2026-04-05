using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

public interface ICreatureFactory
{
    ICreature Create(Damage damage, Health health);
}
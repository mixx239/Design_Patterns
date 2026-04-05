using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

public class ImmortalFighterFactory : ICreatureFactory
{
    public ICreature Create(Damage damage, Health health)
    {
        return new ImmortalHorrorCreature(damage, health);
    }
}
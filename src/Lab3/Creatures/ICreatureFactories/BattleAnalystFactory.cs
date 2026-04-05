using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

public class BattleAnalystFactory : ICreatureFactory
{
    public ICreature Create(Damage damage, Health health)
    {
        return new BattleAnalystCreature(damage, health);
    }
}
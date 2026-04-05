using Itmo.ObjectOrientedProgramming.Lab3.Battle.CreatureSelectors;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.FunctionalTests;

public class InOrderCreatureSelector : ICreatureSelector
{
    public ICreature SelectCreature(IReadOnlyList<ICreature> attackingCreatures)
    {
        return attackingCreatures.First();
    }
}
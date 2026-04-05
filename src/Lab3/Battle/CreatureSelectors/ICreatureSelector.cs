using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Battle.CreatureSelectors;

public interface ICreatureSelector
{
    ICreature SelectCreature(IReadOnlyList<ICreature> attackingCreatures);
}
using Itmo.ObjectOrientedProgramming.Lab3.Battle.CreatureSelectors;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.PlayerBoards;

public class PlayerBoardBuilder
{
    private const int MaxCreaturesCount = 7;
    private readonly List<ICreature> _creatures = new List<ICreature>();
    private ICreatureSelector? _creatureSelector;

    public PlayerBoardBuilder WithCreature(ICreature creature)
    {
        if (_creatures.Count == MaxCreaturesCount)
        {
            throw new ArgumentException("Max number of creatures exceeded");
        }

        _creatures.Add(creature);
        return this;
    }

    public PlayerBoardBuilder WithCreatureSelector(ICreatureSelector creatureSelector)
    {
        _creatureSelector = creatureSelector;
        return this;
    }

    public PlayerBoard Build()
    {
        if (_creatureSelector == null)
        {
            throw new ArgumentException("Creature selector is not set");
        }

        return new PlayerBoard(_creatureSelector, _creatures);
    }
}
using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Battle.CreatureSelectors;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;

namespace Itmo.ObjectOrientedProgramming.Lab3.PlayerBoards;

public class PlayerBoard
{
    private readonly List<ICreature> _creatures = new List<ICreature>();

    private readonly ICreatureSelector _creatureSelector;

    public PlayerBoard(ICreatureSelector creatureSelector, IEnumerable<ICreature> creatures)
    {
        _creatureSelector = creatureSelector;
        _creatures = creatures.ToList();
    }

    public ICreature? GetAttacker()
    {
        var attackers = _creatures.Where(creature => creature.Health > new Health(0) && creature.Damage > new Damage(0))
            .ToList();
        if (attackers.Count == 0)
        {
            return null;
        }

        return _creatureSelector.SelectCreature(attackers);
    }

    public ICreature? GetDefender()
    {
        var defenders = _creatures.Where(creature => creature.Health > new Health(0)).ToList();
        if (defenders.Count == 0)
        {
            return null;
        }

        return _creatureSelector.SelectCreature(defenders);
    }

    public void ApplyModifiers(ICreature creature, IModifierFactory factory)
    {
        int creatureIndex = _creatures.IndexOf(creature);
        if (creatureIndex != -1)
        {
            _creatures[creatureIndex] = factory.Create(_creatures[creatureIndex]);
        }
    }

    public void ApplySpell(ICreature creature, ISpell spell)
    {
        int creatureIndex = _creatures.IndexOf(creature);
        if (creatureIndex != -1)
        {
            _creatures[creatureIndex] = spell.Apply(_creatures[creatureIndex]);
        }
    }

    public PlayerBoard Clone()
    {
        var board = new PlayerBoard(_creatureSelector, _creatures);
        return board;
    }
}
using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;

public class CreatureBuilder : ICreatureBuilder, ICreatureDamageBuilder, ICreatureHealthBuilder
{
    private readonly List<IModifierFactory> _modifierFactories = new List<IModifierFactory>();

    private readonly ICreatureFactory _creatureFactory;

    private Damage _damage;
    private Health _health;

    private CreatureBuilder(ICreatureFactory creatureFactory)
    {
        _creatureFactory = creatureFactory;
    }

    public static ICreatureDamageBuilder Create(ICreatureFactory creatureFactory)
    {
        return new CreatureBuilder(creatureFactory);
    }

    public ICreatureHealthBuilder WithDamage(Damage damage)
    {
        _damage = damage;
        return this;
    }

    public ICreatureBuilder WithHealth(Health health)
    {
        _health = health;
        return this;
    }

    public ICreatureBuilder AddModifier(IModifierFactory factory)
    {
        _modifierFactories.Add(factory);
        return this;
    }

    public ICreature Build()
    {
        ICreature creature = _creatureFactory.Create(_damage, _health);

        foreach (IModifierFactory modifierFactory in _modifierFactories)
        {
            creature = modifierFactory.Create(creature);
        }

        return creature;
    }
}
using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;

public interface ICreatureBuilder
{
    ICreatureBuilder AddModifier(IModifierFactory factory);

    ICreature Build();
}

public interface ICreatureDamageBuilder
{
    ICreatureHealthBuilder WithDamage(Damage damage);
}

public interface ICreatureHealthBuilder
{
    ICreatureBuilder WithHealth(Health health);
}
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;

public class MagicShieldFactory : IModifierFactory
{
    public ICreature Create(ICreature creature)
    {
        return new MagicShield(creature);
    }
}
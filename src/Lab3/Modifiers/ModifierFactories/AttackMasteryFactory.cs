using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;

public class AttackMasteryFactory : IModifierFactory
{
    public ICreature Create(ICreature creature)
    {
        return new AttackMastery(creature);
    }
}
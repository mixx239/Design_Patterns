using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class ProtectionAmulet : ISpell
{
    private readonly MagicShieldFactory _factory = new MagicShieldFactory();

    public ICreature Apply(ICreature creature)
    {
        return _factory.Create(creature);
    }
}
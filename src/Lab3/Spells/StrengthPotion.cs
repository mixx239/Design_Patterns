using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class StrengthPotion : ISpell
{
    private const int IncreaseDamage = 5;

    public ICreature Apply(ICreature creature)
    {
        creature.UpdateDamage(creature.Damage + new Damage(IncreaseDamage));
        return creature;
    }
}
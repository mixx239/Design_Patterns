using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class EndurancePotion : ISpell
{
    private const int IncreaseHealth = 5;

    public ICreature Apply(ICreature creature)
    {
        creature.UpdateHealth(creature.Health + new Health(IncreaseHealth));
        return creature;
    }
}
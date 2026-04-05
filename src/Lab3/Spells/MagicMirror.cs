using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        Damage damage = creature.Damage;
        Health health = creature.Health;
        creature.UpdateDamage(new Damage(health.Value));
        creature.UpdateHealth(new Health(damage.Value));
        return creature;
    }
}
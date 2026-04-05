using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class MagicShield : ICreature
{
    private readonly ICreature _creature;

    private bool _used;

    public MagicShield(ICreature creature)
    {
        _creature = creature;
        _used = false;
    }

    private MagicShield(bool used, ICreature creature)
    {
        _used = used;
        _creature = creature;
    }

    public Health Health => _creature.Health;

    public Damage Damage => _creature.Damage;

    public void UpdateHealth(Health health)
    {
        _creature.UpdateHealth(health);
    }

    public void UpdateDamage(Damage damage)
    {
        _creature.UpdateDamage(damage);
    }

    public void Attack(ICreature creature)
    {
        _creature.Attack(creature);
    }

    public void TakeDamage(Damage damage)
    {
        if (!_used)
        {
            _used = true;
            return;
        }

        _creature.TakeDamage(damage);
    }

    public ICreature Clone()
    {
        return new MagicShield(_used, _creature.Clone());
    }
}
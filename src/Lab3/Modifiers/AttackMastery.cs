using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class AttackMastery : ICreature
{
    private readonly ICreature _creature;

    public AttackMastery(ICreature creature)
    {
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
        if (creature.Health > new Health(0))
        {
            _creature.Attack(creature);
        }
    }

    public void TakeDamage(Damage damage)
    {
        _creature.TakeDamage(damage);
    }

    public ICreature Clone()
    {
        return new AttackMastery(_creature.Clone());
    }
}
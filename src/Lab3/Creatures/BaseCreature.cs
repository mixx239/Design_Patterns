using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public abstract class BaseCreature : ICreature
{
    public Health Health { get; protected set; }

    public Damage Damage { get; protected set; }

    protected BaseCreature(Damage damage, Health health)
    {
        Health = health;
        Damage = damage;
    }

    public void UpdateHealth(Health health)
    {
        Health = health;
    }

    public void UpdateDamage(Damage damage)
    {
        Damage = damage;
    }

    public virtual void Attack(ICreature creature)
    {
        creature.TakeDamage(Damage);
    }

    public virtual void TakeDamage(Damage damage)
    {
        Health -= new Health(damage.Value);
    }

    public abstract ICreature Clone();
}
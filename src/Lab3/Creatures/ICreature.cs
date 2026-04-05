using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreature
{
    Health Health { get; }

    Damage Damage { get; }

    void UpdateHealth(Health health);

    void UpdateDamage(Damage damage);

    void Attack(ICreature creature);

    void TakeDamage(Damage damage);

    ICreature Clone();
}
using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class ImmortalHorrorCreature : BaseCreature
{
    private bool _isKilled;

    public ImmortalHorrorCreature(Damage damage, Health health) : base(damage, health) { }

    private ImmortalHorrorCreature(bool isKilled, Damage damage, Health health) : base(damage, health)
    {
        _isKilled = isKilled;
    }

    public override void TakeDamage(Damage damage)
    {
        base.TakeDamage(damage);
        if (!(Health > new Health(0)) && !_isKilled)
        {
            _isKilled = true;
            Health = new Health(1);
        }
    }

    public override ICreature Clone()
    {
        return new ImmortalHorrorCreature(_isKilled, Damage, Health);
    }
}
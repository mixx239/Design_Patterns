using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;

public class AmuletMasterDirector : ICreatureDirector
{
    private const int AmuletMasterDamage = 5;
    private const int AmuletMasterHealth = 2;

    public ICreatureBuilder Direct()
    {
        return CreatureBuilder.Create(new AmuletMasterFactory())
            .WithDamage(new Damage(AmuletMasterDamage))
            .WithHealth(new Health(AmuletMasterHealth))
            .AddModifier(new MagicShieldFactory())
            .AddModifier(new AttackMasteryFactory());
    }
}
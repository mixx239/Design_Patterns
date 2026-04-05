using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;

public class ChestMimicDirector : ICreatureDirector
{
    private const int ChestMimicDamage = 1;
    private const int ChestMimicHealth = 1;

    public ICreatureBuilder Direct()
    {
        return CreatureBuilder.Create(new ChestMimicFactory())
            .WithDamage(new Damage(ChestMimicDamage))
            .WithHealth(new Health(ChestMimicHealth));
    }
}
using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;

public class AngryFighterDirector : ICreatureDirector
{
    private const int AngryFighterDamage = 1;
    private const int AngryFighterHealth = 6;

    public ICreatureBuilder Direct()
    {
        return CreatureBuilder.Create(new AngryFighterFactory())
            .WithDamage(new Damage(AngryFighterDamage))
            .WithHealth(new Health(AngryFighterHealth));
    }
}
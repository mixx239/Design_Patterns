using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;

public class ImmortalHorrorDirector : ICreatureDirector
{
    private const int ImmortalHorrorDamage = 4;
    private const int ImmortalHorrorHealth = 4;

    public ICreatureBuilder Direct()
    {
        return CreatureBuilder.Create(new ImmortalFighterFactory())
            .WithDamage(new Damage(ImmortalHorrorDamage))
            .WithHealth(new Health(ImmortalHorrorHealth));
    }
}
using Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ICreatureFactories;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;

public class BattleAnalystDirector : ICreatureDirector
{
    private const int BattleAnalystDamage = 2;
    private const int BattleAnalystHealth = 4;

    public ICreatureBuilder Direct()
    {
        return CreatureBuilder.Create(new BattleAnalystFactory())
            .WithDamage(new Damage(BattleAnalystDamage))
            .WithHealth(new Health(BattleAnalystHealth));
    }
}
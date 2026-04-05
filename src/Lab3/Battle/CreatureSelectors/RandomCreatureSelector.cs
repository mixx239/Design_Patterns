using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.Battle.CreatureSelectors;

public class RandomCreatureSelector : ICreatureSelector
{
    public ICreature SelectCreature(IReadOnlyList<ICreature> attackingCreatures)
    {
        int index = RandomNumberGenerator.GetInt32(attackingCreatures.Count);
        return attackingCreatures[index];
    }
}
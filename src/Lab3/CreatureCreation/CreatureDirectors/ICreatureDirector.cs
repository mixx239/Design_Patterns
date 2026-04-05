using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureBuilders;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;

public interface ICreatureDirector
{
    ICreatureBuilder Direct();
}
using Itmo.ObjectOrientedProgramming.Lab3.Battle.CreatureSelectors;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;
using Itmo.ObjectOrientedProgramming.Lab3.PlayerBoards;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class PlayerBoardTests
{
    [Fact]
    public void PlayerBoard_Failure_EighthCreatureNotAdded()
    {
        // Arrange
        var boardBuilder = new PlayerBoardBuilder();
        var director = new AngryFighterDirector();

        // Act
        for (int i = 0; i < 7; ++i)
        {
            boardBuilder.WithCreature(director.Direct().Build());
        }

        boardBuilder.WithCreatureSelector(new RandomCreatureSelector());

        // Assert
        Assert.Throws<ArgumentException>(() => boardBuilder.WithCreature(director.Direct().Build()));
    }
}
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class ModifiersTests
{
    [Fact]
    public void MagicShield_Success_FirstHitMissed()
    {
        // Arrange
        ICreature target = new BattleAnalystDirector().Direct().Build();
        var magicShieldFactory = new MagicShieldFactory();
        target = magicShieldFactory.Create(target);
        ICreature attacker = new BattleAnalystDirector().Direct().Build();

        // Act
        attacker.Attack(target);

        // Assert
        Assert.Equal(4, target.Health.Value);
    }

    [Fact]
    public void AttackMastery_Success_AttackedTwoTimes()
    {
        // Arrange
        ICreature attacker = new BattleAnalystDirector().Direct().Build();
        var attackMasteryFactory = new AttackMasteryFactory();
        attacker = attackMasteryFactory.Create(attacker);
        ICreature target = new BattleAnalystDirector().Direct().Build();

        // Act
        attacker.Attack(target);

        // Assert
        Assert.Equal(0, target.Health.Value);
    }
}
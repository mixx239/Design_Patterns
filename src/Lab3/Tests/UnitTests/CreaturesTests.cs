using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class CreaturesTests
{
    [Fact]
    public void BattleAnalystAttacks_Success_DamageIncreased()
    {
        // Arrange
        ICreature battleAnalyst = new BattleAnalystDirector().Direct().Build();
        ICreature target = new BattleAnalystDirector().Direct().Build();

        // Act
        battleAnalyst.Attack(target);

        // Assert
        Assert.Equal(4, battleAnalyst.Damage.Value);
        Assert.Equal(0, target.Health.Value);
    }

    [Fact]
    public void AngryFighterDefends_Success_DoubledDamage()
    {
        // Arrange
        ICreature angryFighter = new AngryFighterDirector().Direct().Build();
        ICreature attacker = new AngryFighterDirector().Direct().Build();

        // Act
        attacker.Attack(angryFighter);

        // Assert
        Assert.Equal(2, angryFighter.Damage.Value);
    }

    [Fact]
    public void ChestMimicAttacks_Success_UpdatedHealthAndDamage()
    {
        // Arrange
        ICreature chestMimic = new ChestMimicDirector().Direct().Build();
        ICreature target = new BattleAnalystDirector().Direct().Build();

        // Act
        chestMimic.Attack(target);

        // Assert
        Assert.Equal(2, chestMimic.Damage.Value);
        Assert.Equal(4, chestMimic.Health.Value);
    }

    [Fact]
    public void ImmortalHorrorDied_Success_SurvivedOnce()
    {
        // Arrange
        ICreature immortalHorror = new ImmortalHorrorDirector().Direct().Build();
        ICreature attacker = new AngryFighterDirector().Direct().Build();

        // Act
        attacker.Attack(immortalHorror);
        attacker.Attack(immortalHorror);
        attacker.Attack(immortalHorror);
        attacker.Attack(immortalHorror);

        // Assert
        Assert.Equal(1, immortalHorror.Health.Value);

        // Act
        attacker.Attack(immortalHorror);

        // Assert
        Assert.Equal(0, immortalHorror.Health.Value);
    }

    [Fact]
    public void AmuletMaster_Success_HasModifiers()
    {
        // Arrange
        ICreature amuletMaster = new AmuletMasterDirector().Direct().Build();
        ICreature target = new BattleAnalystDirector().Direct().Build();

        // Act
        target.Attack(amuletMaster);
        target.Attack(amuletMaster);

        // Assert
        Assert.Equal(4, target.Health.Value);
    }
}
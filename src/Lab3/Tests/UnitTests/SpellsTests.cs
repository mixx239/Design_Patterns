using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.UnitTests;

public class SpellsTests
{
    [Fact]
    public void StrengthPotion_Success_IncreasedDamage()
    {
        // Arrange
        ICreature creature = new BattleAnalystDirector().Direct().Build();
        var strengthPotion = new StrengthPotion();

        // Act
        creature = strengthPotion.Apply(creature);

        // Assert
        Assert.Equal(7, creature.Damage.Value);
    }

    [Fact]
    public void EndurancePotion_Success_IncreasedHealth()
    {
        // Arrange
        ICreature creature = new BattleAnalystDirector().Direct().Build();
        var endurancePotion = new EndurancePotion();

        // Act
        creature = endurancePotion.Apply(creature);

        // Assert
        Assert.Equal(9, creature.Health.Value);
    }

    [Fact]
    public void ProtectionAmulet_Success_AppliedMagicShield()
    {
        // Arrange
        ICreature target = new BattleAnalystDirector().Direct().Build();

        var protectionAmulet = new ProtectionAmulet();
        ICreature attacker = new BattleAnalystDirector().Direct().Build();

        // Act
        target = protectionAmulet.Apply(target);
        attacker.Attack(target);

        // Assert
        Assert.Equal(4, target.Health.Value);
    }

    [Fact]
    public void MagicMirror_Success_SwappedHealthDamage()
    {
        // Arrange
        ICreature creature = new BattleAnalystDirector().Direct().Build();

        var magicMirror = new MagicMirror();

        // Act
        creature = magicMirror.Apply(creature);

        // Assert
        Assert.Equal(4, creature.Damage.Value);
        Assert.Equal(2, creature.Health.Value);
    }
}
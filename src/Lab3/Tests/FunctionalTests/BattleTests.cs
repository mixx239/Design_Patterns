using Itmo.ObjectOrientedProgramming.Lab3.Battle;
using Itmo.ObjectOrientedProgramming.Lab3.Battle.CreatureSelectors;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureCreation.CreatureDirectors;
using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers.ModifierFactories;
using Itmo.ObjectOrientedProgramming.Lab3.PlayerBoards;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.FunctionalTests;

public class BattleTests
{
    [Fact]
    public void OneOnOneBattle_Success_RightWon()
    {
        // Arrange
        var leftPlayer = new PlayerBoardBuilder();
        var rightPlayer = new PlayerBoardBuilder();
        var angryFighterDirector = new AngryFighterDirector();

        leftPlayer.WithCreature(angryFighterDirector.Direct().Build())
            .WithCreatureSelector(new RandomCreatureSelector());
        rightPlayer.WithCreature(angryFighterDirector.Direct().Build())
            .WithCreatureSelector(new RandomCreatureSelector());

        PlayerBoard left = leftPlayer.Build();
        PlayerBoard right = rightPlayer.Build();

        var battleEngine = new BattleEngine(left, right);

        // Act
        BattleResult result = battleEngine.StartBattle();

        // Assert
        Assert.IsType<BattleResult.RightWon>(result);
    }

    [Fact]
    public void ThreeOnTwoBattleWithModifiersWithSpells_Success_RightWon()
    {
        // Arrange
        var leftPlayer = new PlayerBoardBuilder();
        var rightPlayer = new PlayerBoardBuilder();
        var angryFighterDirector = new AngryFighterDirector();
        var chestMimicDirector = new ChestMimicDirector();
        var immortalHorrorDirector = new ImmortalHorrorDirector();
        var battleAnalystDirector = new BattleAnalystDirector();

        leftPlayer.WithCreature(chestMimicDirector.Direct().AddModifier(new MagicShieldFactory()).Build())
            .WithCreature(angryFighterDirector.Direct().Build())
            .WithCreature(immortalHorrorDirector.Direct().Build())
            .WithCreatureSelector(new InOrderCreatureSelector());

        ICreature rightImmortalHorror = immortalHorrorDirector.Direct().Build();
        ICreature rightBattleAnalyst = battleAnalystDirector.Direct().AddModifier(new AttackMasteryFactory()).Build();

        rightPlayer.WithCreature(rightImmortalHorror)
            .WithCreature(rightBattleAnalyst)
            .WithCreatureSelector(new InOrderCreatureSelector());

        PlayerBoard left = leftPlayer.Build();
        PlayerBoard right = rightPlayer.Build();

        right.ApplySpell(rightBattleAnalyst, new EndurancePotion());
        right.ApplySpell(rightImmortalHorror, new ProtectionAmulet());

        var battleEngine = new BattleEngine(left, right);

        // Act
        BattleResult result = battleEngine.StartBattle();

        // Assert
        Assert.IsType<BattleResult.RightWon>(result);
    }
}
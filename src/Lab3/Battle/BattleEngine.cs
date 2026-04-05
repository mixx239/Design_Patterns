using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.PlayerBoards;

namespace Itmo.ObjectOrientedProgramming.Lab3.Battle;

public class BattleEngine
{
    private const int MaxTurnsCount = 10000;

    private readonly PlayerBoard _leftPlayer;

    private readonly PlayerBoard _rightPlayer;

    public BattleEngine(PlayerBoard leftPlayer, PlayerBoard rightPlayer)
    {
        _leftPlayer = leftPlayer.Clone();
        _rightPlayer = rightPlayer.Clone();
    }

    public BattleResult StartBattle()
    {
        bool isLeftTurn = true;
        for (int i = 0; i < MaxTurnsCount; i++)
        {
            ICreature? attacker =
                isLeftTurn ? _leftPlayer.GetAttacker() : _rightPlayer.GetAttacker();
            ICreature? defender =
                isLeftTurn ? _rightPlayer.GetDefender() : _leftPlayer.GetDefender();

            if (attacker == null && defender == null)
            {
                return new BattleResult.Draw();
            }

            if (attacker == null)
            {
                isLeftTurn = !isLeftTurn;
                continue;
            }

            if (defender == null)
            {
                return isLeftTurn ? new BattleResult.LeftWon() : new BattleResult.RightWon();
            }

            attacker.Attack(defender);

            isLeftTurn = !isLeftTurn;
        }

        return new BattleResult.Draw();
    }
}
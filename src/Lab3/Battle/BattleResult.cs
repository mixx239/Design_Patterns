namespace Itmo.ObjectOrientedProgramming.Lab3.Battle;

public abstract record BattleResult
{
    private BattleResult() { }

    public sealed record LeftWon : BattleResult;

    public sealed record RightWon : BattleResult;

    public sealed record Draw : BattleResult;
}
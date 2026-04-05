namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public abstract record MarkAsReadResult
{
    private MarkAsReadResult() { }

    public sealed record Success : MarkAsReadResult;

    public sealed record Fail : MarkAsReadResult;
}
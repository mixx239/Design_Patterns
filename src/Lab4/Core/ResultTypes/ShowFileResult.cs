namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record ShowFileResult
{
    private ShowFileResult() { }

    public sealed record Success(Stream File) : ShowFileResult;

    public sealed record Failure(string Error) : ShowFileResult;
}
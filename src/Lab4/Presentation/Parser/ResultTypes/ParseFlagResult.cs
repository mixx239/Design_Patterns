namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

public abstract record ParseFlagResult
{
    private ParseFlagResult() { }

    public sealed record Success() : ParseFlagResult;

    public sealed record Failure(string Error) : ParseFlagResult;
}
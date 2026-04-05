namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

public abstract record ParseResult
{
    private ParseResult() { }

    public sealed record Success(ICommandBuilder Builder) : ParseResult;

    public sealed record Failure(string Error) : ParseResult;
}
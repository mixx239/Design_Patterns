using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

public abstract record TokenizerResult
{
    private TokenizerResult() { }

    public sealed record Success(TokenIterator Iterator) : TokenizerResult;

    public sealed record Failure(string Error) : TokenizerResult;
}
namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record PathNormalizerResult
{
    private PathNormalizerResult() { }

    public sealed record Success(string Path) : PathNormalizerResult;

    public sealed record Failure(string Error) : PathNormalizerResult;
}
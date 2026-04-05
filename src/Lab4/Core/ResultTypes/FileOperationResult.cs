namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record FileOperationResult
{
    private FileOperationResult() { }

    public sealed record Success : FileOperationResult;

    public sealed record Failure(string Error) : FileOperationResult;
}
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileSystemComponents;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record GetComponentsResult
{
    private GetComponentsResult() { }

    public sealed record Success(IReadOnlyList<IFileSystemComponent> Components) : GetComponentsResult;

    public sealed record Failure(string Error) : GetComponentsResult;
}
using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeGotoCommand : ICommand
{
    private readonly string _rawPath;

    public TreeGotoCommand(string rowPath)
    {
        _rawPath = rowPath;
    }

    public CommandResult Execute(Context context)
    {
        if (context.FileSystem == null)
        {
            return new CommandResult.Failure("FileSystem does not exist");
        }

        PathNormalizerResult pathNormalizerResult =
            context.PathNormalizer.Normalize("/", context.CurrentPath, _rawPath);

        if (pathNormalizerResult is PathNormalizerResult.Failure pathNormalizerFailure)
        {
            return new CommandResult.Failure(pathNormalizerFailure.Error);
        }

        string normalizedPath = ((PathNormalizerResult.Success)pathNormalizerResult).Path;

        PathNormalizerResult realPathNormalizerResult = context.GetRealPath(normalizedPath);
        if (realPathNormalizerResult is PathNormalizerResult.Failure realPathNormalizerFailure)
        {
            return new CommandResult.Failure(realPathNormalizerFailure.Error);
        }

        string realNormalizedPath = ((PathNormalizerResult.Success)realPathNormalizerResult).Path;

        if (!context.FileSystem.DirectoryExists(realNormalizedPath))
        {
            return new CommandResult.Failure("Directory does not exist");
        }

        context.UpdateCurrentPath(normalizedPath);

        return new CommandResult.Success();
    }
}
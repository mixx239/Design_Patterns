using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileDeleteCommand : ICommand
{
    private readonly string _rawPath;

    public FileDeleteCommand(string rawPath)
    {
        _rawPath = rawPath;
    }

    public CommandResult Execute(Context context)
    {
        if (context.FileSystem == null)
        {
            return new CommandResult.Failure("FileSystem does not exist");
        }

        PathNormalizerResult pathNormalizerResult = context.GetRealPath(_rawPath);

        if (pathNormalizerResult is PathNormalizerResult.Failure pathNormalizerFailure)
        {
            return new CommandResult.Failure(pathNormalizerFailure.Error);
        }

        string realNormalizedPath = ((PathNormalizerResult.Success)pathNormalizerResult).Path;

        if (!context.FileSystem.FileExists(realNormalizedPath))
        {
            return new CommandResult.Failure("File does not exist");
        }

        FileOperationResult deleteResult = context.FileSystem.DeleteFile(realNormalizedPath);

        if (deleteResult is FileOperationResult.Failure deleteFileFailure)
        {
            return new CommandResult.Failure(deleteFileFailure.Error);
        }

        return new CommandResult.Success();
    }
}
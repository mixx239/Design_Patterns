using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileRenameCommand : ICommand
{
    private readonly string _rawPath;
    private readonly string _name;

    public FileRenameCommand(string rawPath, string name)
    {
        _rawPath = rawPath;
        _name = name;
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

        FileOperationResult renameResult = context.FileSystem.RenameFile(realNormalizedPath, _name);
        if (renameResult is FileOperationResult.Failure renameFileFailure)
        {
            return new CommandResult.Failure(renameFileFailure.Error);
        }

        return new CommandResult.Success();
    }
}
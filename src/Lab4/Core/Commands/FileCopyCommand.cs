using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileCopyCommand : ICommand
{
    private readonly string _rawSourcePath;
    private readonly string _rawDestinationPath;

    public FileCopyCommand(string rawSourcePath, string rawDestinationPath)
    {
        _rawSourcePath = rawSourcePath;
        _rawDestinationPath = rawDestinationPath;
    }

    public CommandResult Execute(Context context)
    {
        if (context.FileSystem == null)
        {
            return new CommandResult.Failure("FileSystem does not exist");
        }

        PathNormalizerResult sourcePathNormalizerResult = context.GetRealPath(_rawSourcePath);
        PathNormalizerResult destinationPathNormalizerResult = context.GetRealPath(_rawDestinationPath);

        if (sourcePathNormalizerResult is PathNormalizerResult.Failure sourcePathNormalizerFailure)
        {
            return new CommandResult.Failure(sourcePathNormalizerFailure.Error);
        }

        if (destinationPathNormalizerResult is PathNormalizerResult.Failure destinationPathNormalizerFailure)
        {
            return new CommandResult.Failure(destinationPathNormalizerFailure.Error);
        }

        string realSourceNormalizedPath = ((PathNormalizerResult.Success)sourcePathNormalizerResult).Path;

        string realDestinationNormalizedPath = ((PathNormalizerResult.Success)destinationPathNormalizerResult).Path;

        if (!context.FileSystem.FileExists(realSourceNormalizedPath))
        {
            return new CommandResult.Failure("Source file does not exist");
        }

        if (!context.FileSystem.DirectoryExists(realDestinationNormalizedPath))
        {
            return new CommandResult.Failure("Destination directory does not exist");
        }

        FileOperationResult copyResult =
            context.FileSystem.CopyFile(realSourceNormalizedPath, realDestinationNormalizedPath);

        if (copyResult is FileOperationResult.Failure copyFailure)
        {
            return new CommandResult.Failure(copyFailure.Error);
        }

        return new CommandResult.Success();
    }
}
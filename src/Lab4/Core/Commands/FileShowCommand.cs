using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileShowCommand : ICommand
{
    private readonly string _rawPath;
    private readonly IOutput _output;

    public FileShowCommand(string rowPath, IOutput output)
    {
        _rawPath = rowPath;
        _output = output;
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

        ShowFileResult showFileResult = context.FileSystem.ShowFile(realNormalizedPath);

        if (showFileResult is ShowFileResult.Failure showFileFailure)
        {
            return new CommandResult.Failure(showFileFailure.Error);
        }

        var showFileSuccess = (ShowFileResult.Success)showFileResult;

        Stream file = showFileSuccess.File;
        using var reader = new StreamReader(file);

        string? text;
        while ((text = reader.ReadLine()) != null)
        {
            _output.WriteLine(text);
        }

        return new CommandResult.Success();
    }
}
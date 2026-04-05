using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ConnectCommand : ICommand
{
    private readonly string _connectionPath;
    private readonly IFileSystem _fileSystem;

    public ConnectCommand(string connectionPath, IFileSystem fileSystem)
    {
        _connectionPath = connectionPath;
        _fileSystem = fileSystem;
    }

    public CommandResult Execute(Context context)
    {
        context.Connect(_fileSystem, _connectionPath);
        return new CommandResult.Success();
    }
}
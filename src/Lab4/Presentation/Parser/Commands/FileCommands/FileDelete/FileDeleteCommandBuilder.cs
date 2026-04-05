using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileDelete;

public class FileDeleteCommandBuilder : IFileDeleteCommandBuilder
{
    private string? _path;

    public IFileDeleteCommandBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public ICommand Build()
    {
        if (_path == null)
        {
            throw new ArgumentException("file delete: path not set");
        }

        return new FileDeleteCommand(_path);
    }
}
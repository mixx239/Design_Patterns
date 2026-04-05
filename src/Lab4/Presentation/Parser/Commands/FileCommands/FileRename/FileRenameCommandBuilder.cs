using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileRename;

public class FileRenameCommandBuilder : IFileRenameCommandBuilder
{
    private string? _path;
    private string? _name;

    public IFileRenameCommandBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public IFileRenameCommandBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ICommand Build()
    {
        if (_path == null)
        {
            throw new ArgumentException("file delete: path not set");
        }

        if (_name == null)
        {
            throw new ArgumentException("file delete: name not set");
        }

        return new FileRenameCommand(_path, _name);
    }
}
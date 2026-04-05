using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.IO;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileShow;

public class FileShowCommandBuilder : IFileShowCommandBuilder
{
    private readonly IOutput defaultMode = new ConsoleOutput();
    private string? _path;
    private IOutput? _mode;

    public IFileShowCommandBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public IFileShowCommandBuilder WithMode(IOutput mode)
    {
        _mode = mode;
        return this;
    }

    public ICommand Build()
    {
        if (_path == null)
        {
            throw new ArgumentException("Path not set");
        }

        if (_mode == null)
        {
            return new FileShowCommand(_path, defaultMode);
        }

        return new FileShowCommand(_path, _mode);
    }
}
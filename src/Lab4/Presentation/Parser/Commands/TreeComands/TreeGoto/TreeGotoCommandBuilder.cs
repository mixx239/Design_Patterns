using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeGoto;

public class TreeGotoCommandBuilder : ITreeGotoCommandBuilder
{
    private string? _path;

    public ITreeGotoCommandBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public ICommand Build()
    {
        if (_path == null)
        {
            throw new ArgumentException("tree goto: path not set");
        }

        return new TreeGotoCommand(_path);
    }
}
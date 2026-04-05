using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeList;

public class TreeListCommandBuilder : ITreeListCommandBuilder
{
    private const int DefaultDepth = 1;

    private int? _depth;

    public ITreeListCommandBuilder WithDepth(int depth)
    {
        _depth = depth;
        return this;
    }

    public ICommand Build()
    {
        int depth = _depth ?? DefaultDepth;

        if (depth <= 0)
        {
            depth = DefaultDepth;
        }

        return new TreeListCommand(depth);
    }
}
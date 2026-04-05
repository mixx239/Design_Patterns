using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileSystemComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeListCommand : ICommand
{
    private readonly int _depth;

    public TreeListCommand(int depth)
    {
        _depth = depth;
    }

    public CommandResult Execute(Context context)
    {
        if (context.FileSystem == null)
        {
            return new CommandResult.Failure("FileSystem does not exist");
        }

        string realPath = context.GetRealCurrentPath();

        var root = new DirectoryComponent("/", realPath);

        var visitor = new FormattingVisitor(context.FileSystem, context.TreeFormattingSymbols, _depth);

        root.Accept(visitor);

        context.Output.WriteLine(visitor.GetResult());

        return new CommandResult.Success();
    }
}
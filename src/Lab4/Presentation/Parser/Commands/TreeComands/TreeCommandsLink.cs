using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands;

public class TreeCommandsLink : CommandParserLinkBase
{
    private const string CommandName = "tree";

    private readonly ICommandParserLink _treeChain;

    public TreeCommandsLink(ICommandParserLink treeChain)
    {
        _treeChain = treeChain;
    }

    public override ParseResult Parse(TokenIterator iterator)
    {
        if (!iterator.IsCurrentEqual(CommandName))
        {
            return CallNext(iterator);
        }

        if (!iterator.MoveNext())
        {
            return new ParseResult.Failure("tree: command type missing");
        }

        return _treeChain.Parse(iterator);
    }
}
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeList;

public class TreeListCommandLink : CommandParserLinkBase
{
    private const string CommandName = "list";

    private readonly IParameterParserLink _parametersChain;

    public TreeListCommandLink(IParameterParserLink parametersChain)
    {
        _parametersChain = parametersChain;
    }

    public override ParseResult Parse(TokenIterator iterator)
    {
        if (!iterator.IsCurrentEqual(CommandName))
        {
            return CallNext(iterator);
        }

        iterator.MoveNext();

        var builder = new TreeListCommandBuilder();

        return _parametersChain.Parse(iterator, builder);
    }
}
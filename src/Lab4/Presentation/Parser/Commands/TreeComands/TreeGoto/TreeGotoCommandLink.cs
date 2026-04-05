using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeGoto;

public class TreeGotoCommandLink : CommandParserLinkBase
{
    private const string CommandName = "goto";

    private readonly IParameterParserLink _parametersChain;

    public TreeGotoCommandLink(IParameterParserLink parametersChain)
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

        var builder = new TreeGotoCommandBuilder();

        return _parametersChain.Parse(iterator, builder);
    }
}
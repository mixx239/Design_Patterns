using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileMove;

public class FileMoveCommandLink : CommandParserLinkBase
{
    private const string CommandName = "move";

    private readonly IParameterParserLink _parametersChain;

    public FileMoveCommandLink(IParameterParserLink parametersChain)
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

        var builder = new FileMoveCommandBuilder();

        return _parametersChain.Parse(iterator, builder);
    }
}
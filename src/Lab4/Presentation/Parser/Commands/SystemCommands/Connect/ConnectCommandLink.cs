using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.SystemCommands.Connect;

public class ConnectCommandLink : CommandParserLinkBase
{
    private const string CommandName = "connect";

    private readonly IParameterParserLink _parametersChain;

    public ConnectCommandLink(IParameterParserLink parametersChain)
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

        var builder = new ConnectCommandBuilder();

        return _parametersChain.Parse(iterator, builder);
    }
}
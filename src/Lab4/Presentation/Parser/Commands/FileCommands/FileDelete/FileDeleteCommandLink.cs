using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileDelete;

public class FileDeleteCommandLink : CommandParserLinkBase
{
    private const string CommandName = "delete";

    private readonly IParameterParserLink _parametersChain;

    public FileDeleteCommandLink(IParameterParserLink parametersChain)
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

        var builder = new FileDeleteCommandBuilder();

        return _parametersChain.Parse(iterator, builder);
    }
}
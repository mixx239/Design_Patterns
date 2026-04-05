using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileCopy;

public class FileCopyCommandLink : CommandParserLinkBase
{
    private const string CommandName = "copy";

    private readonly IParameterParserLink _parametersChain;

    public FileCopyCommandLink(IParameterParserLink parametersChain)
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
        var builder = new FileCopyCommandBuilder();

        return _parametersChain.Parse(iterator, builder);
    }
}
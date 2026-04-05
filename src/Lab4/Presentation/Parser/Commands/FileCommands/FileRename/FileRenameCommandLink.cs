using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileRename;

public class FileRenameCommandLink : CommandParserLinkBase
{
    private const string CommandName = "rename";

    private readonly IParameterParserLink _parametersChain;

    public FileRenameCommandLink(IParameterParserLink parametersChain)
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
        var builder = new FileRenameCommandBuilder();

        return _parametersChain.Parse(iterator, builder);
    }
}
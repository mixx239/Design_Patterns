using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands;

public class FileCommandsLink : CommandParserLinkBase
{
    private const string CommandName = "file";

    private readonly ICommandParserLink _fileChain;

    public FileCommandsLink(ICommandParserLink fileChain)
    {
        _fileChain = fileChain;
    }

    public override ParseResult Parse(TokenIterator iterator)
    {
        if (!iterator.IsCurrentEqual(CommandName))
        {
            return CallNext(iterator);
        }

        if (!iterator.MoveNext())
        {
            return new ParseResult.Failure("file: command type missing");
        }

        return _fileChain.Parse(iterator);
    }
}
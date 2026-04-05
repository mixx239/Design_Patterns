using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileMove;

public class FileMoveDestinationPathParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IFileMoveCommandBuilder fileMoveCommandBuilder)
        {
            return new ParseResult.Failure("file move builder error");
        }

        if (iterator.IsEnd())
        {
            return new ParseResult.Failure("file move: destination path missing");
        }

        string destinationPath = iterator.Current();
        fileMoveCommandBuilder.WithDestinationPath(destinationPath);
        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
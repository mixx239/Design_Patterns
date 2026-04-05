using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileCopy;

public class FileCopyDestinationPathParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IFileCopyCommandBuilder fileCopyCommandBuilder)
        {
            return new ParseResult.Failure("file copy builder error");
        }

        if (iterator.IsEnd())
        {
            return new ParseResult.Failure("file copy: destination path missing");
        }

        string destinationPath = iterator.Current();
        fileCopyCommandBuilder.WithDestinationPath(destinationPath);
        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
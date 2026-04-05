using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileCopy;

public class FileCopySourcePathParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IFileCopyCommandBuilder fileCopyCommandBuilder)
        {
            return new ParseResult.Failure("file copy builder error");
        }

        if (iterator.IsEnd())
        {
            return new ParseResult.Failure("file copy: source path missing");
        }

        string sourcePath = iterator.Current();
        fileCopyCommandBuilder.WithSourcePath(sourcePath);
        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
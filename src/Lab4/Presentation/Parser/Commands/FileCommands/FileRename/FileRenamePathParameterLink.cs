using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileRename;

public class FileRenamePathParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (!iterator.MoveNext())
        {
            return new ParseResult.Failure("file rename: path missing");
        }

        if (commandBuilder is not IFileRenameCommandBuilder fileRenameCommandBuilder)
        {
            return new ParseResult.Failure("file rename builder error");
        }

        string path = iterator.Current();
        fileRenameCommandBuilder.WithPath(path);
        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
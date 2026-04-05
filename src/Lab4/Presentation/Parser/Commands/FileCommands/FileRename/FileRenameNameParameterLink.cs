using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileRename;

public class FileRenameNameParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (!iterator.MoveNext())
        {
            return new ParseResult.Failure("file rename: name missing");
        }

        if (commandBuilder is not IFileRenameCommandBuilder fileRenameCommandBuilder)
        {
            return new ParseResult.Failure("file rename builder error");
        }

        string name = iterator.Current();
        fileRenameCommandBuilder.WithName(name);
        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
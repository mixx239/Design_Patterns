using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileDelete;

public class FileDeletePathParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IFileDeleteCommandBuilder deleteCommandBuilder)
        {
            return new ParseResult.Failure("file delete builder error");
        }

        if (iterator.IsEnd())
        {
            return new ParseResult.Failure("file delete: path missing");
        }

        string path = iterator.Current();
        deleteCommandBuilder.WithPath(path);
        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
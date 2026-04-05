using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileShow;

public class FileShowPathParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IFileShowCommandBuilder showCommandBuilder)
        {
            return new ParseResult.Failure("file show builder error");
        }

        if (iterator.IsEnd())
        {
            return new ParseResult.Failure("file show: path missing");
        }

        string path = iterator.Current();

        showCommandBuilder.WithPath(path);

        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
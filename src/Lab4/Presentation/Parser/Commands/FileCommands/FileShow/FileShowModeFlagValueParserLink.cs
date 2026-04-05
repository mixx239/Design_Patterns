using Itmo.ObjectOrientedProgramming.Lab4.Presentation.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileShow;

public class FileShowModeFlagValueParserLink : FlagValueParserLinkBase
{
    private const string FlagValue = "console";

    public override ParseFlagResult Parse(string flagValue, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IFileShowCommandBuilder fileShowCommandBuilder)
        {
            return new ParseFlagResult.Failure("file show builder error");
        }

        if (string.Equals(flagValue, FlagValue, StringComparison.OrdinalIgnoreCase))
        {
            fileShowCommandBuilder.WithMode(new ConsoleOutput());
            return new ParseFlagResult.Success();
        }

        return CallNext(flagValue, commandBuilder);
    }
}
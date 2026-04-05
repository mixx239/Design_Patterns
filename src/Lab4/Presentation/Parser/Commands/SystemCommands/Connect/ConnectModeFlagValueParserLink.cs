using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.SystemCommands.Connect;

public class ConnectModeFlagValueParserLink : FlagValueParserLinkBase
{
    private const string FlagValue = "local";

    public override ParseFlagResult Parse(string flagValue, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IConnectCommandBuilder connectCommandBuilder)
        {
            return new ParseFlagResult.Failure("connect builder error");
        }

        if (string.Equals(flagValue, FlagValue, StringComparison.OrdinalIgnoreCase))
        {
            connectCommandBuilder.WithMode(new LocalFileSystem());
            return new ParseFlagResult.Success();
        }

        return CallNext(flagValue, commandBuilder);
    }
}
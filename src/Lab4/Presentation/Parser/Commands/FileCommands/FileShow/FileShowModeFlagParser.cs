using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileShow;

public class FileShowModeFlagParser : IFlagParser
{
    private const string FlagName = "-m";

    private readonly IFlagValueParserLink _flagsValueChain;

    public FileShowModeFlagParser(IFlagValueParserLink flagsValueChain)
    {
        _flagsValueChain = flagsValueChain;
    }

    public bool CanParseFlag(string token)
    {
        return string.Equals(token, FlagName, StringComparison.OrdinalIgnoreCase);
    }

    public ParseFlagResult ParseFlag(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (!iterator.MoveNext())
        {
            return new ParseFlagResult.Failure("file show: -m value missing");
        }

        return _flagsValueChain.Parse(iterator.Current(), commandBuilder);
    }
}
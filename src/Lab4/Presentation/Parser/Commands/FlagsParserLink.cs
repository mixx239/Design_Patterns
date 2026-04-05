using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands;

public class FlagsParserLink : ParameterParserLinkBase
{
    private readonly IReadOnlyList<IFlagParser> _flagParsers;

    public FlagsParserLink(IReadOnlyList<IFlagParser> flagParsers)
    {
        _flagParsers = flagParsers;
    }

    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        while (!iterator.IsEnd())
        {
            IFlagParser? parser = _flagParsers.FirstOrDefault(parser => parser.CanParseFlag(iterator.Current()));

            if (parser == null)
            {
                return new ParseResult.Failure($"Unexpected flag '{iterator.Current()}'");
            }

            ParseFlagResult parseFlagResult = parser.ParseFlag(iterator, commandBuilder);

            if (parseFlagResult is ParseFlagResult.Failure parseFlagFailure)
            {
                return new ParseResult.Failure(parseFlagFailure.Error);
            }

            iterator.MoveNext();
        }

        return new ParseResult.Success(commandBuilder);
    }
}
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public interface IFlagValueParserLink
{
    IFlagValueParserLink AddNext(IFlagValueParserLink link);

    ParseFlagResult Parse(string flagValue, ICommandBuilder commandBuilder);
}
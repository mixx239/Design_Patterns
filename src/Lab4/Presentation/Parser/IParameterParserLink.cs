using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public interface IParameterParserLink
{
    IParameterParserLink AddNext(IParameterParserLink link);

    ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder);
}
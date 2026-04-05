using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public interface ICommandParserLink
{
    ICommandParserLink AddNext(ICommandParserLink link);

    ParseResult Parse(TokenIterator iterator);
}
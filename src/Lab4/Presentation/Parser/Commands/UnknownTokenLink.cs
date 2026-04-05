using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands;

public class UnknownTokenLink : CommandParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator)
    {
        return new ParseResult.Failure($"unknown token '{iterator.Current()}'");
    }
}
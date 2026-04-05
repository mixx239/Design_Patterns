using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands;

public abstract class CommandParserLinkBase : ICommandParserLink
{
    private ICommandParserLink? _next;

    public abstract ParseResult Parse(TokenIterator iterator);

    public ICommandParserLink AddNext(ICommandParserLink link)
    {
        if (_next == null)
        {
            _next = link;
        }
        else
        {
            _next.AddNext(link);
        }

        return this;
    }

    protected ParseResult CallNext(TokenIterator iterator)
    {
        if (_next == null)
        {
            return new ParseResult.Failure("Chain missing terminal link");
        }

        return _next.Parse(iterator);
    }
}
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands;

public abstract class ParameterParserLinkBase : IParameterParserLink
{
    private IParameterParserLink? _next;

    public abstract ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder);

    public IParameterParserLink AddNext(IParameterParserLink link)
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

    protected ParseResult CallNext(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (_next == null)
        {
            if (!iterator.IsEnd())
            {
                return new ParseResult.Failure($"Unexpected argument '{iterator.Current()}'");
            }

            return new ParseResult.Success(commandBuilder);
        }

        return _next.Parse(iterator, commandBuilder);
    }
}
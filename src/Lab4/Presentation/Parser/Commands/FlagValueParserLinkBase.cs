using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands;

public abstract class FlagValueParserLinkBase : IFlagValueParserLink
{
    private IFlagValueParserLink? _next;

    public abstract ParseFlagResult Parse(string flagValue, ICommandBuilder commandBuilder);

    public IFlagValueParserLink AddNext(IFlagValueParserLink link)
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

    protected ParseFlagResult CallNext(string flagValue, ICommandBuilder commandBuilder)
    {
        if (_next == null)
        {
            return new ParseFlagResult.Failure($"Unexpected flag value '{flagValue}'");
        }

        return _next.Parse(flagValue, commandBuilder);
    }
}
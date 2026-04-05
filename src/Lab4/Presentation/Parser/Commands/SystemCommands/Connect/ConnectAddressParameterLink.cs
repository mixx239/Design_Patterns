using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.SystemCommands.Connect;

public class ConnectAddressParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not IConnectCommandBuilder connectCommandBuilder)
        {
            return new ParseResult.Failure("connect builder error");
        }

        if (iterator.IsEnd())
        {
            return new ParseResult.Failure("connect: address missing");
        }

        string address = iterator.Current();
        connectCommandBuilder.WithAddress(address);

        iterator.MoveNext();
        return CallNext(iterator, commandBuilder);
    }
}
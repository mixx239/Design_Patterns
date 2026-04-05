using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public interface IFlagParser
{
    bool CanParseFlag(string token);

    ParseFlagResult ParseFlag(TokenIterator iterator, ICommandBuilder commandBuilder);
}
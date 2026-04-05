using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeList;

public class TreeListDepthFlagParser : IFlagParser
{
    private const string FlagName = "-d";

    public bool CanParseFlag(string token)
    {
        return string.Equals(token, FlagName, StringComparison.OrdinalIgnoreCase);
    }

    public ParseFlagResult ParseFlag(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (!iterator.MoveNext())
        {
            return new ParseFlagResult.Failure("tree list: -d value missing");
        }

        if (commandBuilder is not ITreeListCommandBuilder treeListCommandBuilder)
        {
            return new ParseFlagResult.Failure("tree list builder error");
        }

        string stringDepth = iterator.Current();

        if (!int.TryParse(stringDepth, out int depth))
        {
            return new ParseFlagResult.Failure("tree list: depth must be an integer");
        }

        treeListCommandBuilder.WithDepth(depth);
        iterator.MoveNext();

        return new ParseFlagResult.Success();
    }
}
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeGoto;

public class TreeGotoPathParameterLink : ParameterParserLinkBase
{
    public override ParseResult Parse(TokenIterator iterator, ICommandBuilder commandBuilder)
    {
        if (commandBuilder is not ITreeGotoCommandBuilder treeGotoCommandBuilder)
        {
            return new ParseResult.Failure("tree goto builder error");
        }

        if (iterator.IsEnd())
        {
            return new ParseResult.Failure("tree goto: path missing");
        }

        string path = iterator.Current();
        treeGotoCommandBuilder.WithPath(path);
        iterator.MoveNext();

        return CallNext(iterator, commandBuilder);
    }
}
namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Formatting;

public class TreeFormattingSymbolsDirector
{
    public TreeFormattingSymbolsBuilder Direct()
    {
        return new TreeFormattingSymbolsBuilder()
            .WithIndentSymbol("    ")
            .WithFileSymbol("-")
            .WithDirectorySymbol("---");
    }
}
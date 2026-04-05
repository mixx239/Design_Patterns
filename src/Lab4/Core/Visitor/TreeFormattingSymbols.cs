namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

public class TreeFormattingSymbols
{
    public string IndentSymbol { get; }

    public string FileSymbol { get; }

    public string DirectorySymbol { get; }

    public TreeFormattingSymbols(string indentSymbol, string fileSymbol, string directorySymbol)
    {
        IndentSymbol = indentSymbol;
        FileSymbol = fileSymbol;
        DirectorySymbol = directorySymbol;
    }
}
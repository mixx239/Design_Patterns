using Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Formatting;

public class TreeFormattingSymbolsBuilder
{
    private string? _indentSymbol;

    private string? _fileSymbol;

    private string? _directorySymbol;

    public TreeFormattingSymbolsBuilder WithIndentSymbol(string indentSymbol)
    {
        _indentSymbol = indentSymbol;
        return this;
    }

    public TreeFormattingSymbolsBuilder WithFileSymbol(string fileSymbol)
    {
        _fileSymbol = fileSymbol;
        return this;
    }

    public TreeFormattingSymbolsBuilder WithDirectorySymbol(string directorySymbol)
    {
        _directorySymbol = directorySymbol;
        return this;
    }

    public TreeFormattingSymbols Build()
    {
        if (_indentSymbol == null || _fileSymbol == null || _directorySymbol == null)
        {
            throw new ArgumentException("Formatting symbols cannot be null");
        }

        return new TreeFormattingSymbols(_indentSymbol, _fileSymbol, _directorySymbol);
    }
}
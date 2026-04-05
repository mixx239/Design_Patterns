using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileSystemComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

public class FormattingVisitor : IFileSystemComponentVisitor
{
    private readonly IFileSystem _fileSystem;

    private readonly TreeFormattingSymbols _symbols;

    private readonly int _depth;

    private readonly StringBuilder _builder = new();

    private int _currentDepth;

    public FormattingVisitor(IFileSystem fileSystem, TreeFormattingSymbols symbols, int depth)
    {
        _fileSystem = fileSystem;
        _symbols = symbols;
        _depth = depth;
    }

    public void Visit(FileComponent component)
    {
        AppendIndentSymbols();
        _builder.Append(_symbols.FileSymbol);
        _builder.AppendLine(component.Name);
    }

    public void Visit(DirectoryComponent component)
    {
        AppendIndentSymbols();
        _builder.Append(_symbols.DirectorySymbol);
        _builder.AppendLine(component.Name);

        if (_currentDepth >= _depth)
        {
            return;
        }

        ++_currentDepth;

        GetComponentsResult getComponentsResult = _fileSystem.GetComponents(component.Path);

        if (getComponentsResult is GetComponentsResult.Failure getComponentsFailure)
        {
            AppendIndentSymbols();
            _builder.Append(getComponentsFailure.Error);
        }
        else
        {
            var components = (GetComponentsResult.Success)getComponentsResult;
            foreach (IFileSystemComponent child in components.Components)
            {
                child.Accept(this);
            }
        }

        --_currentDepth;
    }

    public string GetResult()
    {
        return _builder.ToString();
    }

    private void AppendIndentSymbols()
    {
        for (int i = 0; i < _currentDepth; i++)
        {
            _builder.Append(_symbols.IndentSymbol);
        }
    }
}
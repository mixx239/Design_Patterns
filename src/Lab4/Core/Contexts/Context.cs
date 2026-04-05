using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ConnectionStates;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.PathNormalizers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;

public class Context
{
    private IConnectionState _state;

    private string _connectionPath;

    public IFileSystem? FileSystem { get; private set; }

    public string CurrentPath { get; private set; }

    public IOutput Output { get; }

    public TreeFormattingSymbols TreeFormattingSymbols { get; }

    public PathNormalizer PathNormalizer { get; }

    public Context(IOutput output, TreeFormattingSymbols treeFormattingSymbols, PathNormalizer pathNormalizer)
    {
        Output = output;
        TreeFormattingSymbols = treeFormattingSymbols;
        PathNormalizer = pathNormalizer;
        _state = new DisconnectedState();
        CurrentPath = "/";
        _connectionPath = "/";
    }

    public void Connect(IFileSystem fileSystem, string connectionPath)
    {
        _state = new ConnectedState();
        FileSystem = fileSystem;
        _connectionPath = connectionPath;
    }

    public void Disconnect()
    {
        _state = new DisconnectedState();
        FileSystem = null;
    }

    public CommandResult InvokeCommand(ICommand command)
    {
        return _state.InvokeCommand(command, this);
    }

    public void UpdateCurrentPath(string path)
    {
        CurrentPath = path;
    }

    public string GetRealCurrentPath()
    {
        return _connectionPath + CurrentPath;
    }

    public PathNormalizerResult GetRealPath(string path)
    {
        return PathNormalizer.Normalize(_connectionPath, CurrentPath, path);
    }
}
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.SystemCommands.Connect;

public class ConnectCommandBuilder : IConnectCommandBuilder
{
    private readonly IFileSystem defaultMode = new LocalFileSystem();

    private string? _address;
    private IFileSystem? _mode;

    public IConnectCommandBuilder WithAddress(string address)
    {
        _address = address;
        return this;
    }

    public IConnectCommandBuilder WithMode(IFileSystem mode)
    {
        _mode = mode;
        return this;
    }

    public ICommand Build()
    {
        if (_address == null)
        {
            throw new ArgumentException("Address not set");
        }

        if (_mode == null)
        {
            return new ConnectCommand(_address, defaultMode);
        }

        return new ConnectCommand(_address, _mode);
    }
}
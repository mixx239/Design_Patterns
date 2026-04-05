using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.SystemCommands.Connect;

public interface IConnectCommandBuilder : ICommandBuilder
{
    IConnectCommandBuilder WithAddress(string address);

    IConnectCommandBuilder WithMode(IFileSystem mode);
}
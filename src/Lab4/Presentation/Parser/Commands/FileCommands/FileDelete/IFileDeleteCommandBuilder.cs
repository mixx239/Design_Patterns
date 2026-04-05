namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileDelete;

public interface IFileDeleteCommandBuilder : ICommandBuilder
{
    IFileDeleteCommandBuilder WithPath(string path);
}
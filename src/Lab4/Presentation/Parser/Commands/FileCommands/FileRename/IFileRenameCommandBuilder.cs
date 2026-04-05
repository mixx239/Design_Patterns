namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileRename;

public interface IFileRenameCommandBuilder : ICommandBuilder
{
    IFileRenameCommandBuilder WithPath(string path);

    IFileRenameCommandBuilder WithName(string name);
}
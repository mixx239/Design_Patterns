namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileCopy;

public interface IFileCopyCommandBuilder : ICommandBuilder
{
    IFileCopyCommandBuilder WithSourcePath(string sourcePath);

    IFileCopyCommandBuilder WithDestinationPath(string destinationPath);
}
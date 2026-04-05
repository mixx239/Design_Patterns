namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileMove;

public interface IFileMoveCommandBuilder : ICommandBuilder
{
    IFileMoveCommandBuilder WithSourcePath(string sourcePath);

    IFileMoveCommandBuilder WithDestinationPath(string destinationPath);
}
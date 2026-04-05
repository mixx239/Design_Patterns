using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileMove;

public class FileMoveCommandBuilder : IFileMoveCommandBuilder
{
    private string? _sourcePath;

    private string? _destinationPath;

    public IFileMoveCommandBuilder WithSourcePath(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }

    public IFileMoveCommandBuilder WithDestinationPath(string destinationPath)
    {
        _destinationPath = destinationPath;
        return this;
    }

    public ICommand Build()
    {
        if (_sourcePath == null)
        {
            throw new ArgumentException("file move: source path not set");
        }

        if (_destinationPath == null)
        {
            throw new ArgumentException("file move: destination path not set");
        }

        return new FileMoveCommand(_sourcePath, _destinationPath);
    }
}
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileCopy;

public class FileCopyCommandBuilder : IFileCopyCommandBuilder
{
    private string? _sourcePath;

    private string? _destinationPath;

    public IFileCopyCommandBuilder WithSourcePath(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }

    public IFileCopyCommandBuilder WithDestinationPath(string destinationPath)
    {
        _destinationPath = destinationPath;
        return this;
    }

    public ICommand Build()
    {
        if (_sourcePath == null)
        {
            throw new ArgumentException("file copy: source path not set");
        }

        if (_destinationPath == null)
        {
            throw new ArgumentException("file copy: destination path not set");
        }

        return new FileCopyCommand(_sourcePath, _destinationPath);
    }
}
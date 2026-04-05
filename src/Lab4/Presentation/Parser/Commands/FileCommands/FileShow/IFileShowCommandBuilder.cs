using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileShow;

public interface IFileShowCommandBuilder : ICommandBuilder
{
    IFileShowCommandBuilder WithPath(string path);

    IFileShowCommandBuilder WithMode(IOutput mode);
}
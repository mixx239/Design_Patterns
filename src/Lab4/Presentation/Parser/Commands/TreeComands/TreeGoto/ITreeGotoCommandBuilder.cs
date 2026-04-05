namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeGoto;

public interface ITreeGotoCommandBuilder : ICommandBuilder
{
    ITreeGotoCommandBuilder WithPath(string path);
}
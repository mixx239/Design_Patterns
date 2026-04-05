namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeList;

public interface ITreeListCommandBuilder : ICommandBuilder
{
    ITreeListCommandBuilder WithDepth(int depth);
}
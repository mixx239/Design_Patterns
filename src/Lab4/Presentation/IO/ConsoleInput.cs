namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.IO;

public class ConsoleInput : IInput
{
    public string ReadLine()
    {
        return Console.ReadLine() ?? string.Empty;
    }
}
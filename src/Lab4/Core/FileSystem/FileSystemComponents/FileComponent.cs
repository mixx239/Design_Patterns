using Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileSystemComponents;

public class FileComponent : IFileSystemComponent
{
    public string Name { get; }

    public string Path { get; }

    public FileComponent(string name, string path)
    {
        Name = name;
        Path = path;
    }

    public void Accept(IFileSystemComponentVisitor visitor)
    {
        visitor.Visit(this);
    }
}
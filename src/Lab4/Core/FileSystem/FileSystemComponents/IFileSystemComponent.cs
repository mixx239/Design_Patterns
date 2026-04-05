using Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileSystemComponents;

public interface IFileSystemComponent
{
    string Name { get; }

    string Path { get; }

    void Accept(IFileSystemComponentVisitor visitor);
}
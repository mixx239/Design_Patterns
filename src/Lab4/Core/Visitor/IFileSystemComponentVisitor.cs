using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileSystemComponents;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;

public interface IFileSystemComponentVisitor
{
    void Visit(FileComponent component);

    void Visit(DirectoryComponent component);

    string GetResult();
}
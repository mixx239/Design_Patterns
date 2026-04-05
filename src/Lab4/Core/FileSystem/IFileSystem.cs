using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IFileSystem
{
    ShowFileResult ShowFile(string path);

    FileOperationResult MoveFile(string sourcePath, string destinationPath);

    FileOperationResult CopyFile(string sourcePath, string destinationPath);

    FileOperationResult DeleteFile(string path);

    FileOperationResult RenameFile(string path, string name);

    GetComponentsResult GetComponents(string path);

    bool DirectoryExists(string path);

    bool FileExists(string path);
}
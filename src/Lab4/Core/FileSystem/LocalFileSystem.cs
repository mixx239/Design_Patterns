using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileSystemComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class LocalFileSystem : IFileSystem
{
    public ShowFileResult ShowFile(string path)
    {
        Stream stream = File.OpenRead(path);
        return new ShowFileResult.Success(stream);
    }

    public FileOperationResult DeleteFile(string path)
    {
        File.Delete(path);
        return new FileOperationResult.Success();
    }

    public FileOperationResult RenameFile(string path, string name)
    {
        if (name.Contains('/', StringComparison.Ordinal))
        {
            return new FileOperationResult.Failure("File name contains '/'");
        }

        string? directoryName = Path.GetDirectoryName(path);
        if (directoryName == null)
        {
            return new FileOperationResult.Failure("Directory not found");
        }

        string destinationRealPath = Path.Combine(directoryName, name);
        if (File.Exists(destinationRealPath))
        {
            return new FileOperationResult.Failure("File with this name already exists");
        }

        File.Move(path, destinationRealPath);
        return new FileOperationResult.Success();
    }

    public FileOperationResult MoveFile(string sourcePath, string destinationPath)
    {
        string fileName = Path.GetFileName(sourcePath);
        string destinationFileRealPath = Path.Combine(destinationPath, fileName);
        if (File.Exists(destinationFileRealPath))
        {
            return new FileOperationResult.Failure("Destination file already exists");
        }

        File.Move(sourcePath, destinationFileRealPath);
        return new FileOperationResult.Success();
    }

    public FileOperationResult CopyFile(string sourcePath, string destinationPath)
    {
        try
        {
            string fileName = Path.GetFileName(sourcePath);
            string destinationFileRealPath = Path.Combine(destinationPath, fileName);
            if (File.Exists(destinationFileRealPath))
            {
                return new FileOperationResult.Failure("Destination file already exists");
            }

            File.Copy(sourcePath, destinationFileRealPath);
            return new FileOperationResult.Success();
        }
        catch (IOException exception)
        {
            return new FileOperationResult.Failure(exception.Message);
        }
    }

    public GetComponentsResult GetComponents(string path)
    {
        var components = new List<IFileSystemComponent>();

        foreach (string directoryPath in Directory.EnumerateDirectories(path))
        {
            string componentName = Path.GetFileName(directoryPath);
            string componentPath = path.TrimEnd('/') + "/" + componentName;
            components.Add(new DirectoryComponent(componentName, componentPath));
        }

        foreach (string filePath in Directory.EnumerateFiles(path))
        {
            string componentName = Path.GetFileName(filePath);
            string componentPath = path.TrimEnd('/') + "/" + componentName;
            components.Add(new FileComponent(componentName, componentPath));
        }

        return new GetComponentsResult.Success(components);
    }

    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    public bool FileExists(string path)
    {
        return File.Exists(path);
    }
}
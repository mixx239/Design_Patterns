using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.PathNormalizers;

public class PathNormalizer
{
    public PathNormalizerResult Normalize(string connectionPath, string currentPath, string rawPath)
    {
        var segments = new List<string>();

        if (!rawPath.StartsWith('/'))
        {
            foreach (string segment in currentPath.Split('/'))
            {
                segments.Add(segment);
            }
        }

        foreach (string segment in rawPath.Split('/'))
        {
            if (segment == ".")
            {
                continue;
            }

            if (segment == "..")
            {
                if (segments.Count == 0)
                {
                    return new PathNormalizerResult.Failure("Path is outside the connection path");
                }

                segments.RemoveAt(segments.Count - 1);
                continue;
            }

            segments.Add(segment);
        }

        string normalizedPath = connectionPath.TrimEnd('/') + "/" + string.Join("/", segments);
        return new PathNormalizerResult.Success(normalizedPath);
    }
}
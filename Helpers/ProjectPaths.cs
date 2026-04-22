namespace AgenticRAGPOC2.Helpers;

static class ProjectPaths
{
    // Traverses directory tree upward to find project root by locating .csproj file
    public static string FindProjectRoot(string startPath)
    {
        var directory = new DirectoryInfo(startPath);

        while (directory is not null)
        {
            if (directory.GetFiles("*.csproj").Length > 0)
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the project root.");
    }
}

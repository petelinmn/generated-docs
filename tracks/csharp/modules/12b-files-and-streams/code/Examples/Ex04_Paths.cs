// Example: keeping a user-supplied file name inside a root directory.
// Module: csharp/12b-files-and-streams (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Path"
namespace Examples;

#region paths
public static class SafePaths
{
    public static string Resolve(string root, string userPath)
    {
        var fullRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(userPath, fullRoot);        // resolves ".." segments

        // Note: this check is textual and does not follow symbolic links.
        if (!full.StartsWith(fullRoot, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("Path escapes the root");
        return full;
    }
}
#endregion

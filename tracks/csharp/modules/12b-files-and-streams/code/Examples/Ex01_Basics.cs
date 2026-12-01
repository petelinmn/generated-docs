// Example: whole-file helpers versus reading line by line.
// Module: csharp/12b-files-and-streams (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Lines"
namespace Examples;

#region lines
public static class Lines
{
    // ReadLinesAsync keeps one line in memory, ReadAllLinesAsync keeps the whole file.
    public static async Task<int> CountMatchingAsync(string path, string text, CancellationToken token = default)
    {
        var count = 0;
        await foreach (var line in File.ReadLinesAsync(path, token))
            if (line.Contains(text, StringComparison.Ordinal)) count++;
        return count;
    }
}
#endregion

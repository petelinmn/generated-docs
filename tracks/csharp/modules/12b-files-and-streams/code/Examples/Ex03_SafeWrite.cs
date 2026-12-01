// Example: replace a file so that readers never see half of the new content.
// Module: csharp/12b-files-and-streams (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Atomic"
namespace Examples;

#region atomic
public static class AtomicFile
{
    public static async Task WriteAsync(string path, Func<Stream, Task> write, CancellationToken token = default)
    {
        // The temporary file sits next to the target: a move within one volume is a rename.
        var temp = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var stream = new FileStream(temp, new FileStreamOptions
            {
                Mode = FileMode.CreateNew,
                Access = FileAccess.Write,
                Options = FileOptions.Asynchronous,
            }))
            {
                await write(stream);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            File.Delete(temp);                                  // no error if it is already gone
        }
    }
}
#endregion

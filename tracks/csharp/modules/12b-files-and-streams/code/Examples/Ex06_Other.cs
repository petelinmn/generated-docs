// Example: random access, memory mapping, archives, replacement, directory walks.
// Module: csharp/12b-files-and-streams (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Other"
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using Microsoft.Win32.SafeHandles;

namespace Examples;

#region randomaccess
public static class Records
{
    // No shared Position: the offset travels with every call.
    public static int ReadAt(SafeFileHandle handle, long index)
    {
        Span<byte> buffer = stackalloc byte[sizeof(int)];
        var total = 0;
        while (total < buffer.Length)
        {
            var read = RandomAccess.Read(handle, buffer[total..], index * sizeof(int) + total);
            if (read == 0) throw new EndOfStreamException();
            total += read;
        }
        return BitConverter.ToInt32(buffer);
    }
}
#endregion

#region mapped
public static class Mapped
{
    public static void WriteByte(string path, long offset, byte value)
    {
        using var map = MemoryMappedFile.CreateFromFile(path, FileMode.Open);
        using var view = map.CreateViewAccessor();
        view.Write(offset, value);
    }
}
#endregion

#region zip
public static class Archives
{
    public static void Pack(string sourceDirectory, string zipPath) =>
        ZipFile.CreateFromDirectory(sourceDirectory, zipPath);

    public static void Unpack(string zipPath, string targetDirectory) =>
        ZipFile.ExtractToDirectory(zipPath, targetDirectory);

    // For untrusted archives check the declared total size before extracting.
    public static long DeclaredSize(string zipPath)
    {
        using var archive = ZipFile.OpenRead(zipPath);
        return archive.Entries.Sum(entry => entry.Length);
    }
}
#endregion

#region replace
public static class Replacement
{
    // The previous content of the target ends up in the backup file.
    public static void Swap(string newFile, string target, string backup) =>
        File.Replace(newFile, target, backup);
}
#endregion

#region walk
public static class Walk
{
    public static IEnumerable<string> Logs(string root) => Directory.EnumerateFiles(root, "*.log", new EnumerationOptions
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = true,
        AttributesToSkip = FileAttributes.Hidden | FileAttributes.System,
    });

    public static bool IsDirectory(string path) => File.GetAttributes(path).HasFlag(FileAttributes.Directory);

    // Returns null when the path is not a link.
    public static string? LinkTarget(string path) =>
        File.ResolveLinkTarget(path, returnFinalTarget: true)?.FullName;
}
#endregion

#region atleast
public static class Chunks
{
    // Waits for a minimum but may take more if the buffer has room.
    public static async Task<int> ReadHeaderAsync(Stream stream, Memory<byte> buffer, int minimum, CancellationToken token = default) =>
        await stream.ReadAtLeastAsync(buffer, minimum, throwOnEndOfStream: true, token);
}
#endregion

#region system
public static class Host
{
    public static long FreeBytes(string path) => new DriveInfo(Path.GetPathRoot(Path.GetFullPath(path))!).AvailableFreeSpace;

    // Binary-safe copy of standard input, without text decoding.
    public static async Task CopyStdinAsync(Stream destination, CancellationToken token = default)
    {
        await using var input = Console.OpenStandardInput();
        await input.CopyToAsync(destination, token);
    }
}
#endregion

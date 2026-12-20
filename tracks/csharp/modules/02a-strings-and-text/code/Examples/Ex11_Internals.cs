// Example: internals — string layout, interning, StringBuilder chunks, hash codes.
// Module: csharp/02a-strings-and-text (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Internals"
using System.Reflection;
using System.Text;

namespace Examples;

public static class Internals
{
    #region fields
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    public static string[] Fields(Type t) =>
        t.GetFields(Instance).Select(f => $"{f.FieldType.Name} {f.Name}").ToArray();
    #endregion

    #region size
    // Bytes allocated for one string of n chars on 64-bit.
    public static long StringSize(int n)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        string s = new('a', n);
        long after = GC.GetAllocatedBytesForCurrentThread();
        GC.KeepAlive(s);
        return after - before;
    }
    #endregion

    #region interning
    public static (bool Literal, bool Runtime, bool Interned) Interning(string prefix)
    {
        string literal = "hello";
        string runtime = prefix + "lo";
        return (ReferenceEquals(literal, "hel" + "lo"),
                ReferenceEquals(literal, runtime),
                ReferenceEquals(literal, string.Intern(runtime)));
    }
    #endregion

    #region chunks
    public static (int Chunks, int Capacity) Chunks(int appends)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < appends; i++) sb.Append('x');
        int n = 0;
        foreach (ReadOnlyMemory<char> _ in sb.GetChunks()) n++;
        return (n, sb.Capacity);
    }
    #endregion

    #region hash
    // Randomized per process: never persist string.GetHashCode().
    public static bool HashIgnoresCase() =>
        string.GetHashCode("Key", StringComparison.OrdinalIgnoreCase) ==
        StringComparer.OrdinalIgnoreCase.GetHashCode("KEY");
    #endregion
}

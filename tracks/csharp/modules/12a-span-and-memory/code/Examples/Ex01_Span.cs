// Example: a span is a view over existing memory; slicing and parsing do not allocate.
// Module: csharp/12a-span-and-memory (basics)
// Tests: dotnet test --filter "FullyQualifiedName~SpanTests"
namespace Examples;

public static class Spans
{
    public static int[] WriteThroughSlice()
    {
        int[] data = [1, 2, 3, 4, 5, 6];
        Span<int> mid = data.AsSpan().Slice(1, 3);   // elements 2, 3, 4 — no copy
        mid[0] = 99;                                 // writes through to the array
        return data;
    }

    public static int SumSemicolons(string line)
    {
        ReadOnlySpan<char> rest = line;
        int sum = 0;
        while (true)
        {
            int i = rest.IndexOf(';');
            var part = i < 0 ? rest : rest[..i];   // no allocation
            sum += int.Parse(part);                // int.Parse accepts ReadOnlySpan<char>
            if (i < 0) break;
            rest = rest[(i + 1)..];
        }
        return sum;
    }

    public static (int Length, int Last) Stack()
    {
        Span<byte> buf = stackalloc byte[16];
        buf.Fill(7);
        return (buf.Length, buf[15]);
    }
}

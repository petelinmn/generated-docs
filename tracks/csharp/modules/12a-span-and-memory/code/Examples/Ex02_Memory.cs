// Example: Memory<T> can cross an await, Span<T> cannot.
// Module: csharp/12a-span-and-memory (basics)
// Tests: dotnet test --filter "FullyQualifiedName~MemoryTests"
namespace Examples;

public static class Memories
{
    public static async Task<int> ReadAsync(Memory<byte> m)
    {
        await Task.Delay(1);
        m.Span.Fill(1);
        return m.Length;
    }
}

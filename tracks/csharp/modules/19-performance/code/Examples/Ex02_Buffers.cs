// Example: a BenchmarkDotNet comparison of three buffer strategies (exercise 5)
// Module: csharp/19-performance (basics)
// Tests: dotnet test --filter "FullyQualifiedName~BufferTests"
using System.Buffers;
using BenchmarkDotNet.Attributes;

namespace Examples;

[MemoryDiagnoser]
public class Buffers
{
    [Benchmark(Baseline = true)]
    public int NewArray() { var b = new byte[4096]; b[0] = 1; return b.Length; }

    [Benchmark]
    public int Pooled()
    {
        var b = ArrayPool<byte>.Shared.Rent(4096);
        try { b[0] = 1; return b.Length; }
        finally { ArrayPool<byte>.Shared.Return(b); }
    }

    [Benchmark]
    public int StackAlloc() { Span<byte> b = stackalloc byte[4096]; b[0] = 1; return b.Length; }
}

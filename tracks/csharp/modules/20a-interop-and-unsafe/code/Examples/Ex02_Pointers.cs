// Example: pointers, fixed, stackalloc and a safe alternative.
// Module: csharp/20a-interop-and-unsafe (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Pointers"
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Examples;

#region pointers
public static class Sums
{
    public static unsafe long WithPointers(int[] values)
    {
        long sum = 0;
        // fixed pins the array: the GC must not move it while we hold its address.
        fixed (int* start = values)
        {
            for (var p = start; p < start + values.Length; p++) sum += *p;
        }

        return sum;
    }

    public static long WithSpan(ReadOnlySpan<int> values)
    {
        long sum = 0;
        foreach (var v in values) sum += v;
        return sum;
    }

    // Reinterprets the bytes as 32-bit integers without copying.
    public static long OfBytes(ReadOnlySpan<byte> bytes) => WithSpan(MemoryMarshal.Cast<byte, int>(bytes));
}
#endregion

#region layout
[StructLayout(LayoutKind.Sequential)]
public struct Padded
{
    public byte A;
    public int B;
    public byte C;
}

[StructLayout(LayoutKind.Sequential)]
public struct Ordered
{
    public int B;
    public byte A;
    public byte C;
}

public static class Layout
{
    public static (int Padded, int Ordered) Sizes() => (Unsafe.SizeOf<Padded>(), Unsafe.SizeOf<Ordered>());
}
#endregion

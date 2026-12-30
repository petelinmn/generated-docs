// Solutions of the exercises.
// Module: csharp/20a-interop-and-unsafe (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using System.Runtime.InteropServices;

namespace Solutions;

public static class Hex
{
    // Exercise 1: bytes to hex in a stack buffer, no intermediate strings.
    public static string Format(ReadOnlySpan<byte> bytes)
    {
        const string digits = "0123456789abcdef";
        Span<char> buffer = bytes.Length <= 64 ? stackalloc char[bytes.Length * 2] : new char[bytes.Length * 2];
        for (var i = 0; i < bytes.Length; i++)
        {
            buffer[2 * i] = digits[bytes[i] >> 4];
            buffer[2 * i + 1] = digits[bytes[i] & 0xF];
        }

        return new string(buffer);
    }
}

public static class Records
{
    // Exercise 2: read a fixed-size record from bytes without copying field by field.
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Header
    {
        public ushort Version;
        public int Length;
    }

    public static Header Read(ReadOnlySpan<byte> bytes) => MemoryMarshal.Read<Header>(bytes);
}

public static unsafe class Swapper
{
    // Exercise 3: swap two values through pointers.
    public static void Swap(int* a, int* b) => (*a, *b) = (*b, *a);
}

// Example: bit operations and binary representation.
// Module: csharp/02b-numeric-types-and-math (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Bits"
using System.Buffers.Binary;
using System.Numerics;

namespace Examples;

public static class Bits
{
    #region operations
    public static int[] Operations() =>
    [
        BitOperations.PopCount(0xFFu),                  // number of set bits
        BitOperations.Log2(1024u),
        (int)BitOperations.RoundUpToPowerOf2(100u),
        BitOperations.TrailingZeroCount(8),
        BitOperations.LeadingZeroCount(1u),
        (int)BitOperations.RotateLeft(0x80000001u, 1),
    ];
    #endregion

    #region flags
    [Flags] public enum Access { None = 0, Read = 1, Write = 2, Delete = 4 }

    public static (string Text, bool CanWrite, int Count) Flags()
    {
        var access = Access.Read | Access.Write;
        access &= ~Access.Delete;
        return (access.ToString(), access.HasFlag(Access.Write), BitOperations.PopCount((uint)access));
    }
    #endregion

    #region shifts
    public static (int By32, int By33, long By64) Shifts()
    {
        int one = 1; long wide = 1; int count32 = 32, count33 = 33, count64 = 64;
        return (one << count32, one << count33, wide << count64);   // the count is masked
    }
    #endregion

    #region endianness
    public static (string Little, string Big) Endianness()
    {
        Span<byte> little = stackalloc byte[4], big = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(little, 1);
        BinaryPrimitives.WriteInt32BigEndian(big, 1);
        return (Convert.ToHexString(little), Convert.ToHexString(big));
    }
    #endregion
}

// Example: content-defined chunking, where boundaries move together with the data.
//
// Module: system-design/recipes/file-storage (expert)
// Tests: dotnet test --filter "FullyQualifiedName~ContentDefined"
namespace Storage.Examples;

#region cdc
public static class ContentDefinedChunker
{
    // A fixed table of pseudo-random numbers: every client must use the same one.
    private static readonly uint[] Gear = CreateGear();

    public static List<byte[]> Split(byte[] file, int minSize = 64, int maskBits = 8, int maxSize = 1024)
    {
        var mask = uint.MaxValue << (32 - maskBits);
        var chunks = new List<byte[]>();
        var start = 0;
        uint hash = 0;

        for (var i = 0; i < file.Length; i++)
        {
            // The shift pushes old bytes out: the hash depends on the last 32 bytes only.
            hash = (hash << 1) + Gear[file[i]];
            var length = i - start + 1;
            if ((length >= minSize && (hash & mask) == 0) || length == maxSize)
            {
                chunks.Add(file[start..(i + 1)]);
                start = i + 1;
                hash = 0;
            }
        }
        if (start < file.Length) chunks.Add(file[start..]);
        return chunks;
    }

    private static uint[] CreateGear()
    {
        var table = new uint[256];
        uint state = 2463534242;
        for (var i = 0; i < table.Length; i++)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            table[i] = state;
        }
        return table;
    }
}
#endregion

// Solutions to the file storage exercises.
//
// Module: system-design/recipes/file-storage (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using System.Security.Cryptography;
using System.Text;

namespace Storage.Solutions;

public static class Exercises
{
    #region estimate
    // Exercise 1: petabytes (10^15 bytes) of physical storage.
    public static double Petabytes(long users, double gigabytesEach, double replicationFactor, double dedupSaving) =>
        users * gigabytesEach * 1e9 * replicationFactor * (1 - dedupSaving) / 1e15;
    #endregion

    #region shift
    // Exercise 2: how many chunks of the new file are not in the old one?
    public static int NewChunks(byte[] before, byte[] after, int chunkSize)
    {
        var known = before.Chunk(chunkSize).Select(c => Convert.ToHexString(SHA256.HashData(c))).ToHashSet();
        return after.Chunk(chunkSize).Count(c => !known.Contains(Convert.ToHexString(SHA256.HashData(c))));
    }
    #endregion

    #region signed
    // Exercise 3: a download link that expires and cannot be altered.
    public static string Sign(byte[] key, string path, DateTimeOffset expires)
    {
        var payload = $"{path}\n{expires.ToUnixTimeSeconds()}";
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(payload)));
    }

    public static bool Verify(byte[] key, string path, DateTimeOffset expires, string signature, DateTimeOffset now) =>
        now <= expires && CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Sign(key, path, expires)), Encoding.ASCII.GetBytes(signature));
    #endregion
}

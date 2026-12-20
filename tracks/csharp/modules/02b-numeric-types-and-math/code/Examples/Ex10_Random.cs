// Example: pseudo-random and cryptographic random numbers.
// Module: csharp/02b-numeric-types-and-math (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Randomness"
using System.Security.Cryptography;

namespace Examples;

public static class Randomness
{
    #region seeded
    public static int[] Seeded(int seed)
    {
        var random = new Random(seed);             // same seed, same sequence
        return [random.Next(100), random.Next(100), random.Next(100)];
    }
    #endregion

    #region helpers
    public static (int[] Shuffled, string[] Picked) Helpers(int seed)
    {
        var random = new Random(seed);
        int[] deck = [1, 2, 3, 4, 5];
        random.Shuffle(deck);                                        // in place
        return (deck, random.GetItems(new[] { "a", "b" }, 4));       // with repetition
    }
    #endregion

    #region secure
    public static (int Number, int HexLength, int TextLength) Secure() =>
        (RandomNumberGenerator.GetInt32(10),
         RandomNumberGenerator.GetHexString(8).Length,
         RandomNumberGenerator.GetString("ABCDEFGH23456789", 6).Length);
    #endregion
}

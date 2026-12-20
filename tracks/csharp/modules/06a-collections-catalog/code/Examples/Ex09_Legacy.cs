// Example: non-generic collections (System.Collections, System.Collections.Specialized).
// Module: csharp/06a-collections-catalog (basics, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Legacy"
using System.Collections;
using System.Collections.Specialized;

namespace Examples;

public static class Legacy
{
    #region hashtable
    // Hashtable stores object: value types are boxed, a missing key returns null instead of throwing.
    public static (object? Missing, bool Boxed) HashtableBehaviour()
    {
        var table = new Hashtable { ["port"] = 8080 };
        return (table["host"], table["port"] is int);
    }
    #endregion

    #region namevalue
    // NameValueCollection: several values per key, case-insensitive keys (query strings, headers).
    public static (string? Joined, int Count) QueryValues()
    {
        var query = new NameValueCollection();
        query.Add("tag", "a");
        query.Add("TAG", "b");
        return (query["tag"], query.GetValues("tag")!.Length);
    }
    #endregion

    #region bitvector
    // BitVector32: 32 bits in a struct, with named sections.
    public static int PackedFlags()
    {
        var bits = new BitVector32(0);
        var low = BitVector32.CreateSection(15);        // 4 bits: 0..15
        var high = BitVector32.CreateSection(7, low);   // the next 3 bits: 0..7
        bits[low] = 9;
        bits[high] = 5;
        return bits.Data; // 9 + (5 << 4)
    }
    #endregion
}

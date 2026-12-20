// Example: HashSet<T>, SortedSet<T>, BitArray.
// Module: csharp/06a-collections-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Sets"
using System.Collections;

namespace Examples;

public static class Sets
{
    #region set-ops
    // Set algebra in place: the receiver changes, the argument is any IEnumerable<T>.
    public static (string Both, string OnlyA, bool Subset) Compare(int[] a, int[] b)
    {
        var both = new HashSet<int>(a);
        both.IntersectWith(b);
        var onlyA = new HashSet<int>(a);
        onlyA.ExceptWith(b);
        return (string.Join(",", both.Order()), string.Join(",", onlyA.Order()), both.IsSubsetOf(a));
    }
    #endregion

    #region sorted-range
    // SortedSet<T>.GetViewBetween is a live view over the tree, not a copy.
    public static (string Before, string After) Range(int[] values, int low, int high, int added)
    {
        var set = new SortedSet<int>(values);
        var view = set.GetViewBetween(low, high);
        var before = string.Join(",", view);
        set.Add(added); // visible through the view if it falls in [low, high]
        return (before, string.Join(",", view));
    }

    // The nearest value at or above x: Min of a view, O(log n).
    public static int? Ceiling(SortedSet<int> set, int x) =>
        set.Count == 0 || x > set.Max ? null : set.GetViewBetween(x, set.Max).Min;
    #endregion

    #region bits
    // BitArray: one bit per flag. A sieve of Eratosthenes for n numbers needs n bits.
    public static List<int> Primes(int max)
    {
        var composite = new BitArray(max + 1);
        var primes = new List<int>();
        for (var i = 2; i <= max; i++)
        {
            if (composite[i]) continue;
            primes.Add(i);
            for (long j = (long)i * i; j <= max; j += i) composite[(int)j] = true;
        }
        return primes;
    }
    #endregion
}

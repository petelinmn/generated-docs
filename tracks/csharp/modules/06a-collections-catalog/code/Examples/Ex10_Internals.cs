// Example: looking inside collections with reflection (private fields are implementation details of .NET 11).
// Module: csharp/06a-collections-catalog (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Internals"
using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Examples;

[UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "Teaching example over BCL internals.")]
public static class Internals
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    private static object? Field(object target, string name) =>
        target.GetType().GetField(name, Private)?.GetValue(target);

    #region buckets
    // Dictionary sizes its bucket array to primes: 3, 7, 17, 37, 89, 197, 431, ...
    public static IReadOnlyList<int> BucketSizes(int count)
    {
        var dict = new Dictionary<int, int>();
        var sizes = new List<int>();
        for (var i = 0; i < count; i++)
        {
            dict[i] = i;
            var n = ((int[])Field(dict, "_buckets")!).Length;
            if (sizes.Count == 0 || sizes[^1] != n) sizes.Add(n);
        }
        return sizes;
    }
    #endregion

    #region slot-reuse
    // A removed entry goes to a free list; the next Add reuses it, so enumeration order changes.
    public static string OrderAfterRemove()
    {
        var dict = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
        dict.Remove("a");
        dict["d"] = 4;
        return string.Join(",", dict.Keys);
    }
    #endregion

    #region heap
    // PriorityQueue keeps a 4-ary heap in an array. With a binary heap the order below would be a,b,d,e,c,f.
    public static string HeapArray()
    {
        var queue = new PriorityQueue<string, int>();
        foreach (var (e, p) in new[] { ("e", 5), ("a", 1), ("d", 4), ("b", 2), ("c", 3), ("f", 6) })
            queue.Enqueue(e, p);
        return string.Join(",", queue.UnorderedItems.Select(x => x.Element));
    }
    #endregion

    #region ring
    // Queue<T> is a ring buffer: _head and _tail move forward and wrap around the array.
    public static (int Head, int Tail, int Capacity) QueueRing()
    {
        var queue = new Queue<int>(4);
        foreach (var i in new[] { 1, 2, 3, 4 }) queue.Enqueue(i);
        queue.Dequeue();
        queue.Dequeue();
        queue.Enqueue(5); // goes to slot 0: no shifting, no growth
        return ((int)Field(queue, "_head")!, (int)Field(queue, "_tail")!, ((int[])Field(queue, "_array")!).Length);
    }
    #endregion

    #region concurrent-layout
    // ConcurrentDictionary: buckets of linked nodes, one lock per CPU by default.
    public static (int Buckets, int Locks) ConcurrentLayout()
    {
        var tables = Field(new ConcurrentDictionary<int, int>(), "_tables")!;
        return (((Array)Field(tables, "_buckets")!).Length, ((Array)Field(tables, "_locks")!).Length);
    }
    #endregion

    #region misc
    // LinkedList<T> is circular: head.prev is the last node.
    public static bool LinkedListIsCircular()
    {
        var list = new LinkedList<int>([1, 2, 3]);
        var head = Field(list, "head")!;
        return ReferenceEquals(Field(head, "prev"), list.Last);
    }

    // BitArray in .NET 11 stores bits in a byte[] (rounded up to a multiple of 4 bytes).
    public static int BitArrayBytes(int bits) => ((Array)Field(new BitArray(bits), "_array")!).Length;

    // Dictionary<string, TValue> with the default comparer starts with a non-randomized hash.
    public static string StringComparerInside() =>
        Field(new Dictionary<string, int>(), "_comparer")!.GetType().FullName!;
    #endregion
}

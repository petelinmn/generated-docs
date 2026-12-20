// Example: sequences — array, List<T>, LinkedList<T>, ArraySegment<T>.
// Module: csharp/06a-collections-catalog (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Sequences"
using System.Runtime.InteropServices;

namespace Examples;

public static class Sequences
{
    #region capacity
    // List<T> doubles its backing array: 0 -> 4 -> 8 -> 16 ...
    public static IReadOnlyList<int> CapacityHistory(int count)
    {
        var list = new List<int>();
        var history = new List<int>();
        for (var i = 0; i < count; i++)
        {
            list.Add(i);
            if (history.Count == 0 || history[^1] != list.Capacity) history.Add(list.Capacity);
        }
        return history;
    }
    #endregion

    #region remove-all
    // RemoveAll compacts in one pass: O(n). Remove inside a loop is O(n^2).
    public static List<int> WithoutEven(IEnumerable<int> source)
    {
        var list = new List<int>(source);
        list.RemoveAll(x => x % 2 == 0);
        return list;
    }
    #endregion

    #region linked-list
    // LinkedList<T>: O(1) insert and remove when you already hold the node.
    public static string MoveToFront(string[] items, string item)
    {
        var list = new LinkedList<string>(items);
        var node = list.Find(item) ?? throw new ArgumentException("not found", nameof(item));
        list.Remove(node);   // O(1): unlink, no shifting
        list.AddFirst(node); // the same node object is reused
        return string.Join(",", list);
    }
    #endregion

    #region segment
    // ArraySegment<T> is a view: writes go to the original array.
    public static int[] DoubleMiddle(int[] data)
    {
        var middle = new ArraySegment<int>(data, 1, data.Length - 2);
        for (var i = 0; i < middle.Count; i++) middle[i] *= 2;
        return data;
    }
    #endregion

    #region span-over-list
    // CollectionsMarshal.AsSpan gives direct access to the list's array (no copy).
    // The span becomes stale after the list grows: never Add while holding it.
    public static int SumViaSpan(List<int> list)
    {
        var sum = 0;
        foreach (var x in CollectionsMarshal.AsSpan(list)) sum += x;
        return sum;
    }
    #endregion
}

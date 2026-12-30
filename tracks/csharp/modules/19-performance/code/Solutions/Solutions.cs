// Solutions to the exercises of csharp/19-performance.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
using System.Text;

namespace Solutions;

// Exercises 1-4 return the code to be measured; exercise 5 is Buffers.cs in Examples.
public static class Exercises
{
    private static readonly string[] Parts = Enumerable.Range(0, 50).Select(i => "p" + i).ToArray();
    private static readonly int[] Numbers = [1, 2, 3, 4, 5, 6, 7, 8];
    private static readonly List<int> Items = [1, 2, 3];

    // Exercise 1: three ways to join 50 strings.
    public static string JoinWithPlus() { var s = ""; foreach (var p in Parts) s += p; return s; }

    public static string JoinWithBuilder()
    {
        var sb = new StringBuilder();
        foreach (var p in Parts) sb.Append(p);
        return sb.ToString();
    }

    public static string JoinWithConcat() => string.Concat(Parts);

    // Exercise 2: replace a LINQ chain with a loop in a hot path.
    public static int SumWithLinq() => Numbers.Where(v => v > 2).Sum();

    public static int SumWithLoop()
    {
        var sum = 0;
        foreach (var v in Numbers) if (v > 2) sum += v;
        return sum;
    }

    // Exercise 3: params ReadOnlySpan<T> avoids both the array and the boxing.
    private static int CountObjects(params object[] xs) => xs.Length;
    private static int CountSpan(params ReadOnlySpan<int> xs) => xs.Length;

    public static int PassAsObjects() => CountObjects(1, 2, 3);
    public static int PassAsSpan() => CountSpan(1, 2, 3);

    // Exercise 4: the struct enumerator is boxed when the list is seen as IEnumerable<T>.
    public static int SumList() { var s = 0; foreach (var i in Items) s += i; return s; }
    public static int SumEnumerable() { var s = 0; foreach (var i in (IEnumerable<int>)Items) s += i; return s; }
}

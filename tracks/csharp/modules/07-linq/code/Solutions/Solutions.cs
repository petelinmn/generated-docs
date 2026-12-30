// Solutions to the exercises of module csharp/07-linq.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

public record Customer(int Id, string Name);
public record Order(int CustomerId, decimal Amount);

public static class Exercises
{
    // Exercise 1: filter, order by several keys, take.
    public static IEnumerable<string> Top(IEnumerable<string> words) =>
        words.Where(w => w.Length > 3)
             .OrderByDescending(w => w.Length)
             .ThenBy(w => w)
             .Take(3);

    // Exercise 2: grouping and counting.
    public static IEnumerable<string> ByFirstLetter(IEnumerable<string> words) =>
        words.GroupBy(w => w[0])
             .OrderBy(g => g.Key)
             .Select(g => $"{g.Key}:{g.Count()}");

    // Exercise 4: GroupJoin keeps customers that have no orders.
    public static IEnumerable<string> Totals(IEnumerable<Customer> customers, IEnumerable<Order> orders) =>
        customers.GroupJoin(orders, c => c.Id, o => o.CustomerId,
                            (c, os) => new { c.Name, Total = os.Sum(o => o.Amount) })
                 .OrderByDescending(x => x.Total)
                 .ThenBy(x => x.Name)
                 .Select(x => FormattableString.Invariant($"{x.Name}={x.Total}"));

    // Exercise 5: a custom LINQ operator with eager argument validation.
    public static IEnumerable<IReadOnlyList<T>> Batch<T>(IEnumerable<T> source, int size)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        return Iterate(source, size);

        static IEnumerable<IReadOnlyList<T>> Iterate(IEnumerable<T> src, int size)
        {
            var buf = new List<T>(size);
            foreach (var x in src)
            {
                buf.Add(x);
                if (buf.Count == size) { yield return buf; buf = new List<T>(size); }
            }
            if (buf.Count > 0) yield return buf;
        }
    }
}

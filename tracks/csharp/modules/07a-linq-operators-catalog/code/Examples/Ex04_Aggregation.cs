using static Examples.Data;

namespace Examples;

public static class Aggregation
{
    #region basic
    public static (int, int, double, int, int) Basic()
    {
        var ages = People.Select(p => p.Age);
        return (ages.Count(), ages.Sum(), ages.Average(), ages.Min(), ages.Max());
    }
    #endregion

    #region empty
    public static (int, string, int?, int?) Empty()
    {
        int[] empty = [];
        int?[] nulls = [null, null];
        string error;
        try { _ = empty.Max(); error = "none"; }
        catch (InvalidOperationException e) { error = e.Message; }
        return (empty.Sum(), error, empty.Max(x => (int?)x), nulls.Sum());   // 0, error, null, 0
    }
    #endregion

    #region min-max-by
    public static (string, string, int) MinMaxBy()
    {
        var youngest = People.MinBy(p => p.Age)!.Name;     // first of the equal ones: "Bob"
        var oldest = People.MaxBy(p => p.Age)!.Name;
        var oldestAge = People.Max(p => p.Age);            // Max returns the value, MaxBy the element
        return (youngest, oldest, oldestAge);
    }
    #endregion

    #region aggregate
    public static (int, string, string) Aggregate()
    {
        int[] digits = [1, 2, 3, 4];
        var number = digits.Aggregate((acc, d) => acc * 10 + d);                 // 1234
        var trace = digits.Aggregate("0", (acc, d) => $"({acc}+{d})");           // left fold
        var shout = digits.Aggregate(0, (acc, d) => acc + d, sum => $"sum={sum}");
        return (number, trace, shout);
    }
    #endregion

    #region count-by
    public static (string, string) CountByAndAggregateBy()
    {
        var perCity = People.CountBy(p => p.City).Select(x => $"{x.Key}:{x.Value}");
        var totals = Orders
            .AggregateBy(o => o.Customer, seed: 0m, (sum, o) => sum + o.Total)
            .Select(x => $"{x.Key}:{x.Value}");
        return (Join(perCity), Join(totals));   // "Oslo:2 Rome:2 Kyiv:1", "Ann:42 Cid:5 Zed:9"
    }
    #endregion

    #region try-count
    public static (bool, int, bool) TryGetCount()
    {
        var known = new List<int> { 1, 2, 3 }.Select(x => x * 2);
        var unknown = Enumerable.Range(1, 3).Where(x => x > 0);
        var a = known.TryGetNonEnumeratedCount(out var count);
        var b = unknown.TryGetNonEnumeratedCount(out _);
        return (a, count, b);                                  // true, 3, false
    }
    #endregion
}

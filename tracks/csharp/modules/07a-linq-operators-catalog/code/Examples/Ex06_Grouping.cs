using static Examples.Data;

namespace Examples;

public static class Grouping
{
    #region group-by
    public static (string, string) GroupBy()
    {
        var groups = People.GroupBy(p => p.City)
            .Select(g => $"{g.Key}:{Join(g.Select(p => p.Name))}");
        var summary = People.GroupBy(p => p.City, p => p.Age, (city, ages) => $"{city}:{ages.Sum()}");
        return (string.Join("; ", groups), Join(summary));
    }
    #endregion

    #region lookup
    public static (int, int, bool) Lookup()
    {
        var lookup = Orders.ToLookup(o => o.Customer);       // built immediately
        return (lookup["Ann"].Count(), lookup["Nobody"].Count(), lookup.Contains("Zed"));   // 2, 0, true
    }
    #endregion

    #region join
    public static string Join_() =>
        Join(People.Join(Orders, p => p.Name, o => o.Customer, (p, o) => $"{p.Name}-{o.Id}"));
    #endregion

    #region group-join
    public static string GroupJoin() =>
        Join(People.GroupJoin(Orders, p => p.Name, o => o.Customer, (p, orders) => $"{p.Name}:{orders.Count()}"));
    #endregion

    #region outer-joins
    public static (string, string, string) OuterJoins()
    {
        var people = People.Take(3).ToArray();               // Ann, Bob, Cid
        var left = people.LeftJoin(Orders, p => p.Name, o => o.Customer,
            (p, o) => $"{p.Name}-{o?.Id.ToString() ?? "none"}");
        var right = people.RightJoin(Orders, p => p.Name, o => o.Customer,
            (p, o) => $"{p?.Name ?? "none"}-{o.Id}");
        var full = people.FullJoin(Orders, p => p.Name, o => o.Customer,
            (p, o) => $"{p?.Name ?? "none"}-{o?.Id.ToString() ?? "none"}");
        return (Join(left), Join(right), Join(full));
    }
    #endregion

    #region tuple-join
    public static string TupleJoin() =>
        // without a result selector the operator returns (Outer, Inner) tuples
        Join(People.Take(1).Join(Orders, p => p.Name, o => o.Customer)
            .Select(pair => $"{pair.Outer.Name}-{pair.Inner.Id}"));
    #endregion
}

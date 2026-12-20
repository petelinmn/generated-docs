using static Examples.Data;

namespace Examples;

public static class Materialization
{
    #region snapshot
    public static (int, int) Snapshot()
    {
        var source = new List<int> { 1, 2, 3 };
        var query = source.Where(x => x > 1);       // nothing runs yet
        var snapshot = query.ToArray();             // runs now
        source.Add(4);
        return (query.Count(), snapshot.Length);    // 3, 2
    }
    #endregion

    #region dictionary
    public static (string, string, int) Dictionaries()
    {
        var byName = People.ToDictionary(p => p.Name, p => p.Age, StringComparer.OrdinalIgnoreCase);
        string error;
        try { _ = People.ToDictionary(p => p.City); error = "none"; }
        catch (ArgumentException e) { error = e.Message; }   // duplicate key
        var fromPairs = People.CountBy(p => p.City).ToDictionary();
        return (byName["ANN"].ToString(), error, fromPairs["Rome"]);
    }
    #endregion

    #region hash-set
    public static (int, bool) HashSet()
    {
        var cities = People.Select(p => p.City).ToHashSet();
        return (cities.Count, cities.Contains("Oslo"));
    }
    #endregion
}

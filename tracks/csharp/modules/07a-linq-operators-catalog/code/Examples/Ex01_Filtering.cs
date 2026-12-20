using static Examples.Data;

namespace Examples;

public static class Filtering
{
    #region where
    public static (string, string) Where()
    {
        var adults = People.Where(p => p.Age >= 30).Select(p => p.Name);
        var evenPositions = People.Where((p, index) => index % 2 == 0).Select(p => p.Name);
        return (Join(adults), Join(evenPositions));      // "Ann Cid Eve", "Ann Cid Eve"
    }
    #endregion

    #region of-type
    public static (string, string) OfTypeAndCast()
    {
        object?[] mixed = [1, "two", 3, null, 4.0];
        var ints = mixed.OfType<int>();                  // skips everything that is not an int
        string error;
        try { _ = mixed.Cast<int>().ToList(); error = "none"; }
        catch (InvalidCastException e) { error = e.GetType().Name; }
        return (Join(ints), error);                      // "1 3", "InvalidCastException"
    }
    #endregion

    #region distinct
    public static (string, string, string) Distinct()
    {
        string[] words = ["a", "B", "A", "b", "c"];
        var exact = words.Distinct();
        var ignoreCase = words.Distinct(StringComparer.OrdinalIgnoreCase);
        var firstPerCity = People.DistinctBy(p => p.City).Select(p => p.Name);
        return (Join(exact), Join(ignoreCase), Join(firstPerCity));
    }
    #endregion

    #region skip-take
    public static (string, string, string, string) SkipTake()
    {
        var numbers = Enumerable.Range(1, 10);
        return (
            Join(numbers.Skip(2).Take(3)),       // "3 4 5"
            Join(numbers.Take(2..5)),            // "3 4 5"
            Join(numbers.Take(^3..)),            // "8 9 10"
            Join(numbers.SkipLast(8)));          // "1 2"
    }
    #endregion

    #region while
    public static (string, string, string) While()
    {
        int[] data = [1, 2, 9, 1, 2];
        return (
            Join(data.TakeWhile(x => x < 5)),    // stops at the first failure: "1 2"
            Join(data.SkipWhile(x => x < 5)),    // "9 1 2"
            Join(data.Where(x => x < 5)));       // "1 2 1 2"
    }
    #endregion
}

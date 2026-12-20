using static Examples.Data;

namespace Examples;

public static class Elements
{
    #region first-single
    public static (string, string?, string, string) FirstAndSingle()
    {
        var first = People.First(p => p.City == "Rome").Name;          // "Bob"
        var missing = People.FirstOrDefault(p => p.City == "Paris")?.Name;  // null
        var one = People.Single(p => p.Name == "Cid").City;            // "Oslo"
        string error;
        try { _ = People.SingleOrDefault(p => p.City == "Rome"); error = "none"; }
        catch (InvalidOperationException e) { error = e.Message; }     // two elements match
        return (first, missing, one, error);
    }
    #endregion

    #region defaults
    public static (int, int, int, string) Defaults()
    {
        int[] empty = [];
        var zero = empty.FirstOrDefault();                 // default(int): is it a real 0?
        var fallback = empty.FirstOrDefault(-1);           // explicit fallback value
        var last = new[] { 1, 2, 3 }.LastOrDefault(x => x > 5, -1);
        var padded = Join(empty.DefaultIfEmpty(42));
        return (zero, fallback, last, padded);
    }
    #endregion

    #region element-at
    public static (int, int, int, string) ElementAt()
    {
        var numbers = Enumerable.Range(10, 5);             // 10..14
        string error;
        try { _ = numbers.ElementAt(5); error = "none"; }
        catch (ArgumentOutOfRangeException e) { error = e.GetType().Name; }
        return (numbers.ElementAt(1), numbers.ElementAt(^1), numbers.ElementAtOrDefault(99), error);
    }
    #endregion

    #region quantifiers
    public static (bool, bool, bool, bool, bool) Quantifiers()
    {
        int[] empty = [];
        return (
            People.Any(p => p.Age > 40),
            People.All(p => p.Age > 18),
            empty.All(x => x > 0),                         // true: nothing contradicts it
            new[] { "A" }.Contains("a", StringComparer.OrdinalIgnoreCase),
            new[] { 1, 2 }.SequenceEqual(new[] { 2, 1 })); // order matters
    }
    #endregion
}

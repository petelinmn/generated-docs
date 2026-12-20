using static Examples.Data;

namespace Examples;

public static class Sorting
{
    #region order-by
    public static string OrderBy() =>
        Join(People.OrderBy(p => p.City).ThenByDescending(p => p.Age).Select(p => p.Name));   // "Dee Cid Ann Eve Bob"
    #endregion

    #region order
    public static (string, string, string) Order()
    {
        int[] data = [3, 1, 2];
        string[] words = ["b", "A", "a", "B"];
        return (Join(data.Order()), Join(data.OrderDescending()), Join(words.Order(StringComparer.Ordinal)));
    }
    #endregion

    #region stable
    public static string Stable() =>
        // equal keys keep their original relative order
        Join(People.OrderBy(p => p.Age).Select(p => p.Name));              // "Bob Dee Ann Eve Cid"
    #endregion

    #region second-order-by
    public static (string, string) SecondOrderBy()
    {
        var wrong = People.OrderBy(p => p.City).OrderBy(p => p.Age);        // replaces the city order
        var right = People.OrderBy(p => p.Age).ThenBy(p => p.City);
        return (Join(wrong.Select(p => p.Name)), Join(right.Select(p => p.Name)));
    }
    #endregion

    #region reverse-shuffle
    public static (string, bool) ReverseAndShuffle()
    {
        var numbers = Enumerable.Range(1, 5).ToList();
        var shuffled = numbers.Shuffle().ToList();          // random order, not cryptographically secure
        return (Join(numbers.AsEnumerable().Reverse()), shuffled.Order().SequenceEqual(numbers));
    }
    #endregion
}

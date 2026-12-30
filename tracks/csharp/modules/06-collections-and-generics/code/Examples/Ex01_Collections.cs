// Example: list, dictionary and collection expressions.
// Module: csharp/06-collections-and-generics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~CollectionsTests"
namespace Examples;

public static class Collections
{
    public static List<string> EditNames()
    {
        var names = new List<string> { "Ann", "Bob" };
        names.Add("Cid");
        names.Remove("Bob");
        names.Insert(0, "Zed");
        return names;
    }

    // TryGetValue avoids KeyNotFoundException and a second lookup.
    public static string AgeOf(Dictionary<string, int> ages, string name) =>
        ages.TryGetValue(name, out int age) ? age.ToString() : "no such key";

    public static int Total(IEnumerable<int> values) => values.Sum();   // works with arrays, lists, sets…

    public static int[] Append()
    {
        List<int> a = [1, 2, 3];
        int[] b = [..a, 4];
        return b;
    }
}

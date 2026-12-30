// Solutions to the exercises of module csharp/11-modern-csharp.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

public static class Exercises
{
    // Exercise 1: relational patterns in a switch expression.
    public static string Grade(int score) => score switch
    {
        < 0 or > 100 => "invalid",
        >= 90 => "A",
        >= 75 => "B",
        >= 50 => "C",
        _ => "F",
    };

    // Exercise 2: collection expression with spreads.
    public static int[] Merge(int[] a, List<int> b) => [..a, 0, ..b];

    // Exercise 4: list patterns for command-line parsing.
    public static string Command(string[] args) => args switch
    {
        [] => "no args",
        ["help"] => "help",
        ["add", var item] => $"add {item}",
        ["add", var first, .. var rest] => $"add {first} and {rest.Length} more",
        [var cmd, .., "--force"] => $"{cmd} (forced)",
        _ => "unknown",
    };

    // Exercise 6: a switch over a union is exhaustive without a discard.
    public static string Show(Result<int> r) => r switch
    {
        Ok<int>(var v) => $"ok {v}",
        Error(var m) => $"error {m}",
    };
}

// Exercise 3: validation in a property setter via the field keyword.
public class Temperature
{
    public double Celsius { get; set => field = Math.Max(value, -273.15); }
}

// Exercise 5: extension properties and a static extension member (C# 14).
public static class StringExt
{
    extension(string s)
    {
        public bool IsPalindrome
        {
            get
            {
                var letters = s.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray();
                return letters.SequenceEqual(letters.Reverse());
            }
        }
        public static string Repeat(string value, int count) => string.Concat(Enumerable.Repeat(value, count));
    }

    extension(IEnumerable<int> src)
    {
        public double Median
        {
            get
            {
                var sorted = src.Order().ToArray();
                if (sorted.Length == 0) throw new InvalidOperationException("Empty sequence.");
                int mid = sorted.Length / 2;
                return sorted.Length % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2.0;
            }
        }
    }
}

// Exercise 6: a generic union (C# 15).
public record Ok<T>(T Value);
public record Error(string Message);
public union Result<T>(Ok<T>, Error);

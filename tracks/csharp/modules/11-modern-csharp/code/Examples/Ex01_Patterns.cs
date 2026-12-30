// Example: type, relational and tuple patterns in "is" and switch expressions.
// Module: csharp/11-modern-csharp (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Patterns"
namespace Examples;

public static class Patterns
{
    public static bool IsPositiveInt(object o) => o is int n && n > 0;   // type pattern + variable

    public static string Classify(int n) => n switch
    {
        < 0 => "negative",
        0 => "zero",
        >= 1 and < 10 => "digit",
        _ => "big",         // discard: matches everything else
    };

    public static string Fizz(int n) => (n % 3, n % 5) switch
    {
        (0, 0) => "FizzBuzz",
        (0, _) => "Fizz",
        (_, 0) => "Buzz",
        _ => n.ToString(),
    };
}

// Example: a delegate type, lambdas, Func/Predicate and passing behaviour as a parameter.
// Module: csharp/09-delegates-events-lambdas (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Delegates"
namespace Examples;

public delegate int Calc(int a, int b);

public static class Delegates
{
    public static int Multiply(int a, int b) => a * b;

    public static (int Sum, int Product) Run()
    {
        Calc mul = Multiply;                    // a reference to the method
        Calc add = (a, b) => a + b;             // a lambda
        return (add(2, 3), mul(2, 3));
    }

    public static readonly Func<int, string> Describe = n =>
    {
        if (n < 0) return "negative";
        return n == 0 ? "zero" : "positive";
    };

    public static List<int> Filter(List<int> source, Predicate<int> keep)
    {
        var result = new List<int>();
        foreach (var x in source)
            if (keep(x)) result.Add(x);
        return result;
    }
}

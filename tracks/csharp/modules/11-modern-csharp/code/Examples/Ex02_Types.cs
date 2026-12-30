// Example: primary constructors, collection expressions, required members and raw strings.
// Module: csharp/11-modern-csharp (basics)
// Tests: dotnet test --filter "FullyQualifiedName~ModernTypes"
using System.Collections.Immutable;

namespace Examples;

public class Account(string owner, decimal balance)
{
    public string Owner { get; } = owner;                       // copy the parameter into a property
    public void Deposit(decimal amount) => balance += amount;   // the parameter lives on as a hidden field
    public override string ToString() => $"{Owner}: {balance}";
}

public class Person
{
    public required string Name { get; init; }   // must be set in the initializer
    public int Age { get; init; }
}

public static class Literals
{
    public static (List<int> List, ImmutableArray<int> Immutable) Collections()
    {
        int[] a = [1, 2];
        return ([..a, 3], [4, 5]);
    }

    public static string Json(string name) => $$"""
        {"name": "{{name}}", "ok": true}
        """;

    public static string Greetings()
    {
        var greet = (string s = "dflt") => s;
        return greet() + " " + greet("x");
    }
}

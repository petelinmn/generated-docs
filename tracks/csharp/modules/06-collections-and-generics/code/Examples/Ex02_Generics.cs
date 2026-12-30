// Example: a generic class and a generic method with a constraint.
// Module: csharp/06-collections-and-generics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~GenericsTests"
namespace Examples;

public class Box<T>(T value)
{
    public T Value { get; } = value;
}

public static class Generics
{
    public static T Max<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;
}

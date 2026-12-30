// Example: virtual and abstract members are chosen by the actual type of the object.
// Module: csharp/04-oop-basics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Polymorphism"
namespace Examples;

public class Animal
{
    public string Name { get; set; } = "";
    public virtual string Speak() => "...";
}

public class Dog : Animal
{
    public override string Speak() => "Woof";
}

public abstract class Shape
{
    public abstract string Name { get; }
    public string Describe() => $"I am {Name}";     // shared behavior
}

public class Circle : Shape
{
    public override string Name => "circle";
}

public static class TypeChecks
{
    public static (bool Is, string? As) Inspect(object o) => (o is string s && s.Length == 4, o as string);

    public static int Unbox(object o) => (int)o;    // InvalidCastException if the type does not match
}

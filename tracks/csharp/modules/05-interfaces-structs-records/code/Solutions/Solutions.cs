// Solutions to the exercises of module csharp/05-interfaces-structs-records.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

// Exercise 1: depend on an interface, not on concrete types.
public interface IDiscount { decimal Apply(decimal price); }
public class PercentDiscount(decimal percent) : IDiscount { public decimal Apply(decimal price) => price * (100 - percent) / 100; }
public class FixedDiscount(decimal amount) : IDiscount { public decimal Apply(decimal price) => price - amount; }

public static class Discounts
{
    public static decimal ApplyAll(decimal price, IEnumerable<IDiscount> discounts)
    {
        foreach (var d in discounts) price = d.Apply(price);
        return Math.Max(price, 0);
    }
}

// Exercise 2: positional record — value equality, with-expression, deconstruction.
public record Point(int X, int Y);

// Exercise 3: an immutable struct changed by replacing the value.
public readonly record struct Vec(int X, int Y)
{
    public static Vec operator +(Vec a, Vec b) => new(a.X + b.X, a.Y + b.Y);
}

// Exercise 4: mutable keys break hash-based collections; immutable records do not.
public class BadKey
{
    public int Id;
    public override bool Equals(object? o) => o is BadKey b && b.Id == Id;
    public override int GetHashCode() => Id;
}

public record GoodKey(int Id);

// Exercise 5: static abstract interface members and explicit implementation.
public interface IAddable<T> where T : IAddable<T>
{
    static abstract T Zero { get; }
    static abstract T operator +(T a, T b);
}

public readonly record struct Meters(double Value) : IAddable<Meters>
{
    public static Meters Zero => new(0);
    public static Meters operator +(Meters a, Meters b) => new(a.Value + b.Value);
}

public static class Sums
{
    public static T Total<T>(IEnumerable<T> items) where T : IAddable<T>
    {
        var sum = T.Zero;
        foreach (var i in items) sum = sum + i;
        return sum;
    }
}

public interface IReader { string Name => "reader"; string Describe() => $"I am {Name}"; }
public interface IWriter { string Name { get; } }
public class File2 : IReader, IWriter { string IWriter.Name => "writer"; }

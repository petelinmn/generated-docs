// Solutions to exercises 1-5 of csharp/20-reflection-and-source-generators (the generator is in ../Generator).
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
using System.Linq.Expressions;
using System.Reflection;

namespace Solutions;

[AttributeUsage(AttributeTargets.Property)]
public class LabelAttribute(string text) : Attribute { public string Text { get; } = text; }

public class Person(string name, int age)
{
    [Label("Full name")] public string Name { get; set; } = name;
    public int Age { get; set; } = age;
}

public static class Exercises
{
    // Exercise 1: list the public properties of a type.
    public static IEnumerable<string> Properties(Type t) =>
        t.GetProperties().Select(p => $"{p.Name}:{p.PropertyType.Name}");

    // Exercise 2: read a custom attribute with a fallback.
    public static IEnumerable<string> Captions(Type t) =>
        t.GetProperties().Select(p => p.GetCustomAttribute<LabelAttribute>()?.Text ?? p.Name);
}

// Exercise 3: reflection copy versus a compiled, cached copier.
public static class Mapper
{
    public static void Copy<TFrom, TTo>(TFrom from, TTo to)
    {
        foreach (var sp in typeof(TFrom).GetProperties())
        {
            var tp = typeof(TTo).GetProperty(sp.Name);
            if (tp is { CanWrite: true } && tp.PropertyType == sp.PropertyType) tp.SetValue(to, sp.GetValue(from));
        }
    }

    private static class Cache<TFrom, TTo>
    {
        public static readonly Action<TFrom, TTo> Copier = Build();
        private static Action<TFrom, TTo> Build()
        {
            var f = Expression.Parameter(typeof(TFrom), "f"); var t = Expression.Parameter(typeof(TTo), "t");
            var assigns = new List<Expression>();
            foreach (var sp in typeof(TFrom).GetProperties())
            {
                var tp = typeof(TTo).GetProperty(sp.Name);
                if (tp is { CanWrite: true } && tp.PropertyType == sp.PropertyType)
                    assigns.Add(Expression.Assign(Expression.Property(t, tp), Expression.Property(f, sp)));
            }
            return Expression.Lambda<Action<TFrom, TTo>>(Expression.Block(assigns.Count == 0 ? [Expression.Empty()] : assigns), f, t).Compile();
        }
    }

    public static void CopyFast<TFrom, TTo>(TFrom from, TTo to) => Cache<TFrom, TTo>.Copier(from, to);
}

// Exercise 4: discover and instantiate implementations.
public static class PluginLoader
{
    public static IEnumerable<T> Load<T>(Assembly asm) =>
        asm.GetTypes()
           .Where(t => typeof(T).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false } && t.GetConstructor(Type.EmptyTypes) is not null)
           .OrderBy(t => t.Name)
           .Select(t => (T)Activator.CreateInstance(t)!);
}

public interface IShape { string Kind { get; } }
public class Square : IShape { public string Kind => "square"; }
public class Circle : IShape { public string Kind => "circle"; }
public abstract class Polygon : IShape { public abstract string Kind { get; } }

// Exercise 5: ToString() of this class is written by the generator.
[Gen.AutoToString]
public partial class Customer
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

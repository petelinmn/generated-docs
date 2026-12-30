// Example: type information, creating objects and calling members by name
// Module: csharp/20-reflection-and-source-generators (basics)
// Tests: dotnet test --filter "FullyQualifiedName~ReflectionTests"
using System.Reflection;

namespace Examples;

public class Person(string name, int age)
{
    private int _secret = 7;
    public string Name { get; set; } = name;
    public int Age { get; } = age;
    public string Greet(string greeting) => $"{greeting}, {Name}";
    public int Secret() => _secret;
}

public static class Reflection
{
    public static IEnumerable<string> Describe(Type t) =>
        t.GetProperties().Select(p => $"prop {p.Name}: {p.PropertyType.Name} canWrite={p.CanWrite}");

    public static (string Name, string Greeting) CreateAndCall()
    {
        var t = typeof(Person);
        var obj = Activator.CreateInstance(t, "Ann", 30)!;                  // new Person("Ann", 30)
        t.GetProperty("Name")!.SetValue(obj, "Bob");
        var name = (string)t.GetProperty("Name")!.GetValue(obj)!;
        var greeting = (string)t.GetMethod("Greet")!.Invoke(obj, ["Hi"])!;
        return (name, greeting);
    }

    // Reflection ignores access modifiers: use it on private state only as a last resort.
    public static (object Before, int After) ReadAndChangeSecret(Person person)
    {
        var secret = typeof(Person).GetField("_secret", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var before = secret.GetValue(person)!;
        secret.SetValue(person, 99);
        return (before, person.Secret());
    }
}

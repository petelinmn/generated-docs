// Example: custom attributes and reading them at run time
// Module: csharp/20-reflection-and-source-generators (basics)
// Tests: dotnet test --filter "FullyQualifiedName~AttributeTests"
using System.Reflection;

namespace Examples;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public class LabelAttribute(string text) : Attribute { public string Text { get; } = text; }

[Label("A person")]
public class Contact(string name, int age)
{
    [Label("The name")] public string Name { get; set; } = name;
    public int Age { get; } = age;
}

public static class Labels
{
    public static IEnumerable<string> Of(Type t) =>
        t.GetProperties().Select(p => $"{p.Name}: {p.GetCustomAttribute<LabelAttribute>()?.Text ?? "(no label)"}");
}

// Example: constructing generic types at run time and finding implementations
// Module: csharp/20-reflection-and-source-generators (basics)
// Tests: dotnet test --filter "FullyQualifiedName~GenericTests"
using System.Collections;
using System.Reflection;

namespace Examples;

public interface IPlugin { string Name { get; } }
public class HelloPlugin : IPlugin { public string Name => "hello"; }

public static class Generics
{
    public static IList CreateList(Type itemType)
    {
        var listType = typeof(List<>).MakeGenericType(itemType);        // List<int> built at run time
        return (IList)Activator.CreateInstance(listType)!;
    }

    public static IReadOnlyList<Type> FindPlugins() => Assembly.GetExecutingAssembly().GetTypes()
        .Where(x => typeof(IPlugin).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
        .ToList();
}

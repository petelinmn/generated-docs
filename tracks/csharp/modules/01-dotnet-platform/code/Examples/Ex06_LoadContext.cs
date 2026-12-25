// Example: the same assembly loaded into two AssemblyLoadContexts gives two different types.
// Module: csharp/01-dotnet-platform (expert)
// Tests: dotnet test --filter "FullyQualifiedName~LoadContext"
using System.Reflection;
using System.Runtime.Loader;

namespace Examples;

public sealed class PluginMarker;

public static class LoadContextDemo
{
    public static (bool SameName, bool SameType, bool Castable) LoadTwice()
    {
        var context = new AssemblyLoadContext("plugin", isCollectible: true);
        try
        {
            Assembly copy = context.LoadFromAssemblyPath(typeof(PluginMarker).Assembly.Location);
            Type original = typeof(PluginMarker);
            Type loaded = copy.GetType(original.FullName!)!;
            object instance = Activator.CreateInstance(loaded)!;

            return (original.FullName == loaded.FullName, original == loaded, instance is PluginMarker);
        }
        finally
        {
            context.Unload(); // collectible contexts can be unloaded once nothing references them
        }
    }
}

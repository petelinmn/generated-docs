---
title: "02 · Assembly loading: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Assembly loading: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~60 min

## A plugin: three projects

The shop wants to add discounts without rebuilding the service. Three assemblies are needed: a shared **contract**, the program and the plugin. The program and the plugin know only the contract.

`Contract/IDiscount.cs`:

```csharp
namespace Shop;

public interface IDiscount
{
    string Name { get; }
    decimal Apply(decimal price);
}
```

`Contract/Contract.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
</Project>
```

The plugin:

`Winter/WinterDiscount.cs`:

```csharp
namespace Winter;

public class WinterDiscount : Shop.IDiscount
{
    public string Name => "winter";
    public decimal Apply(decimal price) => price * 0.8m;
}
```

`Winter/Winter.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <EnableDynamicLoading>true</EnableDynamicLoading>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Contract/Contract.csproj" Private="false" ExcludeAssets="runtime" />
  </ItemGroup>
</Project>
```

- `EnableDynamicLoading` puts the dependencies of the plugin and `deps.json` next to it.
- `Private="false"` and `ExcludeAssets="runtime"` forbid copying the contract to the plugin's folder. Why it matters is below.

The program:

`Host/Program.cs`:

```csharp
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Shop;

WeakReference context = Use(Path.GetFullPath(args[0]));
for (var i = 0; context.IsAlive && i < 10; i++)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
}
Console.WriteLine($"unloaded: {!context.IsAlive}");

// A separate method: no variable of Main keeps the plugin alive.
[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Use(string path)
{
    var context = new PluginContext(path);
    Assembly assembly = context.LoadFromAssemblyPath(path);
    foreach (Type type in assembly.GetExportedTypes().Where(typeof(IDiscount).IsAssignableFrom))
    {
        var discount = (IDiscount)Activator.CreateInstance(type)!;
        Console.WriteLine($"{discount.Name}: {discount.Apply(900m)}");
    }
    Console.WriteLine($"{assembly.GetName().Name} lives in {AssemblyLoadContext.GetLoadContext(assembly)!.Name}");
    Console.WriteLine($"Contract lives in {AssemblyLoadContext.GetLoadContext(typeof(IDiscount).Assembly)!.Name}");
    context.Unload();
    return new WeakReference(context);
}

sealed class PluginContext(string path) : AssemblyLoadContext("plugin", isCollectible: true)
{
    private readonly AssemblyDependencyResolver _resolver = new(path);

    protected override Assembly? Load(AssemblyName name) =>
        _resolver.ResolveAssemblyToPath(name) is { } file ? LoadFromAssemblyPath(file) : null;   // null: ask the default context
}
```

`Host/Host.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup><ProjectReference Include="../Contract/Contract.csproj" /></ItemGroup>
</Project>
```

```bash
dotnet build Winter > log.txt
dotnet build Host > log.txt
ls Winter/bin/Debug/net11.0 | grep dll
dotnet Host/bin/Debug/net11.0/Host.dll Winter/bin/Debug/net11.0/Winter.dll
```

```text
Winter.dll
winter: 720.0
Winter lives in plugin
Contract lives in Default
unloaded: True
```

- `AssemblyDependencyResolver` reads `Winter.deps.json` and knows where the plugin's dependencies are.
- `Load` first looks in the plugin. For the contract the answer is `null`: "ask the default context".
- The plugin lives in its own context, the contract in the default one. So both have one interface.
- After `Unload` and garbage collection the context disappeared.

## The most frequent mistake: the contract was copied to the plugin

Let us remove the two attributes from the reference to the contract and build the plugin again.

```bash
sed -i 's/ Private="false" ExcludeAssets="runtime"//' Winter/Winter.csproj
dotnet build Winter > log.txt
ls Winter/bin/Debug/net11.0 | grep dll
dotnet Host/bin/Debug/net11.0/Host.dll Winter/bin/Debug/net11.0/Winter.dll
```

```text
Contract.dll
Winter.dll
Winter lives in plugin
Contract lives in Default
unloaded: True
```

Neither an error nor a discount. The plugin's folder got its own `Contract.dll`, and the context loaded it. Now the plugin's `IDiscount` and the program's `IDiscount` are different types, and `IsAssignableFrom` answers "no". A cast would show it openly:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Runtime.Loader;

string path = typeof(Order).Assembly.Location;
var second = new AssemblyLoadContext("second");
object order = Activator.CreateInstance(second.LoadFromAssemblyPath(path).GetType("Order")!)!;
Console.WriteLine($"{order.GetType().FullName} is Order: {order is Order}");
try { _ = (Order)order; }
catch (InvalidCastException error) { Console.WriteLine(error.Message.Replace(path, "app.dll")); }

public class Order;
```

```text
Order is Order: False
[A]Order cannot be cast to [B]Order. Type A originates from 'app, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null' in the context '"second" System.Runtime.Loader.AssemblyLoadContext #0' at location 'app.dll'. Type B originates from 'app, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null' in the context 'Default' at location 'app.dll'.
```

The message names the same type twice: `[A]Order cannot be cast to [B]Order`. This is a sure sign of two contexts.

Protection in code: return `null` in `Load` at once for names shared by the program, and report it if no suitable type was found in a plugin.

## Unloading

`Unload` is a request and not a command. A context disappears when nobody refers to its objects, types and threads. One subscription to an event of the program keeps the whole plugin:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

string path = Assembly.GetExecutingAssembly().Location;
Console.WriteLine($"clean: {Unloaded(Load(path, keep: false))}");
Console.WriteLine($"with an event subscription: {Unloaded(Load(path, keep: true))}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Load(string path, bool keep)
{
    var context = new AssemblyLoadContext("plugin", isCollectible: true);
    Type type = context.LoadFromAssemblyPath(path).GetType("Plugin")!;
    if (keep)
        AppDomain.CurrentDomain.ProcessExit += type.GetMethod("OnExit")!.CreateDelegate<EventHandler>();
    context.Unload();
    return new WeakReference(context);
}

static bool Unloaded(WeakReference context)
{
    for (var i = 0; context.IsAlive && i < 10; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
    return !context.IsAlive;
}

public static class Plugin
{
    public static void OnExit(object? sender, EventArgs e) { }
}
```

```text
clean: True
with an event subscription: False
```

What usually keeps a context:

- a subscription to an event, a timer, an unfinished task;
- a static dictionary of the program with a plugin type in the key (caches of serializers do this);
- a variable in a method that is still working, which is why loading is in a separate method with `NoInlining`;
- a thread the plugin started and did not stop.

If unloading is needed often and reliably, a separate process is taken.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `Assembly.LoadFile` for every request | types accumulate until a restart | one context per plugin |
| the contract in the plugin's folder | types do not match | `Private="false"`, `ExcludeAssets="runtime"` |
| the contract changes often | all plugins have to be rebuilt | a small stable contract |
| a plugin is considered safe | it can do everything the program can | a process, a container |
| the plugin file is busy and cannot be updated | | copy to a new folder with a version |

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [Create a .NET application with plugins](https://learn.microsoft.com/dotnet/core/tutorials/creating-app-with-plugin-support)
- [Understanding AssemblyLoadContext](https://learn.microsoft.com/dotnet/core/dependency-loading/understanding-assemblyloadcontext)
- [Assembly unloadability](https://learn.microsoft.com/dotnet/standard/assembly/unloadability)

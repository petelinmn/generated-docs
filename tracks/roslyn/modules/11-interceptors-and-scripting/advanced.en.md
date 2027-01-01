---
title: "11 · Interceptors and scripting: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Interceptors and scripting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~40 min

## Continuing a script

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

ScriptState<object> state = await CSharpScript.RunAsync("int count = 2;");
state = await state.ContinueWithAsync("int Price(int id) => id * 100;");
state = await state.ContinueWithAsync("count * Price(3)");
Console.WriteLine(state.ReturnValue);
Console.WriteLine(string.Join(", ", state.Variables.Select(variable => $"{variable.Type.Name} {variable.Name} = {variable.Value}")));
```

```text
600
Int32 count = 2
```

Every step sees the declarations of the past ones: interactive C# consoles work this way. `ScriptState` keeps the variables and the result. It is immutable: one state can be continued in two different ways, but the objects in the variables themselves are shared.

## The price of a run

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis.CSharp.Scripting;

int Loaded() => AppDomain.CurrentDomain.GetAssemblies().Count(assembly => assembly.FullName!.StartsWith('ℛ'));

for (int i = 0; i < 20; i++) await CSharpScript.EvaluateAsync<int>("1 + 2");
Console.WriteLine($"20 EvaluateAsync: {Loaded()} script assemblies");

var run = CSharpScript.Create<int>("1 + 2").CreateDelegate();
for (int i = 0; i < 20; i++) await run();
Console.WriteLine($"20 calls of a delegate: +{Loaded() - 20}");
```

```text
20 EvaluateAsync: 20 script assemblies
20 calls of a delegate: +1
```

Every `EvaluateAsync` creates and loads a new assembly even if the text is the same. Script assemblies are not unloaded while the process lives: a server with an `EvaluateAsync` per request gradually eats the memory. A delegate is one assembly for any number of calls.

## An assembly in memory with unloading

If the code changes often or classes are needed, a script does not fit. Then an assembly is compiled and loaded into its own context.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

WeakReference old = Run("public static class Plugin { public static string Hello(string name) => $\"Hello, {name}\"; }");
for (int i = 0; old.IsAlive && i < 10; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
Console.WriteLine($"unloaded: {!old.IsAlive}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Run(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Plugin", [CSharpSyntaxTree.ParseText(source)], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Release));

    using var stream = new MemoryStream();
    var result = compilation.Emit(stream);
    if (!result.Success) throw new InvalidOperationException(string.Join("\n", result.Diagnostics));

    stream.Position = 0;
    var context = new AssemblyLoadContext("plugin", isCollectible: true);
    Assembly assembly = context.LoadFromStream(stream);
    var hello = assembly.GetType("Plugin")!.GetMethod("Hello")!.CreateDelegate<Func<string, string>>();
    Console.WriteLine($"{hello("Shop")} ({stream.Length > 0}, {assembly.GetName().Name})");
    context.Unload();
    return new WeakReference(context);
}
```

```text
Hello, Shop (True, Plugin)
unloaded: True
```

- `isCollectible: true` allows unloading.
- `Unload()` only asks: the context disappears when nobody refers to its types, objects and delegates. The check through a `WeakReference` confirms it.
- `NoInlining` separates the method so that its local variables do not hold the assembly.
- One forgotten event subscription or a static cache (of a serializer, for example) holds everything.

Load contexts are covered in more detail in the documentation from the sources.

## References and the platform

`TRUSTED_PLATFORM_ASSEMBLIES` contains the paths to all assemblies of the application. A program published as a single file has no paths: the assemblies are inside it. There the package `Basic.Reference.Assemblies` is taken, or reference assemblies are shipped alongside.

## What to choose when

| Needed | Means |
|---|---|
| one expression with data | `CSharpScript` and a delegate |
| an interactive console | `ContinueWithAsync` |
| classes, unloading, debug symbols | `Emit` and `AssemblyLoadContext` |
| an expression without Roslyn | expression trees, `Expression.Compile()` |

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `EvaluateAsync` in a loop | a leak of assemblies, slowness | a delegate in a dictionary |
| the `globals` type is not `public` | an access error | a public type |
| a simultaneous first compilation | superfluous work | `Lazy<T>` |
| expecting immediate unloading | a "leak" in a test | a weak reference and garbage collection |
| cancelling through a `CancellationToken` | an endless loop does not stop | a separate process |

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Scripting API samples](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md)
- [Assembly unloadability](https://learn.microsoft.com/dotnet/standard/assembly/unloadability)

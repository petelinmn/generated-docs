---
title: "Moving to CoreCLR: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Moving to CoreCLR: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What to do right now

1. Switch on entering Play without a domain reload and find the errors.
2. Reset statics: by hand or with attributes.

```csharp
public static class Game
{
    [AutoStaticsCleanup] public static int Score;
    [NoAutoStaticsCleanup] public static readonly int MaxScore = 100;
}
```

3. Unsubscribe from static events.
4. Check code depending on Mono behavior (6.7 has a Project Auditor view).

## Unloading code

```csharp
// CoreCLR can unload code through AssemblyLoadContext, if nothing references it.
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
#pragma warning disable IL2026, IL2058, IL3000   // trimming analyzers, irrelevant here

var free = LoadAndUnload(keepReference: false, out _);
var held = LoadAndUnload(keepReference: true, out var leak);
for (var i = 0; i < 10 && free.IsAlive; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }

Console.WriteLine($"context without references: {(free.IsAlive ? "still loaded" : "unloaded")}");
Console.WriteLine($"context with a reference:   {(held.IsAlive ? "still loaded" : "unloaded")}");
GC.KeepAlive(leak);

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference LoadAndUnload(bool keepReference, out object? kept)
{
    var context = new AssemblyLoadContext("user code", isCollectible: true);
    var assembly = context.LoadFromAssemblyPath(typeof(Marker).Assembly.Location);
    var instance = assembly.CreateInstance(typeof(Marker).FullName!);
    kept = keepReference ? instance : null;       // something long-lived holds the object
    context.Unload();
    return new WeakReference(context);
}

public class Marker { }
```

```text
context without references: unloaded
context with a reference:   still loaded
```

A context is unloaded only if nobody references its objects: a reference from a long-lived object holds the old code.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity 6.7 LTS is now available](https://unity.com/blog/unity-6.7-lts-is-now-available)
- [Unity: Enter Play mode without domain reload](https://docs.unity3d.com/6000.5/Documentation/Manual/domain-reloading.html)
- [.NET: AssemblyLoadContext unloadability](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)

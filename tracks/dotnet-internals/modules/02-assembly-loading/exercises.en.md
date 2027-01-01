---
title: "Exercises: 02 · Assembly loading"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 02 · Assembly loading

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Predict the order

**Task:** in the [example from the overview](overview.en.md) move the line with `XElement` directly to the main program, after `after the call`. When is `System.Xml.XDocument` loaded?

<details>
<summary>Hint</summary>


Which method uses `XElement` now?


</details>

<details>
<summary>Solution</summary>

Before the line `before the call`, and even before the subscription to the event, so it is not in the output: the main program is a method too and is compiled as a whole before its first line. To see the loading, the code with the library is moved to a separate method.

</details>

## 2. Find what keeps the plugin

**Task:** explain the output and fix it without changing the plugin.

<details>
<summary>Hint</summary>


What is the program subscribed to?


</details>

<details>
<summary>Solution</summary>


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

The event `ProcessExit` keeps the delegate, the delegate keeps the method, the method keeps the type and the whole context. The fix: the program remembers the delegate and unsubscribes before `Unload`. It is better if the contract has `IDisposable` and the plugin cleans up after itself.


</details>

## 3. A conflict of versions

**Task:** the plugin "Winter" needs `Newtonsoft.Json` 12, the program needs 13. Describe what happens when the plugin is loaded through `PluginContext` from the [advanced part](advanced.en.md) and through `Assembly.LoadFrom`.

<details>
<summary>Hint</summary>


Whom does each way ask first?


</details>

<details>
<summary>Solution</summary>

- `PluginContext`: `Load` finds version 12 in the plugin's folder. Both versions live in the process, each in its own context. `JObject` must not be passed through the contract: the types are different.
- `Assembly.LoadFrom`: the plugin gets into the default context, which already has 13. The version is not lower than requested, so the plugin gets 13. Most often it works; if a method no longer exists, there is a `MissingMethodException`.

</details>

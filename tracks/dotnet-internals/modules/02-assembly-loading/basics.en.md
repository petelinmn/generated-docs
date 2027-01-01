---
title: "02 · Assembly loading: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Assembly loading: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the runtime and IL](../01-runtime-and-il/overview.en.md) · **Time:** ~45 min

## What this module is about

The order service worked on the developer's computer and fell at the start on a server: `Could not load file or assembly…`. To understand such an error one has to know where a program looks for libraries. After the module the reader can:

- explain the purpose of the files next to a program;
- say when an assembly will be loaded;
- analyse a loading error step by step.

## Model: a workshop with an inventory

A master does not put all the tools on the table in the morning. They take the needed one when they reach the operation. An inventory hangs on the wall: which tool is in which box. If a tool is not in the inventory or the box is empty, the work stops, and not in the morning but in the middle of the day.

```mermaid
flowchart TD
  A["a type from Humanizer is needed"] --> B{"is the assembly loaded?"}
  B -->|yes| Z["use it"]
  B -->|no| C{"is it in the list<br/>deps.json + .NET?"}
  C -->|yes| D["load the file"] --> Z
  C -->|no| E["the Resolving event"]
  E -->|nobody helped| F["FileNotFoundException"]
```

## What lies next to a program

```bash
dotnet new console -o shop > log.txt
cd shop && dotnet add package Humanizer.Core --version 2.14.1 > ../log.txt && dotnet build -o out > ../log.txt
ls out
cat out/shop.runtimeconfig.json
```

```text
Humanizer.dll
shop.deps.json
shop.dll
shop.exe
shop.pdb
shop.runtimeconfig.dev.json
shop.runtimeconfig.json
{
  "runtimeOptions": {
    "tfm": "net11.0",
    "framework": {
      "name": "Microsoft.NETCore.App",
      "version": "11.0.0"
    },
    "configProperties": {
      "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization": false
    }
  }
}
```

- **`Humanizer.dll`** is a library from NuGet copied by the build.
- **`shop.deps.json`** is the inventory: which packages, versions and files belong to the program.
- **`shop.runtimeconfig.json`**: .NET 11.0.0 is needed. 11.0.7 fits too: patches are taken automatically. .NET 12 does not fit by default.
- `runtimeconfig.dev.json` is needed only on the developer's machine.

The libraries of .NET itself are not here: they lie in a common folder and are called the **shared framework**. When publishing with `--self-contained` they are placed next to the program.

## When it happens

Let us return to the [example from the overview](overview.en.md).

```text
before the call
  loaded System.Xml.XDocument
  ...
inside
```

The line `loaded` comes before `inside`: on entering a method the runtime compiles the whole of it and loads assemblies on the way. Two consequences follow:

- a missing library is found not at the start but on the first call of a method that uses it;
- `try/catch` inside the same method does not catch the error: the method has not started working yet.

## How to analyse a loading error

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection;
using System.Runtime.Loader;

AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    Console.WriteLine($"asked for {name.Name} {name.Version}");
    return null;
};
try { Assembly.Load("Shop.Reports, Version=2.0.0.0"); }
catch (FileNotFoundException error) { Console.WriteLine($"{error.GetType().Name}: {error.FileName}"); }
```

```text
asked for Shop.Reports 2.0.0.0
FileNotFoundException: Shop.Reports, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null
```

The `Resolving` event is the last chance to hint where the file is. If there is no hint, an exception comes with the full name: a name, a version, a culture, a key.

| Error | Means | What to check |
|---|---|---|
| `FileNotFoundException` | the file is not in the list or on the disk | is the package in the program's project; was everything published |
| `FileLoadException` | the file is there but the version is wrong | which packages require different versions |
| `BadImageFormatException` | it is not a .NET assembly or the bitness is wrong | a native `.dll`, x86 instead of x64 |
| `TypeLoadException`, `MissingMethodException` | another version was loaded | the version in `deps.json` |
| "You must install or update .NET" | the needed runtime is absent | `dotnet --list-runtimes` |

## When to use

**The knowledge from this module is needed** for errors after publishing, for plugins, for a conflict of versions.

**Not needed:** calling `Assembly.LoadFrom` in an ordinary application.

| A way to connect code | When it fits | Drawback |
|---|---|---|
| a package reference | almost always | known at build time |
| `AssemblyLoadContext` | plugins in the same process | no protection, difficult unloading |
| a separate process | someone else's code, different .NET versions | exchange over a network or a pipe |
| a [code generator](../../../roslyn/modules/07-source-generators/overview.en.md) | an extension at build time | cannot be added later |

## Try it yourself

<details>
<summary>Delete `Humanizer.dll` from the folder `out` and run `dotnet shop.dll`. What happens?</summary>


It prints `Hello, World!`: the library was not needed. Add a call `"case".Pluralize()` from Humanizer to `Program.cs`, and `FileNotFoundException` appears with the full name of the assembly.


</details>

<details>
<summary>Delete `shop.deps.json`. Does the program start?</summary>


Yes: without the inventory the host takes all `.dll` files from the program's folder.


</details>

<details>
<summary>Change the version in `runtimeconfig.json` to `12.0.0`. What does the start say?</summary>


That the needed runtime is absent, and it lists the installed ones.


</details>

## Beginner mistakes

- ❌ Copying only `app.dll` to a server → ✅ `dotnet publish` and the whole folder.
- ❌ Catching a loading error in the same method → ✅ in the calling one, and the method must not be inlined.
- ❌ Adding a package to a library and forgetting the program → ✅ the program refers to the library project, then packages come by themselves.
- ❌ `Assembly.LoadFrom` with a path from the current folder → ✅ a path from `AppContext.BaseDirectory`.

## Summary

- The inventory (`deps.json`) and the runtime version (`runtimeconfig.json`) lie next to the program.
- An assembly is loaded when a method that needs it is compiled.
- The name in the exception says what was missing, and the type of the exception says why.

**Next:** the assembly is loaded, the types are known. What an object of such a type looks like in memory is in [module 03](../03-type-system-and-layout/overview.en.md).

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [Default probing](https://learn.microsoft.com/dotnet/core/dependency-loading/default-probing)
- [Managed assembly loading algorithm](https://learn.microsoft.com/dotnet/core/dependency-loading/loading-managed)
- [Select which .NET version to use](https://learn.microsoft.com/dotnet/core/versions/selection)

---
title: "02 · Assembly loading"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 02-assembly-loading
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Assembly loading

🌐 [Русский](overview.ru.md) · **English**

> An assembly is loaded at the moment the runtime needs a type from it. A list next to the program decides where to look for it, and for plugins your own load context does.

## In brief

The module is about how a program finds its libraries, what `FileNotFoundException` at the start means and how to connect and disconnect plugins.

## Key ideas

- The list of libraries is in `app.deps.json`, the needed version of .NET is in `app.runtimeconfig.json`.
- Loading is lazy: an assembly appears when a method that needs it is compiled.
- **A load context** (`AssemblyLoadContext`) is a separate world of names: two versions of one library can live in two contexts.
- A type is "a name + an assembly + a context". One file loaded twice gives two different types.
- A context can be unloaded if nobody refers to it.

## Minimal example

`app.cs`:

```csharp
AppDomain.CurrentDomain.AssemblyLoad += (_, e) => Console.WriteLine($"  loaded {e.LoadedAssembly.GetName().Name}");
Console.WriteLine("before the call");
Report();
Console.WriteLine("after the call");

static void Report()
{
    Console.WriteLine("inside");
    Console.WriteLine(new System.Xml.Linq.XElement("order", 1001));
}
```

```text
  loaded System.Runtime.InteropServices
  loaded System.Text.Encoding.Extensions
  loaded System.Threading
before the call
  loaded System.Xml.XDocument
  loaded System.Private.Xml.Linq
  loaded System.Private.Xml
inside
  loaded System.Memory
  loaded System.Threading.Thread
  loaded System.Collections
<order>1001</order>
after the call
```

The XML library was loaded not at the start and not at the line with `XElement` but on entering `Report`: to compile a method, its types have to be known.

## When to use it and when not

| Situation | Solution |
|---|---|
| an ordinary application | nothing has to be done |
| plugins from other teams | an `AssemblyLoadContext` of its own for each |
| untrusted code | a separate process or container: a context does not protect |
| one program, two versions of a library | a context or, better, an update |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what lies next to a program, when and from where an assembly is loaded |
| [2. Advanced](advanced.en.md) | plugins, `AssemblyLoadContext`, a shared contract, unloading |
| [3. Expert](expert.en.md) | the search order, why a context does not unload, the host log, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 02-assembly-loading level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 02-assembly-loading level 6` |

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

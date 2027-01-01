---
title: "02 · Assembly loading: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Assembly loading: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## The search order

When a context needs an assembly by name:

1. It is already loaded in this context and its version is not lower than requested: take it.
2. For a custom context, call `Load`. If it returned not `null`, done.
3. Ask the default context: the list `TRUSTED_PLATFORM_ASSEMBLIES` made by the host.
4. For translations, satellite assemblies (`ru/Shop.resources.dll`).
5. The `Resolving` event of the context, then `AppDomain.AssemblyResolve`.
6. `FileNotFoundException`.

Versions are compared simply: in the default context the same or a newer one fits. There are no more version redirects (`bindingRedirect`) from .NET Framework.

## Which context a call uses

| Call | Where it loads |
|---|---|
| ordinary use of a type | the context of the assembly where the code is written |
| `Assembly.Load(name)` | the context of the calling assembly |
| `Type.GetType("Shop.Order, Shop")` | the same |
| `Assembly.LoadFrom(path)` | the default one; dependencies are searched in the same folder |
| `Assembly.LoadFile(path)` | a new context for every path |
| `Assembly.Load(byte[])` | a new context |
| `context.LoadFromAssemblyPath` | the given one |

`Type.GetType` in the code of the *program* looks for a plugin's type in the wrong place: the calling assembly is the program. It is changed for a while through `AssemblyLoadContext.EnterContextualReflection`.

## What the host decides

Before managed code starts, the host chooses the runtime version and puts together the list of files. Its log is turned on by the variables `DOTNET_HOST_TRACE` and `DOTNET_HOST_TRACEFILE`.

```bash
export DOTNET_HOST_TRACE=1 DOTNET_HOST_TRACEFILE=host.txt
dotnet Host/bin/Debug/net11.0/Host.dll Winter/bin/Debug/net11.0/Winter.dll > out.txt
grep -oE "lowest requested version='[0-9.]+', found version='[0-9.]+'" host.txt
grep -oE "Executing as a [a-z-]+ app" host.txt
```

```text
lowest requested version='11.0.0', found version='11.0.1'
Executing as a framework-dependent app
```

| The `rollForward` setting | What it allows |
|---|---|
| `LatestPatch` | only patches: 11.0.x |
| `Minor` (default) | 11.1 if there is no 11.0 |
| `Major` | 12.0 if there is no 11.x |
| `LatestMajor` | the newest installed one |
| `Disable` | an exact match |

If a package is both in the shared framework and next to the program, the host takes the one with the higher assembly version.

## Native libraries

`[LibraryImport("shop")]` looks for `shop.dll`, `libshop.so`, `libshop.dylib` in the folders `runtimes/<rid>/native` from `deps.json`. A rule of your own is set through `NativeLibrary.SetDllImportResolver` or the method `LoadUnmanagedDll` of a context.

## Gotchas

- **Two copies of static fields.** A library in two contexts has two caches and two "singletons".
- **`AsyncLocal`, `ThreadStatic` and created threads** may keep a collectible context.
- **Inlining** may move loading to the calling method: `NoInlining` is set to catch the error.
- **`Assembly.Location` is empty** for assemblies from a byte array and in a single-file publication. The path of the program is `AppContext.BaseDirectory`.
- **ReadyToRun** is not used for assemblies in a collectible context: the JIT compiles the code.

> ⚠️ To verify: the behaviour of ReadyToRun in collectible contexts is described from the documentation and may change.

## Interview questions

<details>
<summary>When is an assembly loaded?</summary>


When the runtime first resolves its type, usually while compiling a method.


</details>

<details>
<summary>How do `Load`, `LoadFrom`, `LoadFile` differ?</summary>


By name through the search rules; by path to the default context; by path to a new context.


</details>

<details>
<summary>Why `[A]Order cannot be cast to [B]Order`?</summary>


The assembly is loaded in two contexts, and the types are different.


</details>

<details>
<summary>Can an assembly be unloaded?</summary>


Only together with a collectible context (`isCollectible: true`) and when there are no references.


</details>

<details>
<summary>How to find what keeps a context?</summary>


Take a dump, find the `LoaderAllocator` object or the plugin's types and call `gcroot`.


</details>

<details>
<summary>Did `AssemblyLoadContext` replace application domains?</summary>


Isolation of names and unloading, yes; security and a forced stop, no.


</details>

<details>
<summary>Package A needs library 1.0, package B needs 2.0. What happens?</summary>


NuGet chooses one version, 2.0, for the whole program. If a method that A needs was removed in it, there is a `MissingMethodException`.


</details>

<details>
<summary>Why `deps.json` if the files are in the folder anyway?</summary>


It knows about versions, translations, native libraries by platform and the shared framework.


</details>

<details>
<summary>Why did `catch` not catch `FileNotFoundException`?</summary>


The error happened while this method was being compiled, before entering `try`.


</details>

<details>
<summary>Is a context suitable for running someone else's code?</summary>


No. The code works with the permissions of the process.


</details>

## Code review checklist

- `Load` returns `null` for shared assemblies.
- The contract does not get into the plugin's folder.
- References to plugin objects are not kept in static fields.
- There is a clear error if no types were found.
- There is one context per plugin and not per call.
- Paths are built from `AppContext.BaseDirectory`.

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [Managed assembly loading algorithm](https://learn.microsoft.com/dotnet/core/dependency-loading/loading-managed)
- [Host tracing](https://github.com/dotnet/runtime/blob/main/docs/design/features/host-tracing.md)
- [Native library loading](https://learn.microsoft.com/dotnet/standard/native-interop/native-library-loading)

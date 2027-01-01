---
title: "11 · Native AOT and trimming: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT and trimming: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Without the JIT

`app.cs`:

```csharp
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

Console.WriteLine($"code can be created: {RuntimeFeature.IsDynamicCodeSupported}");
Expression<Func<int, int>> discount = price => price - 100;
Console.WriteLine($"expression: {discount.Compile()(900)}");
try { Console.WriteLine(new System.Reflection.Emit.DynamicMethod("Total", typeof(int), []).Name); }
catch (PlatformNotSupportedException) { Console.WriteLine("Reflection.Emit: PlatformNotSupportedException"); }
```

```bash
dotnet build app.cs -c Release -o out > build.txt; echo "default file-based app:"; dotnet out/app.dll
dotnet build app.cs -c Release -p:PublishAot=false -o out2 > build.txt; echo "PublishAot=false:"; dotnet out2/app.dll
```

```text
default file-based app:
code can be created: False
expression: 800
Reflection.Emit: PlatformNotSupportedException
PublishAot=false:
code can be created: True
expression: 800
Total
```

`PublishAot` in a project switches the runtime settings already in an ordinary start: the program behaves like the future native file. The difference is visible:

- **Expression trees** work but are **interpreted**: the result is the same, the speed is tens of times lower. There is no error, there is a slow library.
- **`Reflection.Emit`** throws an exception. Proxies of older mocking libraries and ORMs are built on it.

## Two ways in one method

`app.cs`:

```csharp
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

Console.WriteLine(Mapper.Copy(5));

static class Mapper
{
    public static string Copy(int value) => RuntimeFeature.IsDynamicCodeSupported ? Fast(value) : Slow(value);

    [RequiresDynamicCode("Builds a method at run time.")]
    private static string Fast(int value) => $"generated code: {value}";
    private static string Slow(int value) => $"reflection: {value}";
}
```

```bash
dotnet build app.cs -c Release -o out | grep -c "warning IL"
dotnet out/app.dll
```

```text
0
reflection: 5
```

The analyzer understands `RuntimeFeature.IsDynamicCodeSupported`: inside this branch `[RequiresDynamicCode]` is allowed. In an AOT build the branch becomes a constant `false`, and `Fast` does not get into the file. This way a library stays fast with the JIT and working without it.

## What is inside a native file

Machine code, the garbage collector, the thread pool, a minimum of metadata. There is no IL, no JIT, no [compilation tiers](../04-jit/overview.en.md), no assembly loading.

| Topic | Consequence |
|---|---|
| generics | every combination with a struct has to be known at build time; `MakeGenericType` with a struct may find no code |
| an execution profile | none: the compiler does not know which branch is hot |
| the processor | a common instruction set by default; `IlcInstructionSet` sets a newer one, but the file does not start on an old processor |
| static fields | some are computed at build time |
| stack traces | exist, without line numbers if there are no symbols |
| diagnostics | counters and traces are turned on by the property `EventSourceSupport`; `dotnet-dump` does not read the managed heap, the system debugger is used |

> ⚠️ To verify: the table is made from the .NET documentation and was not checked on a finished native file.

## Size

What makes the file bigger: `System.Linq.Expressions`, `HttpClient` with TLS, formatting for all languages, reflection over properties. What helps:

| Property | Effect |
|---|---|
| `OptimizationPreference=Size` | the compiler chooses short code |
| `InvariantGlobalization=true` | no data about languages and calendars |
| `StackTraceSupport=false` | no method names in traces |
| `UseSystemResourceKeys=true` | no texts of runtime errors |

The last two save little and deprive you of diagnostics. Usually they are not worth it.

## A library ready for AOT

1. `<IsAotCompatible>true</IsAotCompatible>`: analyzers and a mark in the assembly.
2. Zero warnings; what cannot be fixed gets `Requires…` on the public method.
3. A checking program that uses the library and is published with `PublishAot` in the build pipeline.

The third item matters: the analyzer sees only its own code, and the packer sees all dependencies.

## Gotchas

- **A type is kept and its constructor is not:** `Activator.CreateInstance` throws `MissingMethodException`.
- **An attribute on a method without warnings** deceives: the callers are afraid for nothing.
- **`typeof(T).Name`** works after trimming: the name of a type is kept.
- **Running on Alpine** needs a build on Alpine: the C library is different.
- **An AOT file from a new Linux system** does not start on an old one: `glibc` must not be older than that of the build.

## Interview questions

<details>
<summary>How does trimming differ from AOT?</summary>


The first removes extra IL, the second also compiles the rest before the start.


</details>

<details>
<summary>Why does `Type.GetType(name)` break?</summary>


The packer does not see which type is needed and may remove it.


</details>

<details>
<summary>How does ReadyToRun differ from Native AOT?</summary>


The file has both machine code and IL; the JIT stays and recompiles what is hot.


</details>

<details>
<summary>Is AOT always faster?</summary>


The start is. Long work not necessarily: there is no profile-guided optimisation.


</details>

<details>
<summary>What does `[DynamicallyAccessedMembers]` do?</summary>


Requires parts of a type to be kept and passes the requirement to the caller.


</details>

<details>
<summary>Why does `JsonSerializer` require a context?</summary>


Reflection is off; the context gives ready code.


</details>

<details>
<summary>Do expression trees work?</summary>


Yes, through an interpreter, slowly.


</details>

<details>
<summary>Can a plug-in be loaded?</summary>


No: the file has no JIT. Plug-ins are a separate process or a native library.


</details>

<details>
<summary>Why is suppressing a warning dangerous?</summary>


The failure happens at the user's, on data the tests did not have.


</details>

<details>
<summary>How to check a library before choosing it?</summary>


Publish a small program with it and count the warnings.


</details>

## Code review checklist

- There are no `IL` warnings; every suppression is proved in a comment.
- JSON types are listed in a context.
- There are no type names from a text.
- Tests run on the published file.
- The build goes on the target system.
- The choice of AOT is confirmed by measuring the start and the size.

## Related materials

- [JIT compilation](../04-jit/overview.en.md)
- [Assemblies and loading](../02-assembly-loading/overview.en.md)
- [Source generators](../../../roslyn/modules/07-source-generators/overview.en.md)
- [Docker](../../../docker/overview.en.md)

## Sources

- [Optimize AOT deployments](https://learn.microsoft.com/dotnet/core/deploying/native-aot/optimizing)
- [Native AOT deployment](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
- [RuntimeFeature.IsDynamicCodeSupported](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.runtimefeature.isdynamiccodesupported)

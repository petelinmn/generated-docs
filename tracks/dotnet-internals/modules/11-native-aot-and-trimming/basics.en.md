---
title: "11 · Native AOT and trimming: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT and trimming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [JIT compilation](../04-jit/overview.en.md), [loading assemblies](../02-assembly-loading/overview.en.md) · **Time:** ~50 min

## What this module is about

The shop writes a utility for cash desks: count a discount and print a receipt. .NET is not installed on the desks, and the utility is started for every receipt. An ordinary build needs the runtime and spends time on the [JIT](../04-jit/overview.en.md). After the module the reader can:

- explain what trimming and Native AOT do;
- understand why code with reflection breaks after them;
- read a warning and fix the reason.

## Model: a suitcase for a trip

An ordinary program is a house: the wardrobes have everything. Trimming packs a suitcase: it read the plan of the trip (`Main` and everything it calls) and took only what is needed. If the plan says "I will take what I am told by phone", the packer does not know what to put in. It warns but closes the suitcase.

```mermaid
flowchart LR
  M["Main"] --> A["Cashier.Print"]
  A --> B["Summer.Apply"]
  T["text from a file: 'Winter'"] -. "not visible" .-> C["Winter.Apply"]
  C --> X["thrown away"]
```

## Three ways of delivery

| | Ordinary | Trimming | Native AOT |
|---|---|---|---|
| what is inside | IL | IL, less of it | machine code |
| JIT at the start | yes | yes | no |
| .NET has to be installed | yes, or brought along | brought along | no |
| one build for all systems | yes | no | no |
| reflection | all of it | partly | partly |
| creating code on the fly | yes | yes | no |

It is turned on by the project property `PublishTrimmed` or `PublishAot` and works only in `dotnet publish`. Native AOT needs the linker of the system: C++ Build Tools on Windows, `clang` on Linux.

> ⚠️ To verify: a finished Native AOT file was not built in this module. By the documentation a "Hello World" program takes a few megabytes and starts faster than an ordinary one; measure your own program yourself.

## What breaks

`app.cs`:

```csharp
#:property PublishAot=false
#:property PublishTrimmed=true
#:property SelfContained=true

string name = args[0];                                   // the name comes from a settings file
Type? type = Type.GetType(name);
Console.WriteLine(type is null ? $"{name}: no such type" : $"{name}: {((IDiscount)Activator.CreateInstance(type)!).Apply(900)}");
Console.WriteLine(new Summer().Apply(900));

interface IDiscount { int Apply(int price); }
class Winter : IDiscount { public int Apply(int price) => price - 100; }
class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll Winter
dotnet publish app.cs -o cut > publish.txt
grep -oE "warning IL[0-9]+" publish.txt | sort -u
echo "after trimming:" && ./cut/app Winter
```

```text
Winter: 800
850
warning IL2057
after trimming:
Winter: no such type
850
```

Before trimming the discount `Winter` was found. After it there is "no such type": not a single line of code creates `Winter`, and the class is thrown away. `Summer` is mentioned explicitly and stayed. The warning IL2057 was about exactly this.

The most unpleasant part: the program did not fail at the build and works until another name appears in the settings.

## Correcting it

Tell about the classes explicitly:

`app.cs`:

```csharp
IDiscount discount = Discounts.Create("winter");
Console.WriteLine(discount.Apply(900));

static class Discounts
{
    private static readonly Dictionary<string, Func<IDiscount>> Known = new() { ["winter"] = () => new Winter(), ["summer"] = () => new Summer() };
    public static IDiscount Create(string name) =>
        Known.TryGetValue(name, out var create) ? create() : throw new ArgumentException($"unknown discount {name}");
}
interface IDiscount { int Apply(int price); }
class Winter : IDiscount { public int Apply(int price) => price - 100; }
class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```text
800
```

The list is visible to the packer, there is no reflection, a misprint in a name gives a clear error. Adding a line to the dictionary for every new discount is a fair price.

## Warnings

`app.cs`:

```csharp
Console.WriteLine(Table.Header(typeof(Order)));

static class Table
{
    public static string Header(Type type) => string.Join(", ", type.GetProperties().Select(property => property.Name));
}
record Order(int Number, decimal Total);
```

```bash
dotnet build app.cs -c Release -o out | grep -oE "warning IL[0-9]+: .{0,150}" | sort -u
```

```text
warning IL2070: 'this' argument does not satisfy 'DynamicallyAccessedMemberTypes.PublicProperties' in call to 'System.Type.GetProperties()'. The parameter 'type' of m
```

We read: `GetProperties` wants to know which properties a type has, and `Type type` does not promise it. Some of the properties may disappear. How to give a promise is in the [advanced file](advanced.en.md).

The rule: **zero warnings mean the program behaves the same after trimming**. One left means the behaviour is unknown.

## When to use

**Fits:** utilities, functions paid by time, small containers, devices.

**Does not fit:** plug-ins (`AssemblyLoadContext`), WPF, reflection-based libraries that were not updated.

| Another way | When |
|---|---|
| ReadyToRun | a faster start, but the JIT and reflection stay |
| self-contained without trimming | one folder, nothing breaks |
| [Go](../../../golang/overview.en.md), [Rust](../../../rust/overview.en.md) | are always built ahead of time |

## Try it yourself

<details>
<summary>Add the line `_ = new Winter();` to the discount example. What changes?</summary>


After trimming `Winter` is found: the class and its constructor are reachable now. But the warning stays.


</details>

<details>
<summary>Pass the name `Summer`. Does it work after trimming?</summary>


Yes: this class is created explicitly. That is why a check with one name proves nothing.


</details>

## Beginner mistakes

- ❌ Turning `IL` warnings off → ✅ fix the reason.
- ❌ Checking only `dotnet run` → ✅ check what was published.
- ❌ Expecting AOT to speed a service up → ✅ it speeds up the start; the JIT optimises long-running code on the way.
- ❌ Building on Windows for Linux → ✅ build on the same system, in a container.

## Summary

- Only reachable code stays.
- A type name from a text is not visible to the packer.
- Warnings are fixed and not hidden.

**Next:** putting the knowledge of the track into an order of actions during an accident is in [module 12](../12-investigations/overview.en.md).

## Related materials

- [JIT compilation](../04-jit/overview.en.md)
- [Assemblies and loading](../02-assembly-loading/overview.en.md)
- [Source generators](../../../roslyn/modules/07-source-generators/overview.en.md)
- [Docker](../../../docker/overview.en.md)

## Sources

- [Native AOT deployment](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
- [Trim self-contained applications](https://learn.microsoft.com/dotnet/core/deploying/trimming/trim-self-contained)
- [Introduction to trim warnings](https://learn.microsoft.com/dotnet/core/deploying/trimming/fixing-warnings)

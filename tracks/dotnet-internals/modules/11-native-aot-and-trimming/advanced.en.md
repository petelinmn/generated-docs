---
title: "11 · Native AOT and trimming: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT and trimming: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A promise instead of a warning

`app.cs`:

```csharp
using System.Diagnostics.CodeAnalysis;

Console.WriteLine(Table.Header(typeof(Order)));

static class Table
{
    public static string Header([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type) =>
        string.Join(", ", type.GetProperties().Select(property => property.Name));
}
record Order(int Number, decimal Total);
```

```bash
dotnet build app.cs -c Release -o out | grep -c "warning IL"
dotnet out/app.dll
```

```text
0
Number, Total
```

The attribute `[DynamicallyAccessedMembers]` says: "I need the public properties of the passed type". The packer sees the call `Header(typeof(Order))` and keeps them. The promise is passed along the chain: whoever calls `Header` with an unknown `Type` gets a warning of their own.

| Attribute | Whom it tells | When |
|---|---|---|
| `[DynamicallyAccessedMembers]` | the packer: keep it | the caller knows the type |
| `[RequiresUnreferencedCode]` | the caller: no promises after trimming | it cannot be fixed |
| `[RequiresDynamicCode]` | the caller: the JIT is needed | code is created |
| `[DynamicDependency]` | the packer: keep this one | a rare case |
| `[UnconditionalSuppressMessage]` | the analyzer: checked by hand | with a proof in a comment |

## JSON without reflection

`app.cs`:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;

var order = new Order(1001, 900);
#pragma warning disable IL2026, IL3050            // what the analyzer warns about
try { Console.WriteLine(JsonSerializer.Serialize<object>(order, new JsonSerializerOptions())); }
catch (InvalidOperationException error) { Console.WriteLine(error.Message[..71]); }
#pragma warning restore IL2026, IL3050
Console.WriteLine(JsonSerializer.Serialize(order, ShopJson.Default.Order));

record Order(int Number, decimal Total);

[JsonSerializable(typeof(Order))]
partial class ShopJson : JsonSerializerContext;
```

```text
Reflection-based serialization has been disabled for this application.
{"Number":1001,"Total":900}
```

An ordinary `JsonSerializer` reads properties through reflection; in programs for AOT it is off, hence the error in the first line. A [generator](../../../roslyn/modules/07-source-generators/overview.en.md) writes the reading and writing code at build time: a faster start and nothing to trim.

In ASP.NET Core the context is added in `ConfigureHttpJsonOptions`. Every request and response type has to be in `[JsonSerializable]`.

## What to replace reflection with

| It was | It became |
|---|---|
| `JsonSerializer` with reflection | `JsonSerializerContext` |
| `new Regex(text)` | `[GeneratedRegex]` |
| `configuration.Get<T>()` | the binding generator: `EnableConfigurationBindingGenerator` |
| `DllImport` | [`LibraryImport`](../../../csharp/overview.en.md) |
| a search for handlers in an assembly | explicit registration |
| `Type.GetType(text)` | a dictionary of factories |
| `Enum.GetValues(typeof(T))` | `Enum.GetValues<T>()` |

## Turning the check on early

Warnings are visible without publishing too. The property `IsAotCompatible` (for libraries) or `PublishAot` (for programs) turns the analyzers on in an ordinary build. File-based programs `dotnet run app.cs` are built with `PublishAot=true` by default, which is why the warnings above appeared at once.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| suppressing IL2026 | a failure at a customer's | a generator or an explicit list |
| trimming and not running tests on the result | the failure is found by others | running the published program |
| a library without AOT support | dozens of warnings inside it | check before choosing |
| serialising `object` | the type is unknown at build time | a concrete type |
| AOT for the sake of image size | a slower build, less diagnostics | compare with trimming and a chiseled image |

## Related materials

- [JIT compilation](../04-jit/overview.en.md)
- [Assemblies and loading](../02-assembly-loading/overview.en.md)
- [Source generators](../../../roslyn/modules/07-source-generators/overview.en.md)
- [Docker](../../../docker/overview.en.md)

## Sources

- [Prepare libraries for trimming](https://learn.microsoft.com/dotnet/core/deploying/trimming/prepare-libraries-for-trimming)
- [Source generation in System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation)
- [Introduction to AOT warnings](https://learn.microsoft.com/dotnet/core/deploying/native-aot/fixing-warnings)

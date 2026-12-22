---
title: "System.Text.Json"
lang: en
track: csharp
kind: module
doc: overview
slug: 12c-system-text-json
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# System.Text.Json

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The built-in .NET JSON library: fast, case-sensitive by default, with source generation for AOT.

## Key ideas

- Create options once.
- Web defaults and general defaults differ.
- Tighten the contract for input.
- Polymorphism only with an explicit type list.
- `JsonSerializerContext` for trimming and AOT.

## Minimal example

```csharp
string json = JsonSerializer.Serialize(new { Id = 1 }, JsonSerializerOptions.Web);
```

## When to use and when not

- ✅ The default choice for JSON in .NET.
- ❌ If you need features only a third-party library has.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | serialization, defaults |
| [2. Advanced](advanced.en.md) | strict contract, converters, polymorphism |
| [3. Expert](expert.en.md) | source generation, streams, DOM, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Basics.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [records](../05-interfaces-structs-records/overview.en.md)
- Alongside: [Minimal API](../14-aspnet-core-minimal-api/overview.en.md), [source generators](../20-reflection-and-source-generators/overview.en.md), [Refit](../../libraries/refit/overview.en.md)
- [Go I/O and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Rust I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- ASP.NET Core: [Minimal APIs](../../../aspnet-core/modules/04-minimal-apis/overview.en.md)
- Strings and text: [02a · Strings and text in .NET](../02a-strings-and-text/overview.en.md) — comparison, cultures, Unicode, encodings, formatting, regular expressions

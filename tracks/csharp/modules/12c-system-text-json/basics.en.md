---
title: "System.Text.Json: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# System.Text.Json: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [records](../05-interfaces-structs-records/basics.en.md), [collections](../06-collections-and-generics/basics.en.md) · **Time:** ~1.5 h

## Why it matters

`System.Text.Json` is the built-in JSON library: it turns objects into text (serialization) and back (deserialization). ASP.NET Core uses it.

```csharp
public sealed record Order(int Id, string Customer, OrderStatus Status);

public enum OrderStatus { New, Paid }

public static class Json
{
    // Options cache type metadata: create once and reuse.
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Write(Order order) => JsonSerializer.Serialize(order, Options);

    public static Order? Read(string json) => JsonSerializer.Deserialize<Order>(json, Options);
}
```

[Ex01_Basics.cs](code/Examples/Ex01_Basics.cs)

## Defaults

| Behaviour | `JsonSerializer` without settings | `JsonSerializerDefaults.Web` |
|---|---|---|
| property names | as in C# | camelCase |
| case when reading | sensitive | insensitive |
| numbers from strings | no | yes |

And in both cases:

- enums are written as **numbers** (strings with `JsonStringEnumConverter`);
- fields are skipped without `IncludeFields`;
- unknown properties are silently ignored;
- a missing property gets the default value, even `null` in a non-nullable `string`;
- non-ASCII characters are escaped: `я` → `я`.

ASP.NET Core already applies the web settings, so console code and an API may behave differently.

## Beginner mistakes

- ❌ `new JsonSerializerOptions` per call: metadata is rebuilt. ✅ One static instance.
- ❌ Changing options after first use: `InvalidOperationException`.
- ❌ Not checking the result for `null`: the text `null` gives `null`.

## Related materials

- [Minimal API](../14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [How to serialize and deserialize JSON](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/how-to)
- [Instantiate JsonSerializerOptions](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/configure-options)

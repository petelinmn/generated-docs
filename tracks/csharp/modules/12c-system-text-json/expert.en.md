---
title: "System.Text.Json: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# System.Text.Json: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Layers from the bottom: `Utf8JsonReader`/`Utf8JsonWriter` work directly with UTF-8 bytes; `JsonSerializer` builds type metadata (by reflection or a source generator) and caches it in `JsonSerializerOptions`; `JsonDocument` and `JsonNode` are document models.

## Source generation

```csharp
public sealed record Point(int X, int Y);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Point))]
public sealed partial class AppJsonContext : JsonSerializerContext;

public static class Generated
{
    public static string Write(Point point) => JsonSerializer.Serialize(point, AppJsonContext.Default.Point);
}
```

[Ex05_SourceGen.cs](code/Examples/Ex05_SourceGen.cs)

Metadata is produced at compile time. Reflection-based serialization can break under trimming and Native AOT; the generator solves that. Settings come from the context attribute. See [source generators](../20-reflection-and-source-generators/overview.en.md).

## Streams and unknown JSON

```csharp
public static class Streaming
{
    public static async Task<long> SumAsync(Stream utf8Json, CancellationToken token = default)
    {
        long sum = 0;
        await foreach (var number in JsonSerializer.DeserializeAsyncEnumerable<long>(utf8Json, cancellationToken: token))
            sum += number;
        return sum;
    }

    public static string? FindType(string json)
    {
        // JsonDocument rents pooled memory, so it must be disposed.
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty("type", out var type) ? type.GetString() : null;
    }
}
```

[Ex06_Streaming.cs](code/Examples/Ex06_Streaming.cs)

| API | When |
|---|---|
| `JsonSerializer` | a known type |
| `DeserializeAsyncEnumerable<T>` | a large array item by item |
| `JsonDocument` / `JsonElement` | read-only, few allocations, needs `Dispose` |
| `JsonNode`, `JsonObject` | a mutable tree |
| `Utf8JsonReader` / `Writer` | maximum control and speed |

There are `Serialize`/`Deserialize` overloads for strings and streams; `SerializeToUtf8Bytes` avoids an intermediate string.

## Options reference

| `JsonSerializerOptions` property | Default | Purpose |
|---|---|---|
| `PropertyNamingPolicy` | none | `CamelCase`, `SnakeCaseLower`, `KebabCaseLower` etc. |
| `PropertyNameCaseInsensitive` | `false` | case when reading |
| `DefaultIgnoreCondition` | `Never` | e.g. `WhenWritingNull` |
| `IncludeFields` | `false` | fields |
| `NumberHandling` | `Strict` | numbers in strings |
| `WriteIndented` | `false` | indentation |
| `ReadCommentHandling` | `Disallow` | comments |
| `AllowTrailingCommas` | `false` | trailing commas |
| `MaxDepth` | 0 (meaning 64) | nesting depth |
| `ReferenceHandler` | none | `Preserve`, `IgnoreCycles` |
| `UnmappedMemberHandling` | `Skip` | extra fields |
| `PreferredObjectCreationHandling` | `Replace` | replace or populate existing objects |
| `Encoder` | escaping | what to escape |
| `TypeInfoResolver` | reflection | source of metadata |

| .NET type | In JSON |
|---|---|
| `DateTimeOffset` | an ISO 8601 string |
| `DateOnly` | `"2026-03-01"` |
| `TimeSpan` | `"1.12:00:00"` |
| `byte[]` | a Base64 string |
| `decimal`, `long` | a number with no digits lost in .NET |
| a tuple `(1, 2)` | `{}`: these are fields |

## Gotchas

- Properties are case-sensitive without web settings: the object silently stays empty.
- A `string` without `?` may turn out `null`.
- A `JsonElement` after the document's `Dispose` raises `ObjectDisposedException`; use `Clone()`.
- Options are frozen after first use.
- Serializing through a member-less interface gives `{}`.

### What passes silently and what does not

```csharp
// record Plain(int Id, string Name);
JsonSerializer.Deserialize<Plain>("""{"Id":1,"Id":2}""")!.Id;   // 2 - duplicates are accepted
JsonSerializer.Serialize((1, 2));                              // {}
JsonSerializer.Deserialize<OrderStatus>("42");                 // (OrderStatus)42, no error
JsonSerializer.Serialize(double.NaN);                          // ArgumentException
```

A numeric enum value is not checked for existence: use `Enum.IsDefined`. Comments, trailing commas and nesting deeper than 64 raise `JsonException`. Verified by [ReferenceFactsTests](code/Tests/Tests.cs).

## Other features

| API | Purpose |
|---|---|
| `IJsonOnSerializing`, `IJsonOnDeserialized` etc. | type methods called before and after |
| `DefaultJsonTypeInfoResolver.Modifiers` | alter a type's contract without attributes |
| `JsonConverterFactory` | converters for a family of types |
| `[JsonRequired]`, `[JsonNumberHandling]`, `[JsonConstructor]` | per-member settings |
| `[JsonObjectCreationHandling]` | populate an existing object |
| `ReferenceHandler.Preserve` | keep references with `$id`/`$ref` metadata |
| `JsonIgnoreCondition.WhenWritingDefault` | omit default values |

## Trade-offs and alternatives

`Newtonsoft.Json` is more flexible and lenient with input, but it is a third-party dependency with different defaults: when migrating check case, enums, fields and cycles. For service-to-service traffic with a strict schema consider [gRPC and Protobuf](../../recipes/grpc-service/overview.en.md).

The `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` encoder escapes less; do not embed such output in HTML.

## Interview questions

**1. Why reuse `JsonSerializerOptions`?**

<details><summary>Answer</summary>

They cache type metadata.

</details>

**2. Is reading case-sensitive?**

<details><summary>Answer</summary>

By default yes, with web settings no.

</details>

**3. How do you make a property mandatory?**

<details><summary>Answer</summary>

`required` or `[JsonRequired]`.

</details>

**4. Trick: does `required` forbid `null`?**

<details><summary>Answer</summary>

No: use `RespectNullableAnnotations` or check.

</details>

**5. What happens to unknown fields?**

<details><summary>Answer</summary>

Ignored unless `Disallow` or `[JsonExtensionData]` is set.

</details>

**6. Why source generation?**

<details><summary>Answer</summary>

Trimming and Native AOT.

</details>

**7. `JsonDocument` versus `JsonNode`?**

<details><summary>Answer</summary>

Read-only with pooled memory versus a mutable tree.

</details>

**8. Why is discriminator polymorphism safe?**

<details><summary>Answer</summary>

Only the listed types are allowed.

</details>

**9. How do you process a gigabyte array?**

<details><summary>Answer</summary>

`DeserializeAsyncEnumerable`.

</details>

**10. What about a reference cycle?**

<details><summary>Answer</summary>

An exception, or `IgnoreCycles`; DTOs are better.

</details>

## Cheat sheet

- One options instance.
- Strict settings for input.
- AOT: `JsonSerializerContext`.
- `Dispose` a `JsonDocument`.

## Related materials

- [Source generators](../20-reflection-and-source-generators/overview.en.md)
- [gRPC](../../recipes/grpc-service/overview.en.md)

## Sources

- [Source generation](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation)
- [JSON DOM](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/use-dom)
- [Migrate from Newtonsoft.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/migrate-from-newtonsoft)
- [Character encoding](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/character-encoding)

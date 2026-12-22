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
updated: 2026-12-22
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
| `DictionaryKeyPolicy` | none | naming of dictionary keys (`CamelCase` turned `MyKey` into `myKey`) |
| `IgnoreReadOnlyProperties` | `false` | skip get-only properties when writing |
| `UnknownTypeHandling` | `JsonElement` | what `object` becomes when reading |
| `AllowDuplicateProperties` | `true` | `false` — a repeated property is a `JsonException` |
| `RespectNullableAnnotations` | `false` | `true` — `null` for a non-nullable `string` is a `JsonException` |
| `RespectRequiredConstructorParameters` | `false` | `true` — a missing constructor parameter is an error |
| `IndentSize`, `IndentCharacter`, `NewLine` | 2, space, the system line ending | the look of `WriteIndented` output |
| `DefaultBufferSize` | 16384 | the buffer for stream (de)serialization |

The defaults were read through reflection from `new JsonSerializerOptions()` on .NET 11. There are ready-made instances: `JsonSerializerOptions.Web` (camelCase, case-insensitive reading, numbers from strings) and `JsonSerializerOptions.Strict` (`UnmappedMemberHandling.Disallow`, `RespectNullableAnnotations`, `RespectRequiredConstructorParameters`, `AllowDuplicateProperties = false`); both differ from the defaults only in these properties (verified by comparing all writable properties).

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

Duplicates are rejected only with `AllowDuplicateProperties = false` or `JsonSerializerOptions.Strict` (`JsonException`, verified). A numeric enum value is not checked for existence: use `Enum.IsDefined`. Comments, trailing commas and nesting deeper than 64 raise `JsonException`. Verified by [ReferenceFactsTests](code/Tests/Tests.cs).

## Callbacks

A type can run code before and after (de)serialization: `IJsonOnSerializing`, `IJsonOnSerialized`, `IJsonOnDeserializing`, `IJsonOnDeserialized`.

```csharp
public sealed class Range : IJsonOnDeserialized
{
    public int From { get; set; }
    public int To { get; set; }

    public void OnDeserialized()
    {
        if (From > To) throw new JsonException("From must not exceed To");
    }
}
```

[Ex07_Other.cs](code/Examples/Ex07_Other.cs)

Handy for checking invariants that tie several properties together.

## Customizing the contract

A modifier changes a type's description without attributes, useful for foreign types and application-wide rules:

```csharp
public sealed record Account(string Login, string Password);

public static class Contracts
{
    // Removes a property from the contract without touching the type.
    public static readonly JsonSerializerOptions HidePasswords = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers =
            {
                static info =>
                {
                    for (var i = info.Properties.Count - 1; i >= 0; i--)
                        if (info.Properties[i].Name == "Password") info.Properties.RemoveAt(i);
                },
            },
        },
    };
}
```

[Ex07_Other.cs](code/Examples/Ex07_Other.cs)

This is not data protection by itself: better keep passwords out of response DTOs altogether.

## Converter factory

`JsonConverterFactory` creates a converter for each closed generic type:

```csharp
public readonly record struct Id<T>(int Value);

// One factory serves Id<User>, Id<Order> and every other closed type.
public sealed class IdConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Id<>);

    public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(typeof(IdConverter<>).MakeGenericType(type.GenericTypeArguments))!;

    private sealed class IdConverter<T> : JsonConverter<Id<T>>
    {
        public override Id<T> Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
            new(reader.GetInt32());

        public override void Write(Utf8JsonWriter writer, Id<T> value, JsonSerializerOptions options) =>
            writer.WriteNumberValue(value.Value);
    }
}
```

[Ex07_Other.cs](code/Examples/Ex07_Other.cs)

The example uses `MakeGenericType` and reflection, so it does not suit Native AOT as is.

## Per-member settings

Attributes act selectively:

```csharp
public sealed class Settings
{
    [JsonRequired]
    public string Name { get; set; } = "";

    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int Port { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Retries { get; set; }

    // Filled in place instead of being replaced, so a getter-only list works.
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public List<string> Tags { get; } = ["default"];
}

public sealed class Temperature
{
    [JsonConstructor]
    public Temperature(double celsius) => Celsius = celsius;

    public Temperature() { }

    public double Celsius { get; }
}
```

[Ex07_Other.cs](code/Examples/Ex07_Other.cs)

`Populate` does not work for types with a parameterized constructor, and a struct property needs a setter. `[JsonConstructor]` selects the constructor; parameter names are matched with properties.

## Preserving references

`ReferenceHandler.Preserve` writes `$id` and `$ref` metadata:

```csharp
public sealed class Employee
{
    public string Name { get; set; } = "";
    public Employee? Manager { get; set; }
}

public static class References
{
    // Writes $id and $ref, so identity and cycles survive a round trip.
    public static readonly JsonSerializerOptions Preserve = new() { ReferenceHandler = ReferenceHandler.Preserve };
}
```

[Ex07_Other.cs](code/Examples/Ex07_Other.cs)

It does not work for value types or immutable types. The receiver must understand such JSON, so it usually does not suit a public API.

## Code review checklist

- A new `JsonSerializerOptions` is created on every call: metadata is cached per options instance, so keep one static instance (or use `JsonSerializerOptions.Web`).
- Case and naming do not match the other side (no `PropertyNameCaseInsensitive`/naming policy), so the object silently stays empty.
- Input from outside is read without `RespectNullableAnnotations`/`[JsonRequired]`/`Strict` where missing or `null` fields must be errors; numeric enum values are not checked.
- A `JsonDocument` without `using`, or a `JsonElement` used after the document is disposed (`Clone()` is needed).
- Reflection-based serialization in a trimmed or Native AOT app instead of a `JsonSerializerContext`.
- Domain or EF entities serialized directly (cycles, internal fields, passwords) instead of DTOs.
- `UnsafeRelaxedJsonEscaping` for output that ends up in HTML.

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
- [Custom contracts](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/custom-contracts)
- [Populate properties](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/populate-properties)
- [Preserve references](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/preserve-references)

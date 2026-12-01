---
title: "System.Text.Json: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# System.Text.Json: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A strict contract

Default settings forgive a lot. Tighten them for input:

```csharp
public sealed class CreateUser
{
    public required string Name { get; init; }

    [JsonPropertyName("e_mail")]
    public required string Email { get; init; }

    public int? Age { get; init; }
}

public static class Strict
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        NumberHandling = JsonNumberHandling.Strict,
    };

    public static CreateUser Read(string json) =>
        JsonSerializer.Deserialize<CreateUser>(json, Options) ?? throw new JsonException("Body is null");
}
```

[Ex02_Contract.cs](code/Examples/Ex02_Contract.cs)

- `required`: the property must be present (by itself it does not forbid `null`).
- `RespectNullableAnnotations`: forbids `null` in non-nullable properties.
- `UnmappedMemberHandling.Disallow`: rejects extra fields.
- This checks shape, it is not [validation](../../libraries/fluentvalidation/overview.en.md) of values.
- `RespectNullableAnnotations` does **not** check collection elements (`[null]` gets into a `List<string>`), the top-level value, generic properties or missing fields.
- Duplicate properties are accepted by default and the last one wins. Forbid them with `AllowDuplicateProperties = false` or the `JsonSerializerOptions.Strict` preset.

## Attributes

`[JsonPropertyName]`, `[JsonIgnore]` (with conditions), `[JsonInclude]`, `[JsonPropertyOrder]`, `[JsonConstructor]`, `[JsonExtensionData]` (keep unknown fields), `[JsonConverter]`.

## A custom converter

```csharp
[JsonConverter(typeof(MoneyConverter))]
public readonly record struct Money(decimal Amount, string Currency);

public sealed class MoneyConverter : JsonConverter<Money>
{
    public override Money Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.TokenType == JsonTokenType.String ? reader.GetString()! : throw new JsonException();
        var parts = text.Split(' ');
        return parts.Length == 2 && decimal.TryParse(parts[0], NumberStyles.Number, CultureInfo.InvariantCulture, out var amount)
            ? new Money(amount, parts[1])
            : throw new JsonException($"Not money: {text}");
    }

    public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options) =>
        writer.WriteStringValue(string.Create(CultureInfo.InvariantCulture, $"{value.Amount} {value.Currency}"));
}
```

[Ex03_Converter.cs](code/Examples/Ex03_Converter.cs)

Throw `JsonException` for bad input and use the invariant culture.

## Polymorphism

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Circle), "circle")]
[JsonDerivedType(typeof(Square), "square")]
public abstract record Shape;

public sealed record Circle(double Radius) : Shape;

public sealed record Square(double Side) : Shape;
```

[Ex04_Polymorphism.cs](code/Examples/Ex04_Polymorphism.cs)

- The subtype list is explicit: a client cannot make you create an arbitrary type.
- An unknown discriminator raises `JsonException`.
- By default the discriminator must come first in the object, otherwise `NotSupportedException`; `AllowOutOfOrderMetadataProperties` lifts that at the cost of extra buffering.
- Serializing an undeclared subtype is an error; `UnknownDerivedTypeHandling` changes that.
- The declared type matters: a value declared as `object` is serialized by its runtime type, while one declared as an interface or base type without configuration only by the declared members.

## Cycles

A reference cycle raises `JsonException`. `ReferenceHandler.IgnoreCycles` writes `null` instead of the repeated reference. Usually it is better to return DTOs rather than [EF Core](../15-ef-core/overview.en.md) entities.

## Best practices

- Separate DTOs for the external contract.
- Fix names and enum format explicitly: renaming a property breaks clients.
- Money as `decimal`; send large integers meant for JavaScript as strings.

## Related materials

- [Validation: FluentValidation](../../libraries/fluentvalidation/overview.en.md)
- [EF Core](../15-ef-core/overview.en.md)

## Sources

- [Required properties](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/required-properties)
- [Handle unmapped members](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/missing-members)
- [Polymorphic serialization](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/polymorphism)
- [Write custom converters](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/converters-how-to)
- [Nullable annotations](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/nullable-annotations)

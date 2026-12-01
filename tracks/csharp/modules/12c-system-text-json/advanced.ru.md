---
title: "System.Text.Json: продвинутая теория"
lang: ru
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

# System.Text.Json: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Строгий контракт

Настройки по умолчанию прощают многое. Для входных данных ужесточите их:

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

- `required` — свойство обязано присутствовать (но само по себе не запрещает `null`).
- `RespectNullableAnnotations` — запрещает `null` в ненулевых свойствах.
- `UnmappedMemberHandling.Disallow` — отклоняет лишние поля.
- Это проверка формы, а не [валидация](../../libraries/fluentvalidation/overview.ru.md) значений.
- `RespectNullableAnnotations` **не** проверяет элементы коллекций (`[null]` пройдёт в `List<string>`), значение верхнего уровня, обобщённые свойства и отсутствующие поля.
- Повторяющиеся свойства по умолчанию принимаются, побеждает последнее. Запрет — `AllowDuplicateProperties = false` или набор `JsonSerializerOptions.Strict`.

## Атрибуты

`[JsonPropertyName]`, `[JsonIgnore]` (с условиями), `[JsonInclude]`, `[JsonPropertyOrder]`, `[JsonConstructor]`, `[JsonExtensionData]` (сохранить неизвестные поля), `[JsonConverter]`.

## Свой конвертер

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

Бросайте `JsonException` на неверный вход и используйте инвариантную культуру.

## Полиморфизм

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Circle), "circle")]
[JsonDerivedType(typeof(Square), "square")]
public abstract record Shape;

public sealed record Circle(double Radius) : Shape;

public sealed record Square(double Side) : Shape;
```

[Ex04_Polymorphism.cs](code/Examples/Ex04_Polymorphism.cs)

- Список подтипов задан явно: клиент не может заставить создать произвольный тип.
- Неизвестный дискриминатор — `JsonException`.
- Дискриминатор по умолчанию должен стоять первым в объекте, иначе `NotSupportedException`; это снимает `AllowOutOfOrderMetadataProperties` ценой дополнительной буферизации.
- Незаявленный подтип при сериализации — ошибка; поведение меняет `UnknownDerivedTypeHandling`.
- Тип параметра важен: объект, объявленный как `object`, сериализуется по фактическому типу, а объявленный интерфейсом или базовым типом без настройки — только по объявленным членам.

## Циклы

Ссылочный цикл даёт `JsonException`. `ReferenceHandler.IgnoreCycles` пишет `null` вместо повторной ссылки. Обычно правильнее отдавать DTO, а не сущности [EF Core](../15-ef-core/overview.ru.md).

## Лучшие практики

- Отдельные DTO для внешнего контракта.
- Имена и формат перечислений фиксируйте явно: переименование свойства ломает клиентов.
- Деньги — `decimal`; большие целые для JavaScript передавайте строками.

## Связанные материалы

- [Валидация: FluentValidation](../../libraries/fluentvalidation/overview.ru.md)
- [EF Core](../15-ef-core/overview.ru.md)

## Источники

- [Required properties](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/required-properties)
- [Handle unmapped members](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/missing-members)
- [Polymorphic serialization](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/polymorphism)
- [Write custom converters](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/converters-how-to)
- [Nullable annotations](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/nullable-annotations)

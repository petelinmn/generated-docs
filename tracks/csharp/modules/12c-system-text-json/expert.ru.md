---
title: "System.Text.Json: экспертная теория"
lang: ru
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

# System.Text.Json: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Слои снизу вверх: `Utf8JsonReader`/`Utf8JsonWriter` работают прямо с байтами UTF-8; `JsonSerializer` строит метаданные типа (рефлексией или генератором кода) и кэширует их в `JsonSerializerOptions`; `JsonDocument` и `JsonNode` — модели документа.

## Генерация кода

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

Метаданные создаются при компиляции. Сериализация через рефлексию может ломаться при обрезке (trimming) и Native AOT; генератор решает эту проблему. Настройки задаются атрибутом контекста. См. [генераторы кода](../20-reflection-and-source-generators/overview.ru.md).

## Потоки и неизвестный JSON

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

| API | Когда |
|---|---|
| `JsonSerializer` | известный тип |
| `DeserializeAsyncEnumerable<T>` | большой массив по элементам |
| `JsonDocument` / `JsonElement` | только чтение, мало аллокаций, нужен `Dispose` |
| `JsonNode`, `JsonObject` | изменяемое дерево |
| `Utf8JsonReader` / `Writer` | максимальный контроль и скорость |

Для строк и потоков есть перегрузки `Serialize`/`Deserialize`; `SerializeToUtf8Bytes` избегает промежуточной строки.

## Настройки: справочник

| Свойство `JsonSerializerOptions` | По умолчанию | Назначение |
|---|---|---|
| `PropertyNamingPolicy` | нет | `CamelCase`, `SnakeCaseLower`, `KebabCaseLower` и др. |
| `PropertyNameCaseInsensitive` | `false` | регистр при чтении |
| `DefaultIgnoreCondition` | `Never` | например, `WhenWritingNull` |
| `IncludeFields` | `false` | поля |
| `NumberHandling` | `Strict` | числа в строках |
| `WriteIndented` | `false` | отступы |
| `ReadCommentHandling` | `Disallow` | комментарии |
| `AllowTrailingCommas` | `false` | висячие запятые |
| `MaxDepth` | 0 (означает 64) | глубина вложенности |
| `ReferenceHandler` | нет | `Preserve`, `IgnoreCycles` |
| `UnmappedMemberHandling` | `Skip` | лишние поля |
| `PreferredObjectCreationHandling` | `Replace` | заменять или заполнять существующие объекты |
| `Encoder` | экранирующий | что экранировать |
| `TypeInfoResolver` | рефлексия | источник метаданных |
| `DictionaryKeyPolicy` | нет | имена ключей словаря (`CamelCase` превратил `MyKey` в `myKey`) |
| `IgnoreReadOnlyProperties` | `false` | пропускать свойства только для чтения при записи |
| `UnknownTypeHandling` | `JsonElement` | чем становится `object` при чтении |
| `AllowDuplicateProperties` | `true` | `false` — повтор свойства даёт `JsonException` |
| `RespectNullableAnnotations` | `false` | `true` — `null` для `string` без `?` даёт `JsonException` |
| `RespectRequiredConstructorParameters` | `false` | `true` — отсутствующий параметр конструктора — ошибка |
| `IndentSize`, `IndentCharacter`, `NewLine` | 2, пробел, системный перевод строки | вид вывода `WriteIndented` |
| `DefaultBufferSize` | 16384 | буфер для (де)сериализации через поток |

Значения по умолчанию прочитаны рефлексией из `new JsonSerializerOptions()` на .NET 11. Есть готовые экземпляры: `JsonSerializerOptions.Web` (camelCase, чтение без учёта регистра, числа из строк) и `JsonSerializerOptions.Strict` (`UnmappedMemberHandling.Disallow`, `RespectNullableAnnotations`, `RespectRequiredConstructorParameters`, `AllowDuplicateProperties = false`); оба отличаются от значений по умолчанию только этими свойствами (проверено сравнением всех изменяемых свойств).

| Тип .NET | В JSON |
|---|---|
| `DateTimeOffset` | строка ISO 8601 |
| `DateOnly` | `"2026-03-01"` |
| `TimeSpan` | `"1.12:00:00"` |
| `byte[]` | строка Base64 |
| `decimal`, `long` | число без потери разрядов в .NET |
| кортеж `(1, 2)` | `{}`: это поля |

## Подвохи

- Свойства чувствительны к регистру без веб-настроек: объект тихо остаётся пустым.
- `string` без `?` может оказаться `null`.
- `JsonElement` после `Dispose` документа бросает `ObjectDisposedException`; нужен `Clone()`.
- Настройки замораживаются после первого использования.
- Сериализация через интерфейс без членов даёт `{}`.

### Что проходит молча, а что нет

```csharp
// record Plain(int Id, string Name);
JsonSerializer.Deserialize<Plain>("""{"Id":1,"Id":2}""")!.Id;   // 2 - duplicates are accepted
JsonSerializer.Serialize((1, 2));                              // {}
JsonSerializer.Deserialize<OrderStatus>("42");                 // (OrderStatus)42, no error
JsonSerializer.Serialize(double.NaN);                          // ArgumentException
```

Дубликаты отклоняются только с `AllowDuplicateProperties = false` или `JsonSerializerOptions.Strict` (`JsonException`, проверено). Числовое значение перечисления не проверяется на существование: проверяйте `Enum.IsDefined`. Комментарии, висячие запятые и вложенность глубже 64 дают `JsonException`. Проверено тестами [ReferenceFactsTests](code/Tests/Tests.cs).

## Обратные вызовы

Тип может выполнить код до и после (де)сериализации: `IJsonOnSerializing`, `IJsonOnSerialized`, `IJsonOnDeserializing`, `IJsonOnDeserialized`.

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

Удобно для проверки инвариантов, связывающих несколько свойств.

## Изменение контракта

Модификатор меняет описание типа без атрибутов — полезно для чужих типов и правил на всё приложение:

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

Это не защита данных сама по себе: пароли лучше вообще не помещать в DTO ответа.

## Фабрика конвертеров

`JsonConverterFactory` создаёт конвертер для каждого закрытого обобщённого типа:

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

Пример использует `MakeGenericType` и рефлексию, поэтому не годится для Native AOT как есть.

## Настройка отдельных членов

Атрибуты действуют точечно:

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

`Populate` не работает для типов с конструктором с параметрами, а структуре в таком свойстве нужен setter. `[JsonConstructor]` выбирает конструктор; имена параметров сопоставляются со свойствами.

## Сохранение ссылок

`ReferenceHandler.Preserve` пишет метаданные `$id` и `$ref`:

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

Не работает для типов-значений и неизменяемых типов. Такой JSON должен понимать и получатель, поэтому для внешнего API он обычно не подходит.

## Чек-лист code review

- Новый `JsonSerializerOptions` создаётся при каждом вызове: метаданные кэшируются в экземпляре параметров, поэтому держите один статический экземпляр (или используйте `JsonSerializerOptions.Web`).
- Регистр и имена не совпадают с другой стороной (нет `PropertyNameCaseInsensitive`/политики имён), и объект молча остаётся пустым.
- Внешний ввод читается без `RespectNullableAnnotations`/`[JsonRequired]`/`Strict` там, где отсутствующие или `null`-поля должны быть ошибкой; числовые значения перечислений не проверяются.
- `JsonDocument` без `using` или `JsonElement`, который используется после освобождения документа (нужен `Clone()`).
- Сериализация на рефлексии в приложении с тримингом или Native AOT вместо `JsonSerializerContext`.
- Доменные сущности или сущности EF сериализуются напрямую (циклы, внутренние поля, пароли) вместо DTO.
- `UnsafeRelaxedJsonEscaping` для вывода, который попадает в HTML.

## Компромиссы и альтернативы

`Newtonsoft.Json` гибче и терпимее к входу, но это сторонняя зависимость с другими значениями по умолчанию: при переходе проверяйте регистр, перечисления, поля и циклы. Для межсервисного трафика с жёсткой схемой рассмотрите [gRPC и Protobuf](../../recipes/grpc-service/overview.ru.md).

Кодировщик `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` экранирует меньше; не вставляйте такой результат в HTML.

## Вопросы с собеседований

**1. Почему переиспользуют `JsonSerializerOptions`?**

<details><summary>Ответ</summary>

В них кэшируются метаданные типов.

</details>

**2. Чувствительно ли чтение к регистру?**

<details><summary>Ответ</summary>

По умолчанию да, с веб-настройками нет.

</details>

**3. Как сделать свойство обязательным?**

<details><summary>Ответ</summary>

`required` или `[JsonRequired]`.

</details>

**4. Подвох: запрещает ли `required` значение `null`?**

<details><summary>Ответ</summary>

Нет: для этого `RespectNullableAnnotations` или проверка.

</details>

**5. Что происходит с неизвестными полями?**

<details><summary>Ответ</summary>

Игнорируются, если не задано `Disallow` или `[JsonExtensionData]`.

</details>

**6. Зачем генератор кода?**

<details><summary>Ответ</summary>

Trimming и Native AOT.

</details>

**7. `JsonDocument` против `JsonNode`?**

<details><summary>Ответ</summary>

Только чтение с пулом памяти против изменяемого дерева.

</details>

**8. Чем безопасен полиморфизм с дискриминатором?**

<details><summary>Ответ</summary>

Разрешены только перечисленные типы.

</details>

**9. Как обработать массив на гигабайт?**

<details><summary>Ответ</summary>

`DeserializeAsyncEnumerable`.

</details>

**10. Что с циклом ссылок?**

<details><summary>Ответ</summary>

Исключение, либо `IgnoreCycles`; лучше DTO.

</details>

## Шпаргалка

- Один экземпляр настроек.
- Для входа — строгие настройки.
- AOT — `JsonSerializerContext`.
- `Dispose` для `JsonDocument`.

## Связанные материалы

- [Генераторы кода](../20-reflection-and-source-generators/overview.ru.md)
- [gRPC](../../recipes/grpc-service/overview.ru.md)

## Источники

- [Source generation](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation)
- [JSON DOM](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/use-dom)
- [Migrate from Newtonsoft.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/migrate-from-newtonsoft)
- [Character encoding](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/character-encoding)
- [Custom contracts](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/custom-contracts)
- [Populate properties](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/populate-properties)
- [Preserve references](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/preserve-references)

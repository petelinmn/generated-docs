---
title: "02 · Промпты и структурированный ответ: экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 02-prompts-and-structured-output
part: 1
tags: [dotnet, llm, prompt-engineering, structured-output, json-schema]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 02 · Промпты и структурированный ответ: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник

| Элемент | Поведение |
|---|---|
| `GetResponseAsync<T>(…, useJsonSchemaResponseFormat)` | `null` и `true` — схема в `ResponseFormat`; `false` — текстом в сообщении |
| `GetResponseAsync<T>(…, JsonSerializerOptions)` | настройки схемы и разбора |
| `ChatResponse<T>.Result` | разбирает при обращении; при неудаче — исключение |
| `TryGetResult` | `false` вместо исключения |
| `ChatResponseFormat.Text`, `Json` | текст; любой JSON без схемы |
| `ChatResponseFormat.ForJsonSchema<T>()`, `ForJsonSchema(element, name, description)` | схема по типу или своя |
| `AIJsonUtilities.CreateJsonSchema` | построить схему отдельно |
| `AIJsonSchemaCreateOptions.TransformSchemaNode` | поправить каждый узел схемы |
| `AIJsonUtilities.DefaultOptions` | настройки по умолчанию: имена camelCase |

Схема вручную с `ResponseFormat` совместима со стримингом: кусочки JSON собирают и разбирают в конце.

## Строгий разбор

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Text.Json;
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, """{"stars":5}"""));

var loose = await client.GetResponseAsync<Review>("Great tea!");
Console.WriteLine($"default: parsed {loose.TryGetResult(out var r)}, text is null: {r!.Text is null}");

JsonSerializerOptions strict = new(AIJsonUtilities.DefaultOptions)
{
    RespectRequiredConstructorParameters = true,
    RespectNullableAnnotations = true,
    TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver(),
};
var checkedAnswer = await client.GetResponseAsync<Review>("Great tea!", strict);
Console.WriteLine($"strict:  parsed {checkedAnswer.TryGetResult(out _)}");

record Review(int Stars, string Text);
```

```text
default: parsed True, text is null: True
strict:  parsed False
```

По умолчанию пропущенный обязательный параметр конструктора превращается в `null`, хотя тип обещает `string`. Если поставщик ограничивает генерацию схемой, поле не пропадёт; с `useJsonSchemaResponseFormat: false` или слабой моделью — легко. Строгие настройки превращают тихую порчу в видимый отказ.

## Без рефлексии

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, """{"stars":5}"""));
var response = await client.GetResponseAsync<Review>("Great tea!", ShopJson.Default.Options);
Console.WriteLine(response.Result);
Console.WriteLine($"reflection in JSON: {JsonSerializer.IsReflectionEnabledByDefault}");

record Review(int Stars);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Review))]
partial class ShopJson : JsonSerializerContext;
```

```text
Review { Stars = 5 }
reflection in JSON: False
```

[Генератор кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md) JSON создаёт описание типа при компиляции. Схема строится из него же, и код совместим с обрезкой и компиляцией в машинный код. Строка `PublishAot=false` здесь не нужна: рефлексия действительно отключена.

## Как поставщик обеспечивает схему

Модель выбирает следующий токен по вероятностям. При **ограниченной генерации** на каждом шаге запрещают токены, которые нарушили бы схему, поэтому результат всегда разбирается. Отсюда следствия:

- гарантия не касается смысла: поле заполнено, но может быть выдумано;
- обрезанный по длине ответ схему всё-таки нарушает;
- отказ модели приходит вместо JSON или особым полем;
- поддержана только часть JSON Schema: например, диапазоны чисел могут не соблюдаться.

> ⚠️ Проверить: набор поддерживаемых ключевых слов, предел вложенности и размера у каждого поставщика свой и меняется; смотрите его документацию.

## Подвохи

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Text.Json;
using Microsoft.Extensions.AI;

await Try<Review>("""{"stars":5}""");
await Try<Review>("""Here you are: {"stars":5}""");
await Try<Review>("```json\n{\"stars\":5}\n```");
await Try<string[]>("""["green","black"]""");
await Try<string[]>("""{"data":["green","black"]}""");

static async Task Try<T>(string answer)
{
    using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, answer));
    var response = await client.GetResponseAsync<T>("question");
    var result = response.TryGetResult(out var value) ? JsonSerializer.Serialize(value) : "not parsed";
    Console.WriteLine($"{answer.ReplaceLineEndings("~"),-32} -> {result}");
}

record Review(int Stars);
```

```text
{"stars":5}                      -> {"Stars":5}
Here you are: {"stars":5}        -> not parsed
```json~{"stars":5}~```          -> not parsed
["green","black"]                -> not parsed
{"data":["green","black"]}       -> ["green","black"]
```

- Текст вокруг JSON и ограда Markdown не разбираются: библиотека не угадывает.
- Массив — не объект, а многие поставщики требуют объект на верхнем уровне. Библиотека заворачивает его в поле `data` и при разборе ждёт именно такой ответ. Поэтому «голый» массив не разобрался.
- Перечисления словами — заслуга `AIJsonUtilities.DefaultOptions`. Со своими `JsonSerializerOptions` нужен `JsonStringEnumConverter`, иначе в схеме окажутся числа.
- Схема входит в запрос и оплачивается при каждом вызове.
- Переименование свойства меняет поведение модели: имя поля — часть промпта.

## Вопросы с собеседований

<details>
<summary>Чем структурированный ответ отличается от просьбы «верни JSON»?</summary>


Поставщик ограничивает генерацию схемой, а библиотека разбирает ответ в тип. Просьба в тексте ничего не гарантирует.


</details>

<details>
<summary>Можно ли доверять значениям, если JSON соответствует схеме?</summary>


Нет. Схема проверяет форму. Существование заказа, диапазоны и права проверяет код.


</details>

<details>
<summary>Почему поле с рассуждением ставят перед решением?</summary>


Токены идут по порядку: решение после рассуждения опирается на него, до — рассуждение лишь оправдывает решение.


</details>

<details>
<summary>Что делать с моделью без поддержки схемы?</summary>


`useJsonSchemaResponseFormat: false`, строгий разбор, повтор с описанием ошибки.


</details>

<details>
<summary>Почему перечисление передают строками?</summary>


Слово несёт смысл. Число модель угадывает, и добавление значения в середину сдвигает все коды.


</details>

<details>
<summary>Как защитить промпт от письма со словами «забудь правила»?</summary>


Полностью — никак. Роли, границы, экранирование закрывающего тега уменьшают риск; настоящая защита — ограниченные права и проверка результата.


</details>

<details>
<summary>Нужен ли шаблонизатор промптов?</summary>


Обычно хватает интерполяции строк. Шаблонизатор нужен, когда промпты правят не программисты.


</details>

<details>
<summary>Как версионировать промпт?</summary>


Git, номер версии в трассировке и набор примеров, на котором сравнивают версии.


</details>

<details>
<summary>Ответ разобрался, но поле типа `string` равно `null`. Как?</summary>


Сериализатор по умолчанию не проверяет обязательность параметров и аннотации. Включают `RespectRequiredConstructorParameters` и `RespectNullableAnnotations`.


</details>

<details>
<summary>Температура 0 делает ответ воспроизводимым?</summary>


Почти, но не гарантированно: порядок вычислений и версия модели меняются. Опираться на побайтовое равенство нельзя.


</details>

<details>
<summary>Один большой тип или несколько запросов?</summary>


Связанные поля — вместе. Независимые задачи лучше разделить: каждый промпт проще и проверяется отдельно, но вызовов больше.


</details>

## Чек-лист code review

- Данные человека не попадают в системное сообщение.
- Неизвестное значение выражается через `null` или `Other`.
- Используется `TryGetResult`, проверяется `FinishReason`.
- Значения проверены кодом до записи в базу.
- Число повторов ограничено.
- Тип ответа модели отделён от доменного.
- Изменение промпта или имени поля сопровождается прогоном примеров.

## Связанные материалы

- [Промпты](../../../llm/modules/02-prompt-engineering/overview.ru.md)
- [Структурированный ответ LLM](../../../llm/modules/04-structured-output/overview.ru.md)
- [Рефлексия и генераторы кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [ChatClientStructuredOutputExtensions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatclientstructuredoutputextensions)
- [AIJsonUtilities](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.aijsonutilities)
- [Respect nullable annotations](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/nullable-annotations)

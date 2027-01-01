---
title: "01 · Первый чат: экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · Первый чат: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Состав библиотеки

| Пакет | Содержание | Кому |
|---|---|---|
| `Microsoft.Extensions.AI.Abstractions` | интерфейсы, сообщения, содержимое, инструменты | авторам библиотек |
| `Microsoft.Extensions.AI` | конвейер, вызов функций, кэш, телеметрия, структурированный ответ | приложениям |
| `Microsoft.Extensions.AI.OpenAI` | преобразование клиентов OpenAI | приложениям |
| `Microsoft.Extensions.AI.Evaluation.*` | оценка качества, [модуль 10](../10-evaluation-and-testing/overview.ru.md) | тестам |

Кроме `IChatClient` есть `IEmbeddingGenerator`, `IImageGenerator`, `ISpeechToTextClient`, `ITextToSpeechClient`, `IRealtimeClient`, `IDecisionClient`, `IHostedFileClient`; часть из них помечена экспериментальной.

## Виды содержимого

| Тип | Что несёт |
|---|---|
| `TextContent` | текст, возможно с `Annotations` — ссылками на источники |
| `TextReasoningContent` | рассуждение; его возвращают поставщику без изменений |
| `DataContent`, `UriContent`, `HostedFileContent` | байты, ссылка, файл у поставщика |
| `FunctionCallContent`, `FunctionResultContent` | вызов и результат инструмента |
| `ToolApprovalRequestContent`, `ToolApprovalResponseContent` | запрос и ответ на подтверждение |
| `UsageContent` | расход, приходящий последним кусочком стрима |
| `ErrorContent` | нефатальная ошибка |

`RawRepresentation` хранит исходный объект поставщика, `AdditionalProperties` — дополнительные поля, `RawRepresentationFactory` в настройках создаёт исходный запрос. Это выход к особым возможностям без отказа от интерфейса.

## Свой слой поверх клиента

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new PoliteClient(new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, "Tomorrow.")));
Console.WriteLine(await client.GetResponseAsync("When?"));
Console.WriteLine(client.GetService<FakeChatClient>() is not null);
Console.WriteLine(client.GetService<ChatClientMetadata>() is null);

sealed class PoliteClient(IChatClient inner) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        response.Messages.Add(new(ChatRole.Assistant, "Thank you for the question!"));
        return response;
    }
}
```

```text
Tomorrow.
Thank you for the question!
True
True
```

`DelegatingChatClient` передаёт всё вложенному клиенту, переопределяют нужное. Здесь переопределён только обычный вызов: при стриминге вежливость пропадёт, поэтому на практике переопределяют оба метода. `GetService` проходит сквозь слои и находит внутренний объект; `ChatClientMetadata` сообщает имя поставщика и модель — подставной клиент её не отдаёт.

Договор интерфейса: клиент безопасен для одновременных вызовов, не меняет переданные сообщения и настройки после возврата, сообщения могут перечисляться не один раз. Метод с историей на стороне сервиса возвращает `ConversationId`; тогда в следующий запрос передают его и только новые сообщения.

## Подвохи

```csharp
#:package Microsoft.Extensions.AI@11.1.0
using Microsoft.Extensions.AI;

ChatResponseUpdate[] updates =
[
    new(ChatRole.Assistant, "It will ") { MessageId = "1" },
    new(ChatRole.Assistant, "arrive") { MessageId = "1" },
    new(ChatRole.Assistant, "Anything else?") { MessageId = "2" },
];
ChatResponse joined = updates.ToChatResponse();
Console.WriteLine($"{joined.Messages.Count} messages: {string.Join(" / ", joined.Messages.Select(m => m.Text))}");

ChatMessage onlyCall = new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order")]);
Console.WriteLine($"text: '{onlyCall.Text}', parts: {onlyCall.Contents.Count}");

Console.WriteLine(new ChatRole("USER") == ChatRole.User);
Console.WriteLine(new ChatOptions().Temperature is null);   // null: the default of the provider
```

```text
2 messages: It will arrive / Anything else?
text: '', parts: 1
True
True
```

- `ToChatResponse` делит кусочки на сообщения по `MessageId`.
- `Text` пуст, если в сообщении только вызов инструмента: проверка «ответ пуст» по нему неверна.
- Роли сравниваются без учёта регистра.
- Токены в `Usage` могут отсутствовать: поставщик не обязан их сообщать.
- Одинаковый вопрос даёт разные ответы даже при `Temperature = 0`.

## Вопросы с собеседований

<details>
<summary>Зачем `IChatClient`, если есть библиотека поставщика?</summary>


Смена поставщика, единый конвейер (кэш, логи, инструменты), подставной клиент в тестах. Цена — особые возможности доступны через `RawRepresentation`.


</details>

<details>
<summary>Как модель помнит диалог?</summary>


Никак. Приложение передаёт историю или `ConversationId`, если её хранит сервис.


</details>

<details>
<summary>Что делать, если история не помещается в окно?</summary>


Оставить последние сообщения, пересказать старое, вынести факты в базу и искать нужное.


</details>

<details>
<summary>Зачем стриминг, если общее время то же?</summary>


Первые слова видны сразу, ненужный ответ можно остановить, нет тайм-аута долгого запроса.


</details>

<details>
<summary>Какие значения `FinishReason` нужно обработать?</summary>


`Length`, `ContentFilter`, `ToolCalls`; `Stop` — норма.


</details>

<details>
<summary>Чем `Instructions` отличается от системного сообщения?</summary>


Это настройка запроса: удобно задать в одном месте, она не попадает в историю. Клиент поставщика добавляет её к системным.


</details>

<details>
<summary>Потокобезопасен ли `IChatClient`?</summary>


Реализации обязаны выдерживать одновременные вызовы, поэтому клиента регистрируют одиночкой. История при этом у каждого диалога своя.


</details>

<details>
<summary>Как тестировать код с моделью?</summary>


Подставной `IChatClient` с заранее известными ответами; качество настоящей модели — отдельными оценками.


</details>

<details>
<summary>Где хранить ключ?</summary>


В хранилище секретов или переменной окружения; в облаке лучше управляемое удостоверение без ключа. Из браузера или мобильного приложения модель не вызывают.


</details>

<details>
<summary>Microsoft.Extensions.AI, Semantic Kernel или Agent Framework?</summary>


Первая — основа. Agent Framework — агенты и сценарии на ней же. Semantic Kernel — предшественник, он тоже опирается на эти абстракции.


</details>

## Чек-лист code review

- Приложение зависит от `IChatClient`.
- История отделена по диалогам и ограничена по размеру.
- Ввод человека — только с ролью `User`.
- Проверяется `FinishReason`, передаётся токен отмены.
- Ключей нет в коде и журналах.
- `Usage` записывается.
- Свой слой переопределяет и обычный вызов, и стриминг.

## Связанные материалы

- [API языковых моделей](../../../llm/modules/03-llm-apis/overview.ru.md)
- [Как работают LLM](../../../llm/modules/01-how-llms-work/overview.ru.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [IChatClient](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.ichatclient)
- [DelegatingChatClient](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.delegatingchatclient)
- [Исходный код Microsoft.Extensions.AI](https://github.com/dotnet/extensions/tree/main/src/Libraries)

---
title: "01 · Первый чат: продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · Первый чат: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Настройки запроса

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, options) =>
    new(ChatRole.Assistant, $"{options?.Instructions} | {options?.MaxOutputTokens} | {options?.Temperature}"));

ChatOptions common = new() { Instructions = "Answer in one sentence.", MaxOutputTokens = 300 };
Console.WriteLine(await client.GetResponseAsync("Hi", common));

ChatOptions precise = common.Clone();
precise.Temperature = 0;
Console.WriteLine(await client.GetResponseAsync("Hi", precise));
Console.WriteLine(common.Temperature is null);
```

```text
Answer in one sentence. | 300 |
Answer in one sentence. | 300 | 0
True
```

`ChatOptions` передают при каждом вызове. Незаданное поле равно `null`: действует значение поставщика. Поставщик вправе не поддерживать настройку — тогда она пропускается или вызывает ошибку. `Clone()` защищает общий образец от правки.

| Поле | Смысл |
|---|---|
| `Instructions` | правила; дополняют системное сообщение |
| `MaxOutputTokens` | предел длины ответа |
| `Temperature`, `TopP`, `TopK` | разнообразие ответов; часть новых моделей их отвергает |
| `Reasoning` | глубина рассуждения и его вывод |
| `ModelId` | другая модель для этого запроса |
| `StopSequences`, `Seed` | стоп-строки; воспроизводимость, если поддерживается |
| `ResponseFormat`, `Tools`, `ToolMode` | модули 02 и 03 |

## Ответ изнутри

```csharp
#:package Microsoft.Extensions.AI@11.1.0
using Microsoft.Extensions.AI;

ChatResponse response = new(new ChatMessage(ChatRole.Assistant,
[
    new TextReasoningContent("The order left the warehouse yesterday."),
    new TextContent("It will arrive "),
    new TextContent("tomorrow."),
]))
{
    ModelId = "demo-model",
    FinishReason = ChatFinishReason.Length,
    Usage = new() { InputTokenCount = 420, OutputTokenCount = 60, ReasoningTokenCount = 45 },
};

Console.WriteLine(response.Text);                           // only the text parts
foreach (AIContent content in response.Messages[0].Contents)
    Console.WriteLine($"  {content.GetType().Name}");
Console.WriteLine($"{response.FinishReason}: {response.Usage!.InputTokenCount} in, {response.Usage.OutputTokenCount} out");
if (response.FinishReason == ChatFinishReason.Length)
    Console.WriteLine("The answer was cut off by the limit.");
```

```text
It will arrive tomorrow.
  TextReasoningContent
  TextContent
  TextContent
length: 420 in, 60 out
The answer was cut off by the limit.
```

Сообщение состоит из частей (`AIContent`): текст, рассуждение, вызов инструмента, файл. `Text` склеивает только текстовые. `FinishReason` обязательно проверяют: `Length` — ответ обрезан, `ContentFilter` — отклонён фильтром, `ToolCalls` — модель просит инструмент, `Stop` — обычный конец.

**Токен** — кусочек слова, единица оплаты. `Usage` показывает расход; из него считают стоимость, [модуль 12](../../overview.ru.md#дорожная-карта).

## Картинки и файлы

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
{
    var picture = messages[^1].Contents.OfType<DataContent>().Single();
    return new(ChatRole.Assistant, $"I see a file {picture.MediaType}, {picture.Data.Length} bytes.");
});

byte[] photo = [0x89, 0x50, 0x4E, 0x47];                    // File.ReadAllBytes("box.png")
ChatMessage message = new(ChatRole.User,
[
    new TextContent("Is the box damaged?"),
    new DataContent(photo, "image/png"),
]);
Console.WriteLine(await client.GetResponseAsync(message));
```

```text
I see a file image/png, 4 bytes.
```

`DataContent` несёт сами байты, `UriContent` — ссылку. Модель должна уметь работать с изображениями; большой файл стоит многих токенов.

## Длинный диалог

История растёт с каждым вопросом, а с ней цена и задержка. У модели есть и предел — **окно контекста**.

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property NoWarn=MEAI001
using Microsoft.Extensions.AI;

List<ChatMessage> history = [new(ChatRole.System, "You help customers.")];
for (var i = 1; i <= 5; i++)
{
    history.Add(new(ChatRole.User, $"question {i}"));
    history.Add(new(ChatRole.Assistant, $"answer {i}"));
}

IChatReducer reducer = new MessageCountingChatReducer(4);
var shorter = await reducer.ReduceAsync(history, CancellationToken.None);
Console.WriteLine($"{history.Count} -> {shorter.Count()}");
Console.WriteLine(string.Join(", ", shorter.Select(m => m.Text)));
```

```text
11 -> 5
You help customers., question 4, answer 4, question 5, answer 5
```

`MessageCountingChatReducer` хранит системное сообщение и последние N; `SummarizingChatReducer` заменяет старое кратким пересказом, для чего сам вызывает модель. Оба помечены экспериментальными — отсюда `NoWarn=MEAI001`. Подробнее о том, что класть в запрос, — [управление контекстом](../../../llm/modules/12-context-engineering/overview.ru.md).

## Отмена и ошибки

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, string.Join(' ', Enumerable.Repeat("word", 10_000))));

using CancellationTokenSource stop = new();
var received = 0;
try
{
    await foreach (var _ in client.GetStreamingResponseAsync("Tell me everything", cancellationToken: stop.Token))
        if (++received == 5)
            stop.Cancel();                                  // the customer has closed the window
}
catch (OperationCanceledException)
{
    Console.WriteLine($"stopped after {received} pieces");
}
```

```text
stopped after 5 pieces
```

Токен отмены передают всегда: остановленный запрос перестаёт тратить деньги. Ошибки сети и лимитов приходят исключениями библиотеки поставщика: общего типа нет, поэтому повторы настраивают у поставщика или в [конвейере](../04-pipeline-and-di/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| не проверять `FinishReason` | обрезанный ответ показан как полный | обработать `Length` |
| обрезать историю посередине пары «вопрос — ответ» | потеря смысла, ошибка при вызовах инструментов | резать по вопросам |
| общий изменяемый `ChatOptions` | настройки одного запроса попадают в другой | `Clone()` |
| нет токена отмены | оплата ненужных ответов | `HttpContext.RequestAborted` |

## Связанные материалы

- [API языковых моделей](../../../llm/modules/03-llm-apis/overview.ru.md)
- [Как работают LLM](../../../llm/modules/01-how-llms-work/overview.ru.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Use the IChatClient interface](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [ChatOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatoptions)

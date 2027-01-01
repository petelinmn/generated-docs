---
title: "Упражнения: 01 · Первый чат"
lang: ru
track: dotnet-ai
kind: module
doc: exercises
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Первый чат

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## 1. Консольный чат

**Задача:** напишите диалог в консоли со стримингом и памятью; слово `exit` завершает программу.

<details>
<summary>Подсказка</summary>


Собирайте кусочки в список и передавайте его в `AddMessages`.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"answer to question {messages.Count(m => m.Role == ChatRole.User)}"));

Console.SetIn(new StringReader("Hello\nWhere is my order?\nexit\n"));   // remove this line for a live dialog
List<ChatMessage> history = [new(ChatRole.System, "You help customers of a tea shop.")];
while (Console.ReadLine() is { } line && line != "exit")
{
    history.Add(new(ChatRole.User, line));
    List<ChatResponseUpdate> updates = [];
    await foreach (var update in client.GetStreamingResponseAsync(history))
    {
        Console.Write(update.Text);
        updates.Add(update);
    }
    Console.WriteLine();
    history.AddMessages(updates);
}
```

```text
answer to question 1
answer to question 2
```


</details>

## 2. Стоимость диалога

**Задача:** сложите расход двух запросов и посчитайте цену при 4 $ и 20 $ за миллион входных и выходных токенов.

<details>
<summary>Подсказка</summary>


У `UsageDetails` есть метод `Add`.


</details>

<details>
<summary>Решение</summary>


```csharp
#:package Microsoft.Extensions.AI@11.1.0
using Microsoft.Extensions.AI;

UsageDetails total = new();
foreach (var usage in new UsageDetails[]
{
    new() { InputTokenCount = 1_000, OutputTokenCount = 200 },
    new() { InputTokenCount = 1_300, OutputTokenCount = 150 },
})
    total.Add(usage);

const decimal inputPrice = 4m, outputPrice = 20m;           // per million tokens, an example
var cost = (total.InputTokenCount * inputPrice + total.OutputTokenCount * outputPrice) / 1_000_000m;
Console.WriteLine($"{total.InputTokenCount} + {total.OutputTokenCount} tokens = ${cost:0.0000}");
```

```text
2300 + 350 tokens = $0.0162
```


</details>

## 3. Диалог с ограниченной памятью

**Задача:** класс `Conversation` хранит не больше N сообщений, всегда добавляет правила и начинает историю с вопроса покупателя.

<details>
<summary>Подсказка</summary>


Правила храните отдельно и ставьте первыми при каждом запросе.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"messages in the request: {messages.Count}"));
Conversation conversation = new(client, "You help customers.", maximum: 4);
for (var i = 1; i <= 4; i++)
    Console.WriteLine(await conversation.AskAsync($"question {i}"));

sealed class Conversation(IChatClient client, string instructions, int maximum)
{
    private readonly List<ChatMessage> _history = [];

    public async Task<string> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        _history.Add(new(ChatRole.User, question));
        while (_history.Count > maximum || _history[0].Role != ChatRole.User)
            _history.RemoveAt(0);                           // start from a question of the customer
        var response = await client.GetResponseAsync(
            [new(ChatRole.System, instructions), .. _history], cancellationToken: cancellationToken);
        _history.AddMessages(response);
        return response.Text;
    }
}
```

```text
messages in the request: 2
messages in the request: 4
messages in the request: 4
messages in the request: 4
```

В запросе — правила и не больше четырёх сообщений. Вместо пяти бывает четыре: после обрезки первым оказался ответ, и его убрали тоже.


</details>

## 4. Измеритель времени

**Задача:** слой над клиентом записывает длительность обычного вызова, а для стрима — ещё и время до первого кусочка.

<details>
<summary>Подсказка</summary>


`DelegatingChatClient`, `Stopwatch.GetTimestamp`; переопределите оба метода.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using System.Diagnostics;
using Microsoft.Extensions.AI;

List<string> log = [];
using IChatClient client = new TimedClient(new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, "Tomorrow before noon.")), log);
await client.GetResponseAsync("When?");
await foreach (var _ in client.GetStreamingResponseAsync("When?")) { }
Console.WriteLine(string.Join("\n", log));

sealed class TimedClient(IChatClient inner, List<string> log) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var start = Stopwatch.GetTimestamp();
        try { return await base.GetResponseAsync(messages, options, cancellationToken); }
        finally { Write("whole", start); }
    }

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var start = Stopwatch.GetTimestamp();
        var first = true;
        await foreach (var update in base.GetStreamingResponseAsync(messages, options, cancellationToken))
        {
            if (first) Write("first piece", start);
            first = false;
            yield return update;
        }
        Write("stream", start);
    }

    private void Write(string name, long start) =>
        log.Add($"{name}: {(Stopwatch.GetElapsedTime(start).TotalSeconds < 5 ? "fast" : "slow")}");
}
```

```text
whole: fast
first piece: fast
stream: fast
```

Время до первого кусочка — главное, что замечает пользователь.


</details>

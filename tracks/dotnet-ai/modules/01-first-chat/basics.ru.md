---
title: "01 · Первый чат: базовая теория"
lang: ru
track: dotnet-ai
kind: module
doc: basics
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · Первый чат: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async/await](../../../csharp/modules/10-async-await/overview.ru.md), [как работают языковые модели](../../../llm/modules/01-how-llms-work/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Поддержка магазина отвечает на одинаковые вопросы: где заказ, как вернуть чай, работает ли доставка в праздники. Часть ответов может готовить языковая модель. Трек строит такого помощника; первый шаг — научиться с моделью разговаривать. После модуля читатель умеет:

- послать модели сообщение и получить ответ;
- вести диалог с памятью;
- показывать ответ по мере появления.

## Модель: письма забывчивому эксперту

Языковая модель — эксперт, который отвечает письмами и мгновенно всё забывает. Чтобы он понял вопрос «а когда приедет?», в конверт кладут всю прошлую переписку. Память диалога хранит приложение, а не модель.

```mermaid
sequenceDiagram
  participant A as приложение
  participant M as модель
  A->>M: [вопрос 1]
  M-->>A: ответ 1
  A->>M: [вопрос 1, ответ 1, вопрос 2]
  M-->>A: ответ 2
```

`IChatClient` из пакета Microsoft.Extensions.AI — почтовый ящик: письма одинаковы, кто бы ни отвечал — OpenAI, Anthropic или модель на своём компьютере.

## Подготовка

Примеры — однофайловые программы .NET 11. Каждая сохраняется в `app.cs` и запускается командой `dotnet run app.cs`; пакеты подключает строка `#:package`.

Настоящая модель платна и каждый раз отвечает по-разному, поэтому в примерах отвечает **подставной клиент**: функция, которую пишет сам автор примера. Файл `FakeChatClient.cs` лежит рядом с `app.cs`:

`FakeChatClient.cs`:

```csharp
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

/// <summary>A model without a network: the answer is computed by your function.</summary>
public sealed class FakeChatClient(Func<IList<ChatMessage>, ChatOptions?, ChatMessage> reply) : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(reply([.. messages], options)));

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var message = reply([.. messages], options);
        if (message.Text.Length == 0)                       // a tool call comes in one piece
        {
            yield return new ChatResponseUpdate(message.Role, message.Contents);
            yield break;
        }
        foreach (var word in message.Text.Split(' '))
        {
            await Task.Delay(1, cancellationToken);
            yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ");
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
```

Устройство класса сейчас не важно; главное — первый параметр: функция «сообщения → ответ». SDK может показать предупреждение CA2266 о строке `#!`; на работу оно не влияет.

## Первый запрос

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"I have received: {messages[^1].Text}"));

ChatResponse response = await client.GetResponseAsync("Where is my order 1042?");
Console.WriteLine(response.Text);
```

```text
I have received: Where is my order 1042?
```

- `using` закрывает клиента в конце программы.
- Строка превращается в одно сообщение пользователя.
- `response.Text` — текст ответа. Остальное содержимое ответа разобрано в [продвинутой теории](advanced.ru.md).

## Диалог

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
{
    var known = messages.Any(m => m.Role == ChatRole.User && m.Text.Contains("1042"));
    return new(ChatRole.Assistant, known ? "Order 1042 is on its way." : "Which order do you mean?");
});

Console.WriteLine(await client.GetResponseAsync("The number is 1042."));
Console.WriteLine(await client.GetResponseAsync("When will it arrive?"));      // the model has forgotten

List<ChatMessage> history = [new(ChatRole.System, "You help customers of a tea shop.")];
foreach (var question in new[] { "The number is 1042.", "When will it arrive?" })
{
    history.Add(new(ChatRole.User, question));
    ChatResponse response = await client.GetResponseAsync(history);
    history.AddMessages(response);
}
foreach (var message in history)
    Console.WriteLine($"{message.Role,-9} | {message.Text}");
```

```text
Order 1042 is on its way.
Which order do you mean?
system    | You help customers of a tea shop.
user      | The number is 1042.
assistant | Order 1042 is on its way.
user      | When will it arrive?
assistant | Order 1042 is on its way.
```

Вторая строка вывода показывает забывчивость: во втором запросе номера заказа не было. С историей номер уходит вместе с вопросом, и ответ верный.

**Роли** говорят модели, кто автор сообщения:

| Роль | Кто | Содержание |
|---|---|---|
| `System` | разработчик | правила и тон |
| `User` | человек | вопрос |
| `Assistant` | модель | ответ |
| `Tool` | программа | результат инструмента, [модуль 03](../03-tool-calling/overview.ru.md) |

`AddMessages` переносит в историю всё, что вернула модель. Если забыть этот вызов, модель не увидит собственных ответов.

## Ответ по кусочкам

Полный ответ настоящей модели может готовиться десятки секунд. **Стриминг** показывает текст сразу:

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, "Your order will arrive tomorrow before noon."));

List<ChatMessage> history = [new(ChatRole.User, "When will my order arrive?")];
List<ChatResponseUpdate> updates = [];
await foreach (ChatResponseUpdate update in client.GetStreamingResponseAsync(history))
{
    Console.Write($"[{update.Text}]");
    updates.Add(update);
}
Console.WriteLine();
history.AddMessages(updates);
Console.WriteLine($"{history.Count} messages, {updates.Count} pieces");
```

```text
[Your ][order ][will ][arrive ][tomorrow ][before ][noon. ]
2 messages, 7 pieces
```

В квадратных скобках — отдельные кусочки. Для истории их собирают обратно: `AddMessages` принимает и список кусочков.

## Настоящая модель

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI.OpenAI@11.1.0
#:package Anthropic@13.25.0
#:package OllamaSharp@5.5.7
using Anthropic;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

string provider = args.FirstOrDefault() ?? "ollama";
using IChatClient client = provider switch
{
    "openai" => new OpenAIClient(Environment.GetEnvironmentVariable("OPENAI_API_KEY"))
        .GetChatClient(args[1]).AsIChatClient(),
    "anthropic" => new AnthropicClient().AsIChatClient("claude-opus-5-6"),     // ANTHROPIC_API_KEY
    _ => new OllamaApiClient(new Uri("http://localhost:11434"), "llama3.2"),   // a local model, no key
};
Console.WriteLine(await client.GetResponseAsync("Say hello to a customer of a tea shop."));
```

Меняется только создание клиента; остальной код трека остаётся прежним. Ключ хранится в переменной окружения, а не в коде. Ollama запускает открытые модели на своём компьютере: бесплатно, но медленнее и слабее.

> ⚠️ Проверить: с настоящими поставщиками пример только собран, но не выполнен; названия моделей меняются — сверьтесь с их документацией.

## Когда использовать

**Подходит:** свободный текст на входе или выходе: ответить, пересказать, классифицировать, извлечь данные.

**Не подходит, лучше взять другое:**

- известен точный алгоритм → обычный код: дёшево и предсказуемо;
- статус заказа или баланс → запрос к базе; модель может лишь красиво его сообщить;
- недопустима любая ошибка → ответ проверяет человек.

| Библиотека | Когда |
|---|---|
| Microsoft.Extensions.AI | основа: общий интерфейс, инструменты, кэш, трассировка |
| библиотека поставщика | нужны его особые возможности |
| Microsoft Agent Framework | агенты и сценарии, [модуль 08](../08-agents/overview.ru.md) |
| Semantic Kernel | существующие проекты; для новых агентов Microsoft развивает Agent Framework |

## Попробуйте сами

<details>
<summary>Уберите `history.AddMessages(response)`. Что изменится в диалоге?</summary>


Ответ останется верным: номер есть в сообщении пользователя. Но в истории не будет ответов помощника, и на просьбу «повтори» модель не сможет ответить.


</details>

<details>
<summary>Что выведет `Console.WriteLine(response)` вместо `response.Text`?</summary>


То же самое: `ToString()` у ответа возвращает текст. Так и сделано в примере с диалогом.


</details>

<details>
<summary>Замените роль вопроса на `ChatRole.System`. Чем это опасно?</summary>


Настоящая модель воспримет слова покупателя как правила разработчика. Ввод человека всегда идёт с ролью `User`.


</details>

## Ошибки новичка

- ❌ Ждать, что модель помнит прошлый вызов → ✅ передавать историю.
- ❌ Один список истории на всех покупателей → ✅ свой на каждый диалог.
- ❌ Ключ в коде → ✅ переменная окружения или хранилище секретов.
- ❌ Создавать клиента поставщика в каждом методе → ✅ один экземпляр через [внедрение зависимостей](../../../csharp/modules/13-di-config-logging/overview.ru.md).

## Итоги

- `IChatClient` отделяет приложение от поставщика.
- История — список сообщений с ролями, и хранит её приложение.
- Стриминг даёт текст сразу, история собирается из кусочков.

**Дальше:** как объяснить модели правила и получить не текст, а объект C#, — [модуль 02](../02-prompts-and-structured-output/overview.ru.md).

## Связанные материалы

- [API языковых моделей](../../../llm/modules/03-llm-apis/overview.ru.md)
- [Как работают LLM](../../../llm/modules/01-how-llms-work/overview.ru.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Microsoft.Extensions.AI libraries](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)
- [Use the IChatClient interface](https://learn.microsoft.com/dotnet/ai/ichatclient)

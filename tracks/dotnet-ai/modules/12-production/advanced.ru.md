---
title: "12 · Эксплуатация: продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 12-production
part: 3
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 12 · Эксплуатация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Тайм-аут первого слова

Общий тайм-аут не подходит: длинный верный ответ может идти минуту. Зависание видно раньше — первое слово не приходит.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;
using var fast = new SlowModel(firstWord: 5);
using var stuck = new SlowModel(firstWord: 60_000);
foreach (var model in new[] { fast, stuck })
{
    try
    {
        await foreach (var update in FirstWithin(model.GetStreamingResponseAsync("When?"), TimeSpan.FromSeconds(1)))
            Console.Write(update.Text);
        Console.WriteLine();
    }
    catch (TimeoutException exception) { Console.WriteLine(exception.Message); }
}

// Only the wait for the first piece is limited: a long answer is not an error.
static async IAsyncEnumerable<ChatResponseUpdate> FirstWithin(
    IAsyncEnumerable<ChatResponseUpdate> source, TimeSpan limit, [EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    await using var pieces = source.GetAsyncEnumerator(stop.Token);
    stop.CancelAfter(limit);
    bool any;
    try { any = await pieces.MoveNextAsync(); }
    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { throw new TimeoutException("no first word, try another provider"); }
    stop.CancelAfter(Timeout.InfiniteTimeSpan);
    for (; any; any = await pieces.MoveNextAsync())
        yield return pieces.Current;
}

sealed class SlowModel(int firstWord) : DelegatingChatClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "The courier comes tomorrow.")))
{
    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await Task.Delay(firstWord, cancellationToken);
        await foreach (var update in base.GetStreamingResponseAsync(messages, options, cancellationToken)) yield return update;
    }
}
```

```text
The courier comes tomorrow.
no first word, try another provider
```

- После первого куска ограничение снято: `CancelAfter(InfiniteTimeSpan)`.
- Отмена покупателем и истечение времени — разные случаи; фильтр `when` их различает.
- До первого слова можно незаметно перейти к запасному поставщику. После него — нельзя: покупатель уже читает начало.

Повторы и запасной поставщик подробно разобраны в [модуле 04](../04-pipeline-and-di/overview.ru.md).

## Маленькая и большая модель

Большинство вопросов просты. Каскад сначала спрашивает дешёвую модель, а при неуверенности — дорогую.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient small = new FakeChatClient((messages, _) => new(ChatRole.Assistant, messages[^1].Text.Length < 40 ? "small: at 70 degrees" : "NOT_SURE"));
using IChatClient large = new FakeChatClient((_, _) => new(ChatRole.Assistant, "large: a detailed answer"));
using var client = new CascadeClient(small, large);
foreach (var question in new[] { "How do I brew sencha?", "Compare the contract terms of two deliveries and count the penalty" })
    Console.WriteLine(await client.GetResponseAsync(question));
Console.WriteLine($"went to the large one: {client.Escalated}");

sealed class CascadeClient(IChatClient small, IChatClient large) : DelegatingChatClient(small)
{
    public int Escalated { get; private set; }

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages.ToList();
        var response = await base.GetResponseAsync(list, options, cancellationToken);
        if (!response.Text.Contains("NOT_SURE")) return response;
        Escalated++;
        return await large.GetResponseAsync(list, options, cancellationToken);
    }
}
```

```text
small: at 70 degrees
large: a detailed answer
went to the large one: 1
```

Слабое место — кто решает, что ответ плох. Признание самой модели ненадёжно; лучше проверяемый признак: ответ не прошёл схему, не найден источник, вопрос из списка сложных тем. Вместо каскада возможна маршрутизация по теме до ответа. Оба варианта сравнивают на [наборе примеров](../10-evaluation-and-testing/overview.ru.md): при доле эскалаций выше половины каскад дороже одной большой модели.

## Выпуск частями

Новый промпт прошёл оценку, но покупатели спросят то, чего нет в наборе. Поэтому сначала его видят 5%.

`app.cs`:

```csharp
using System.Security.Cryptography;
using System.Text;

string[] customers = [.. Enumerable.Range(1, 10_000).Select(n => $"customer-{n}")];
foreach (var percent in new[] { 5, 20, 100 })
    Console.WriteLine($"{percent}%: {customers.Count(name => IsNew(name, "prompt-v8", percent))} of {customers.Length}");
Console.WriteLine($"the 5% stay inside the 20%: {customers.Where(name => IsNew(name, "prompt-v8", 5)).All(name => IsNew(name, "prompt-v8", 20))}");

// string.GetHashCode differs in every process, so it does not fit here.
static bool IsNew(string customer, string experiment, int percent) =>
    BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes($"{experiment}:{customer}"))) % 100 < percent;
```

```text
5%: 510 of 10000
20%: 2016 of 10000
100%: 10000 of 10000
the 5% stay inside the 20%: True
```

- Один покупатель всегда видит одну версию: решение зависит от его имени.
- Название опыта входит в строку: в другом опыте пять процентов будут другими.
- При расширении до 20% первые 5% остаются внутри.
- Версию промпта записывают в каждую трассу, иначе сравнить группы нельзя.

Возврат к старой версии — изменение настройки, а не выкладка.

## Локальная модель

Код не меняется: локальный сервер — ещё одна реализация `IChatClient`.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package OllamaSharp@5.*
#:property PublishAot=false
using Microsoft.Extensions.AI;
using OllamaSharp;

using IChatClient client = new OllamaApiClient(new Uri("http://localhost:11434"), "qwen3:4b");
Console.WriteLine(await client.GetResponseAsync("How do I brew sencha? Answer in one sentence."));
```

> ⚠️ Проверить: пример только компилируется; для запуска нужны сервер Ollama и загруженная модель.

| | Облако | Своя модель |
|---|---|---|
| Данные | уходят поставщику | остаются |
| Цена | за токены | за оборудование, даже без запросов |
| Качество | выше у больших | хватает для узких задач |
| Сбой | чужой | ваш |
| Версия | может смениться | меняете сами |

Подробнее — [локальные модели](../../../llm/modules/11-local-models/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| тайм-аут `HttpClient` 100 секунд | обрыв длинных ответов | предел на первое слово |
| `GetHashCode` для деления на группы | у строк он свой в каждом процессе | SHA-256 |
| повтор после начала стриминга | текст дважды | только до первого слова |
| ключ API в настройках репозитория | чужие расходы | хранилище секретов, управляемое удостоверение |
| нет отмены при закрытии вкладки | платим за непрочитанное | передавать `CancellationToken` |

## Связанные материалы

- [Конвейер и внедрение зависимостей](../04-pipeline-and-di/overview.ru.md)
- [Оценка и тесты](../10-evaluation-and-testing/overview.ru.md)
- [LLM в эксплуатации](../../../llm/modules/15-production/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [OllamaSharp](https://github.com/awaescher/OllamaSharp)
- [CancellationTokenSource.CancelAfter](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtokensource.cancelafter)
- [Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)

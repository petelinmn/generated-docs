---
title: "12 · Эксплуатация"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 12-production
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 12 · Эксплуатация

🌐 **Русский** · [English](overview.en.md)

> Помощник в работе — это счёт за токены, чужой сервис, который иногда молчит, и ответы, которые могут испортиться без единой правки кода.

## Коротко

Модуль о том, что меняется после запуска: стоимость, лимиты, трассировка, сбои поставщика, выпуск новой версии промпта и локальные модели.

## Ключевые идеи

- Цена зависит от токенов, а растёт она из-за истории диалога.
- Расход считают по функциям и покупателям, а не одной суммой.
- Лимиты ставят до запроса к модели.
- Важно время до первого слова, а не до конца ответа.
- Новую модель и новый промпт выпускают на часть покупателей.

## Минимальный пример

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient client = new CostClient(new CountingModel(), inputPrice: 3m, outputPrice: 15m);
await client.GetResponseAsync("When will the tea arrive?", new() { AdditionalProperties = new() { ["feature"] = "delivery" } });
await client.GetResponseAsync(string.Join(' ', Enumerable.Repeat("history", 2000)), new() { AdditionalProperties = new() { ["feature"] = "chat" } });
await client.GetResponseAsync("And the price?", new() { AdditionalProperties = new() { ["feature"] = "chat" } });
foreach (var (feature, sum) in ((CostClient)client).Spent)
    Console.WriteLine($"{feature}: {sum.Calls} calls, {sum.Money:0.000000}");

sealed class CostClient(IChatClient inner, decimal inputPrice, decimal outputPrice) : DelegatingChatClient(inner)
{
    public SortedDictionary<string, (int Calls, decimal Money)> Spent { get; } = [];

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        var feature = options?.AdditionalProperties?["feature"]?.ToString() ?? "unknown";
        // Prices are given for a million tokens.
        var money = ((response.Usage?.InputTokenCount ?? 0) * inputPrice + (response.Usage?.OutputTokenCount ?? 0) * outputPrice) / 1_000_000;
        lock (Spent)
        {
            var (calls, sum) = Spent.GetValueOrDefault(feature);
            Spent[feature] = (calls + 1, sum + money);
        }
        return response;
    }
}

// Counts words as tokens: enough to see where the money goes.
sealed class CountingModel() : DelegatingChatClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "The courier comes tomorrow.")))
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages.ToList();
        var response = await base.GetResponseAsync(list, options, cancellationToken);
        response.Usage = new() { InputTokenCount = list.Sum(m => m.Text.Split(' ').Length), OutputTokenCount = response.Text.Split(' ').Length };
        return response;
    }
}
```

```text
chat: 2 calls, 0.006129
delivery: 1 calls, 0.000075
```

Два вызова чата стоят в восемьдесят раз дороже вопроса о доставке: одна длинная история весит больше всех вопросов.

## Когда использовать и когда нет

| Ситуация | Что нужно |
|---|---|
| прототип для себя | предел расхода у поставщика |
| помощник на сайте | всё из базовой части |
| данные нельзя отдавать наружу | локальная модель |
| тысячи однотипных документов ночью | пакетный режим поставщика |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сколько стоит ответ, что измерять, как ограничить расход |
| [2. Продвинутая теория](advanced.ru.md) | тайм-аут первого слова, выбор модели, выпуск частями, локальная модель |
| [3. Экспертная теория](expert.ru.md) | кэш промпта, смена модели, разбор сбоев, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 12-production level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 12-production level 6` |

## Связанные материалы

- [Конвейер и внедрение зависимостей](../04-pipeline-and-di/overview.ru.md)
- [Оценка и тесты](../10-evaluation-and-testing/overview.ru.md)
- [LLM в эксплуатации](../../../llm/modules/15-production/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

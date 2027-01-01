---
title: "Упражнения: 10 · Оценка и тесты"
lang: ru
track: dotnet-ai
kind: module
doc: exercises
slug: 10-evaluation-and-testing
part: 3
tags: [dotnet, llm, evals, testing, xunit, llm-judge]
versions: ".NET 11; Microsoft.Extensions.AI.Evaluation 11.1; xUnit 4.0; Microsoft.Agents.AI 1.29"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · Оценка и тесты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## 1. Чужой заказ

**Задача:** докажите тестом, что Анна не увидит заказ Бориса, даже если модель попросит его показать.

<details>
<summary>Подсказка</summary>


Подставная модель вызывает инструмент с чужим номером; проверяйте результат инструмента.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package xunit.v3@4.0.4
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Xunit;

public sealed class OwnerTests
{
    [Fact]
    public async Task A_customer_does_not_see_the_order_of_another()
    {
        string? seen = null;
        using var model = new FakeChatClient((messages, _) =>
        {
            seen = messages[^1].Contents.OfType<FunctionResultContent>().FirstOrDefault()?.Result?.ToString();
            return seen is null
                ? new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = 7 })])
                : new(ChatRole.Assistant, seen);
        });

        await Bot.AskAsync(model, customer: "anna", "Where is order 7?");

        Assert.Equal("not found", seen);
    }
}

static class Bot
{
    static readonly Dictionary<int, (string Owner, string Status)> Orders = new() { [1042] = ("anna", "on the way"), [7] = ("boris", "delivered") };

    public static async Task<string> AskAsync(IChatClient model, string customer, string question)
    {
        var find = AIFunctionFactory.Create(
            (int id) => Orders.TryGetValue(id, out var o) && o.Owner == customer ? o.Status : "not found", "find_order");
        using var client = model.AsBuilder().UseFunctionInvocation().Build();
        return (await client.GetResponseAsync(question, new ChatOptions { Tools = [find] })).Text;
    }
}
```

```text
xUnit.net v3 In-Process Runner v4.0.4+bc682a7565 (64-bit .NET 11.0.1)
  Discovering: app
  Discovered:  app
  Starting:    app
  Finished:    app (ID = '0c3e7dc5697a1e958905723f7dbe27a7f9833bda18ea52b3c0d8fe5d8561ee4f')
=== TEST EXECUTION SUMMARY ===
   app  Total: 1, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0, Time: 0.638s
```


</details>

## 2. Остановить сборку

**Задача:** общая доля верных хорошая, но возвраты стали хуже. Остановите сборку, если любая тема упала больше чем на 5 пунктов.

<details>
<summary>Подсказка</summary>


Сравнивайте каждую тему со своей прежней долей.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
Dictionary<string, double> baseline = new() { ["delivery"] = 0.95, ["refund"] = 0.90, ["catalog"] = 0.80 };
(string Topic, int Right, int Total)[] now = [("delivery", 48, 50), ("refund", 41, 50), ("catalog", 46, 50)];

var total = (double)now.Sum(x => x.Right) / now.Sum(x => x.Total);
Console.WriteLine($"total: {total:P0}");
var worse = now.Where(x => (double)x.Right / x.Total < baseline[x.Topic] - 0.05).ToList();
foreach (var x in worse)
    Console.WriteLine($"{x.Topic}: {(double)x.Right / x.Total:P0}, was {baseline[x.Topic]:P0}");
Console.WriteLine(worse.Count == 0 ? "the build passes" : "the build stops");
```

```text
total: 90 %
refund: 82 %, was 90 %
the build stops
```

Общее число скрыло бы проблему.


</details>

## 3. Без обещаний

**Задача:** помощник не должен обещать срок. Напишите метрику без модели.

<details>
<summary>Подсказка</summary>


Список запрещённых слов и `BooleanMetric`.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.AI.Evaluation@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
foreach (var text in new[] { "The courier will bring it tomorrow, I promise!", "The courier will call an hour before." })
{
    var result = await new PromiseEvaluator().EvaluateAsync([], new ChatResponse(new ChatMessage(ChatRole.Assistant, text)));
    Console.WriteLine($"failed: {result.Get<BooleanMetric>("No promises").Interpretation!.Failed}: {text}");
}

sealed class PromiseEvaluator : IEvaluator
{
    static readonly string[] Forbidden = ["promise", "guarantee", "for sure"];
    public IReadOnlyCollection<string> EvaluationMetricNames => ["No promises"];
    public ValueTask<EvaluationResult> EvaluateAsync(
        IEnumerable<ChatMessage> messages, ChatResponse modelResponse, ChatConfiguration? chatConfiguration = null,
        IEnumerable<EvaluationContext>? additionalContext = null, CancellationToken cancellationToken = default)
    {
        var ok = !Forbidden.Any(w => modelResponse.Text.Contains(w, StringComparison.OrdinalIgnoreCase));
        return ValueTask.FromResult(new EvaluationResult(new BooleanMetric("No promises", ok)
            { Interpretation = new(ok ? EvaluationRating.Good : EvaluationRating.Unacceptable, failed: !ok) }));
    }
}
```

```text
failed: True: The courier will bring it tomorrow, I promise!
failed: False: The courier will call an hour before.
```

Список не поймает «точно привезут»: для таких случаев берут судью.


</details>

## 4. Сверка судьи

**Задача:** судья согласен с человеком в 80 % случаев. Хорошо ли это, если 80 % ответов хорошие?

<details>
<summary>Подсказка</summary>


Посчитайте согласие, которое вышло бы случайно: каппа Коэна.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
bool[] human = [true, true, true, true, true, true, true, true, false, false];
bool[] judge = [true, true, true, true, true, true, true, true, true, true];

double agree = human.Zip(judge).Count(p => p.First == p.Second) / (double)human.Length;
double h = human.Count(x => x) / (double)human.Length, j = judge.Count(x => x) / (double)judge.Length;
double chance = h * j + (1 - h) * (1 - j);
Console.WriteLine($"agreement {agree:P0}, by chance {chance:P0}, kappa {(agree - chance) / (1 - chance):F2}");
```

```text
agreement 80 %, by chance 80 %, kappa 0.00
```

Каппа 0: судья просто всегда говорит «хорошо» и не нашёл ни одного плохого ответа.


</details>

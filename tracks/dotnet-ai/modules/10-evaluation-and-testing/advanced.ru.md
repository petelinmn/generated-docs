---
title: "10 · Оценка и тесты: продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 10-evaluation-and-testing
part: 3
tags: [dotnet, llm, evals, testing, xunit, llm-judge]
versions: ".NET 11; Microsoft.Extensions.AI.Evaluation 11.1; xUnit 4.0; Microsoft.Agents.AI 1.29"
status: draft
updated: 2027-01-01
---

# 10 · Оценка и тесты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Модель как судья

Подтверждён ли ответ статьёй — этого регулярным выражением не узнать. Вопрос задают второй модели.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.AI.Evaluation.Quality@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
// The stand-in for the judge looks for the number from the answer in the context.
using var judge = new FakeChatClient((messages, options) =>
{
    var invented = messages[^1].Text.Contains("60 days");
    Console.WriteLine($"  request to the judge: {messages.Count} messages, temperature {options!.Temperature}");
    return new(ChatRole.Assistant, invented
        ? "<S0>Let's think step by step: 60 is not in the context.</S0><S1>The period is invented.</S1><S2>1</S2>"
        : "<S0>Let's think step by step: 30 is in the context.</S0><S1>Everything is confirmed.</S1><S2>5</S2>");
});

GroundednessEvaluator evaluator = new();
GroundednessEvaluatorContext context = new("Tea may be returned within 30 days.");
ChatMessage[] question = [new(ChatRole.User, "How long do I have to return tea?")];
foreach (var text in new[] { "You have 30 days.", "You have 60 days." })
{
    var result = await evaluator.EvaluateAsync(question, new ChatResponse(new ChatMessage(ChatRole.Assistant, text)), new ChatConfiguration(judge), [context]);
    var metric = result.Get<NumericMetric>(GroundednessEvaluator.GroundednessMetricName);
    Console.WriteLine($"{text} {metric.Value} of 5, {metric.Interpretation!.Rating}, failed: {metric.Interpretation.Failed}. {metric.Reason}");
}
```

```text
  request to the judge: 2 messages, temperature 0
You have 30 days. 5 of 5, Exceptional, failed: False. Everything is confirmed.
  request to the judge: 2 messages, temperature 0
You have 60 days. 1 of 5, Unacceptable, failed: True. The period is invented.
```

`GroundednessEvaluator` сам составляет запрос с описанием шкалы от 1 до 5, ставит температуру 0 и разбирает ответ. Контекст передаётся отдельно: статья, на которой должен быть основан ответ. `Reason` читают при разборе ошибок. Здесь судья подставной, а формат его ответа — настоящий, тот, который ждёт библиотека.

Судье нельзя верить заранее. Сначала 30–50 ответов размечает человек, затем сравнивают, как часто судья с ним согласен, — упражнение 4. Судьёй берут модель не слабее проверяемой.

## Поиск отдельно от ответа

Если помощник ошибся, виноват либо поиск (нужной статьи нет среди найденных), либо модель (статья есть, ответ неверен). Чинят их по-разному, поэтому измеряют отдельно.

`app.cs`:

```csharp
(string Question, string Needed, string[] Found)[] runs =
[
    ("How long do I have to return tea?", "returns", ["returns", "delivery", "storage"]),
    ("Does the courier call first?", "delivery", ["storage", "delivery", "returns"]),
    ("How to keep green tea?", "storage", ["green", "black", "returns"]),
];
foreach (var k in new[] { 1, 3 })
    Console.WriteLine($"hit@{k}: {runs.Count(r => r.Found.Take(k).Contains(r.Needed))} of {runs.Length}");
Console.WriteLine($"MRR: {runs.Average(r => Array.IndexOf(r.Found, r.Needed) is var i and >= 0 ? 1.0 / (i + 1) : 0):F2}");
```

```text
hit@1: 1 of 3
hit@3: 2 of 3
MRR: 0.50
```

`hit@k` — доля вопросов, у которых нужная статья попала в первые `k`. MRR учитывает и место: 1 за первое, 1/2 за второе. Для третьего вопроса никакой промпт не поможет: статья не найдена. Эти метрики считаются без модели и почти бесплатно.

## Отчёт и кэш ответов

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.AI.Evaluation.Reporting@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Reporting;
using Microsoft.Extensions.AI.Evaluation.Reporting.Formats.Html;
using Microsoft.Extensions.AI.Evaluation.Reporting.Storage;

var paid = 0;
using var model = new FakeChatClient((_, _) => { paid++; return new(ChatRole.Assistant, "You have 30 days."); });

for (var build = 1; build <= 2; build++)
{
    ReportingConfiguration reporting = DiskBasedReportingConfiguration.Create(
        "evals", [new LengthEvaluator()], new ChatConfiguration(model), executionName: $"build-{build}");
    await using ScenarioRun scenario = await reporting.CreateScenarioRunAsync("Support.Returns");
    ChatMessage[] question = [new(ChatRole.User, "How long do I have to return tea?")];
    var answer = await scenario.ChatConfiguration!.ChatClient.GetResponseAsync(question);      // through the cache
    var result = await scenario.EvaluateAsync(question, answer);
    Console.WriteLine($"build {build}: {result.Get<NumericMetric>("Length").Value} characters, paid calls so far: {paid}");
}

var store = new DiskBasedResultStore("evals");
List<ScenarioRunResult> results = [];
await foreach (var name in store.GetLatestExecutionNamesAsync(10))
    await foreach (var result in store.ReadResultsAsync(name))
        results.Add(result);
await new HtmlReportWriter(Path.GetFullPath("report.html")).WriteReportAsync(results);
Console.WriteLine($"results: {results.Count}, report.html is ready: {File.Exists("report.html")}");

sealed class LengthEvaluator : IEvaluator
{
    public IReadOnlyCollection<string> EvaluationMetricNames => ["Length"];
    public ValueTask<EvaluationResult> EvaluateAsync(
        IEnumerable<ChatMessage> messages, ChatResponse modelResponse, ChatConfiguration? chatConfiguration = null,
        IEnumerable<EvaluationContext>? additionalContext = null, CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(new EvaluationResult(new NumericMetric("Length", modelResponse.Text.Length)));
}
```

```text
build 1: 17 characters, paid calls so far: 1
build 2: 17 characters, paid calls so far: 1
results: 2, report.html is ready: True
```

- Клиент берут из `ScenarioRun`: он отвечает из кэша, если запрос не менялся. Вторая сборка не потратила ничего.
- Ключ кэша — сам запрос: правка промпта или параметров даёт новый вызов. По умолчанию запись живёт 14 дней.
- `executionName` различает прогоны. Без него новый прогон перезапишет прежний.
- `HtmlReportWriter` строит страницу со сравнением прогонов. То же делает инструмент командной строки: `dotnet tool run aieval report --path evals --output report.html` (пакет `Microsoft.Extensions.AI.Evaluation.Console`).

> ⚠️ Проверить: команда `aieval` приведена по документации и не запускалась.

## Проверка агента

У агента важен не только текст, но и путь: вызвал ли он нужный инструмент.

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent agent = new FakeChatClient((messages, _) => messages[^1] switch
    {
        { Role.Value: "tool" } m => new(ChatRole.Assistant, $"The order is {m.Contents.OfType<FunctionResultContent>().Single().Result}."),
        var m when m.Text.Contains("1042") => new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]),
        _ => new(ChatRole.Assistant, "It is surely on the way!"),
    }).AsAIAgent(tools: [AIFunctionFactory.Create((int id) => "at the courier", "find_order")]);

LocalEvaluator checks = new(EvalChecks.ToolCalledCheck("find_order"), EvalChecks.KeywordCheck("courier"));
AgentEvaluationResults results = await agent.EvaluateAsync(["Where is order 1042?", "Where is my order?"], checks);
Console.WriteLine($"passed {results.Passed} of {results.Total}");
for (var i = 0; i < results.Total; i++)
    foreach (var metric in results.Items[i].Metrics.Values.Where(m => m.Interpretation!.Failed))
        Console.WriteLine($"  \"{results.InputItems![i].Query}\" failed {metric.Name}: {metric.Reason}");
```

```text
passed 1 of 2
  "Where is my order?" failed tool_called_check: Missing tool calls: find_order
  "Where is my order?" failed keyword_check: Missing keywords: courier
```

Второй вопрос агент угадал вместо того, чтобы спросить номер заказа: текст уверенный, а инструмент не вызван. `LocalEvaluator` работает без модели, а `EvaluateAsync` с `IEvaluator` подключает метрики из этого модуля.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| судья без сверки с человеком | красивое, но ложное число | разметка и согласие |
| одна общая оценка «качество» | непонятно, что чинить | отдельные метрики |
| кэш при измерении разброса | все повторы одинаковы | разные `iterationName` или без кэша |
| порог «ровно 100 %» для модели | сборка падает случайно | порог с запасом, повторы |

## Связанные материалы

- [Оценка LLM-приложений](../../../llm/modules/10-evals/overview.ru.md)
- [RAG](../06-rag/overview.ru.md)
- [Агенты](../08-agents/overview.ru.md)

## Источники

- [Evaluate response quality with caching and reporting](https://learn.microsoft.com/dotnet/ai/evaluation/evaluate-with-reporting)
- [GroundednessEvaluator](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.evaluation.quality.groundednessevaluator)

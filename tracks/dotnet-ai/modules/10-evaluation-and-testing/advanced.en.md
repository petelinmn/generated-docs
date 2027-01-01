---
title: "10 · Evaluation and testing: advanced"
lang: en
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

# 10 · Evaluation and testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## A model as a judge

Whether an answer is confirmed by an article cannot be learned with a regular expression. The question is put to a second model.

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

`GroundednessEvaluator` composes the request with a description of the scale from 1 to 5 itself, sets the temperature to 0 and parses the answer. The context is passed separately: the article the answer must be based on. `Reason` is read when errors are examined. The judge here is fake, but the format of its answer is the real one that the library expects.

A judge must not be trusted in advance. First a person marks 30–50 answers, then one compares how often the judge agrees, see exercise 4. The judge should be a model no weaker than the one being checked.

## Search separately from the answer

If the assistant was wrong, either the search is to blame (the needed article is not among those found) or the model (the article is there, the answer is wrong). They are repaired differently, so they are measured separately.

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

`hit@k` is the share of questions whose needed article got into the first `k`. MRR also considers the place: 1 for the first, 1/2 for the second. No prompt will help the third question: the article was not found. These metrics are computed without a model and almost for free.

## A report and a cache of answers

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

- The client is taken from the `ScenarioRun`: it answers from the cache if the request has not changed. The second build spent nothing.
- The key of the cache is the request itself: an edit of a prompt or of parameters gives a new call. By default an entry lives for 14 days.
- `executionName` distinguishes runs. Without it a new run overwrites the previous one.
- `HtmlReportWriter` builds a page with a comparison of runs. A command-line tool does the same: `dotnet tool run aieval report --path evals --output report.html` (the package `Microsoft.Extensions.AI.Evaluation.Console`).

> ⚠️ Check: the command `aieval` is given from the documentation and was not run.

## Checking an agent

For an agent not only the text matters but also the path: whether it called the right tool.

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

The agent guessed the answer to the second question instead of asking for the number of the order: the text is confident, but the tool was not called. `LocalEvaluator` works without a model, and `EvaluateAsync` with an `IEvaluator` connects the metrics of this module.

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| a judge not compared with a person | a beautiful but false number | marking and agreement |
| one general mark "quality" | unclear what to fix | separate metrics |
| a cache when measuring the spread | all repetitions are the same | different `iterationName` or no cache |
| a threshold of "exactly 100%" for a model | the build fails at random | a threshold with a margin, repetitions |

## Related materials

- [Evaluating LLM applications](../../../llm/modules/10-evals/overview.en.md)
- [RAG](../06-rag/overview.en.md)
- [Agents](../08-agents/overview.en.md)

## Sources

- [Evaluate response quality with caching and reporting](https://learn.microsoft.com/dotnet/ai/evaluation/evaluate-with-reporting)
- [GroundednessEvaluator](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.evaluation.quality.groundednessevaluator)

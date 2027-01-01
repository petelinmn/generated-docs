---
title: "10 · Evaluation and testing: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 10-evaluation-and-testing
part: 3
tags: [dotnet, llm, evals, testing, xunit, llm-judge]
versions: ".NET 11; Microsoft.Extensions.AI.Evaluation 11.1; xUnit 4.0; Microsoft.Agents.AI 1.29"
status: draft
updated: 2027-01-01
---

# 10 · Evaluation and testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Reference

| Package `…AI.Evaluation` | What it measures | Needs a model |
|---|---|---|
| `.Quality`: `RelevanceEvaluator`, `CompletenessEvaluator`, `CoherenceEvaluator`, `FluencyEvaluator` | on topic, complete, coherent, literate | yes |
| `.Quality`: `GroundednessEvaluator`, `EquivalenceEvaluator`, `RetrievalEvaluator` | confirmed by the context, equal to the reference, whether the found context is good | yes |
| `.Quality`: `ToolCallAccuracyEvaluator`, `TaskAdherenceEvaluator`, `IntentResolutionEvaluator` | the work of an agent | yes |
| `.NLP`: `BLEUEvaluator`, `GLEUEvaluator`, `F1Evaluator` | the match of words with a reference | no |
| `.Safety` | harmful content, indirect attacks | the Microsoft Foundry service |
| `.Reporting` | storage, a cache, reports | no |

| Type | Purpose |
|---|---|
| `NumericMetric`, `BooleanMetric`, `StringMetric` | the value of a metric |
| `EvaluationMetricInterpretation` | a rating from `Unacceptable` to `Exceptional` and the flag `Failed` |
| `EvaluationContext` | data for a check: a reference, a context |
| `EvaluationDiagnostic` | warnings and errors of the check itself |
| `CompositeEvaluator` | several checks at once |

## Measurement noise

"It was 85%, it is 95%" on twenty examples is 17 and 19 right answers. Does it mean anything?

`app.cs`:

```csharp
foreach (var (right, total) in new[] { (17, 20), (19, 20), (170, 200), (190, 200) })
{
    var (low, high) = Wilson(right, total);
    Console.WriteLine($"{right,3} of {total,3} = {100.0 * right / total:F0} %: the real value is most likely {100 * low:F0}–{100 * high:F0} %");
}

static (double Low, double High) Wilson(int right, int total)      // a 95 % confidence interval of a share
{
    const double z = 1.96;
    double p = (double)right / total, d = 1 + z * z / total;
    var centre = (p + z * z / (2 * total)) / d;
    var half = z * Math.Sqrt(p * (1 - p) / total + z * z / (4.0 * total * total)) / d;
    return (centre - half, centre + half);
}
```

```text
 17 of  20 = 85 %: the real value is most likely 64–95 %
 19 of  20 = 95 %: the real value is most likely 76–99 %
170 of 200 = 85 %: the real value is most likely 79–89 %
190 of 200 = 95 %: the real value is most likely 91–97 %
```

On twenty examples the intervals overlap heavily: the difference may be accidental. On two hundred they no longer do. That is why a small set is for finding gross breakages, and for the decision "A is better than B" hundreds of examples are taken, or the same questions are compared in pairs: how many were fixed and how many were broken.

The second source of noise is the model itself: one request gives different answers. Every example is run several times, and the share of successes is looked at.

## The bias of a judge

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
// A biased judge: when it hesitates, it chooses the first answer.
using var judge = new FakeChatClient((messages, _) =>
{
    var answers = messages[^1].Text.Split('\n');
    return new(ChatRole.Assistant, answers[1].Contains("30") && !answers[0].Contains("30") ? "2" : "1");
});
(string Old, string New)[] pairs =
[
    ("Within 30 days.", "You have 30 days."),
    ("Ask the shop.", "You have 30 days."),
    ("It is 30 days.", "Tea is returned in 30 days."),
];
foreach (var (old, fresh) in pairs)
{
    var direct = (await judge.GetResponseAsync($"{old}\n{fresh}")).Text == "2";       // the new one is better?
    var swapped = (await judge.GetResponseAsync($"{fresh}\n{old}")).Text == "1";
    Console.WriteLine($"{old,-16} | {fresh,-28} | {(direct == swapped ? direct ? "the new one" : "the old one" : "a draw: the judge follows the order")}");
}
```

```text
Within 30 days.  | You have 30 days.            | a draw: the judge follows the order
Ask the shop.    | You have 30 days.            | the new one
It is 30 days.   | Tea is returned in 30 days.  | a draw: the judge follows the order
```

Comparing two answers is easier for a judge than giving marks. But it looks at the order too: the first and third results change together with the places. A swap reveals this: a conclusion counts only if it does not depend on the order. Judges also tend to overrate long answers and the texts of their own model.

## A failure of the check

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.AI.Evaluation.Quality@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;
using var chatty = new FakeChatClient((_, _) => new(ChatRole.Assistant, "I would give it five out of five."));
var result = await new FluencyEvaluator().EvaluateAsync(
    [new ChatMessage(ChatRole.User, "Hi")], new ChatResponse(new ChatMessage(ChatRole.Assistant, "Hello!")), new ChatConfiguration(chatty));
var metric = result.Get<NumericMetric>(FluencyEvaluator.FluencyMetricName);
Console.WriteLine($"value: {metric.Value?.ToString() ?? "null"}, {metric.Interpretation!.Rating}, failed: {metric.Interpretation.Failed}");
Console.WriteLine(metric.Diagnostics!.Single().Message.Split('\n')[0]);
```

```text
value: null, Inconclusive, failed: True
Failed to parse score for 'Fluency' from the following evaluation response:
```

The judge answered in a wrong format. This is not a bad mark but the absence of one: `Value` is `null`, `Failed` is `true`, the reason is in `Diagnostics`. If the average of non-empty values is taken, such cases disappear silently. Their number is printed separately.

## Gotchas

- A set grows old: customers ask about new things. It is extended from live conversations.
- A prompt fitted to a set a hundred times is good only on it. A part of the examples is held apart and looked at rarely.
- The provider updated the model under the same name, and the numbers changed without edits. The exact version is specified, and the evaluation is repeated on a schedule.
- An average hides the rare and dangerous: returning someone else's money is not redeemed by politeness. Such cases are checked separately with a threshold of 100%.
- Texts of customers in the set and in the cache are personal data.

## Interview questions

<details>
<summary>How to test code that calls a model?</summary>


Substitute the `IChatClient`: check the request, the execution of tools, errors. The quality of answers is a separate evaluation on a real model.


</details>

<details>
<summary>Why does temperature 0 not make a test with a real model reliable?</summary>


The answer can still change because of computations and updates of the model, and the network can fail.


</details>

<details>
<summary>What to start with if there are no evaluations yet?</summary>


Collect 20–50 real questions with right answers, run them, read the errors by eye.


</details>

<details>
<summary>When is a model as a judge needed?</summary>


When a property cannot be checked with code: groundedness, tone, completeness. The judge is compared with people.


</details>

<details>
<summary>RAG answers wrongly. What to measure first?</summary>


Whether the needed article got into what was found. If not, changing the prompt is useless.


</details>

<details>
<summary>It was 85%, it is 90% on twenty examples. Do we release?</summary>


It is a difference of one example, noise. Look at the fixed and broken cases, enlarge the set.


</details>

<details>
<summary>How not to spend money on every build?</summary>


Tests with a fake model always; an evaluation on a change of a prompt and on a schedule; a cache of answers.


</details>

<details>
<summary>Is BLEU a good metric for support answers?</summary>


A bad one: a right answer in other words will get a low mark.


</details>

<details>
<summary>What to measure for an agent?</summary>


The outcome of the task, the tools called and their arguments, the number of steps, the price.


</details>

<details>
<summary>The judge and the model being checked are the same. What is bad about it?</summary>


The same blind spots and a tendency to praise its own texts.


</details>

<details>
<summary>How to notice a deterioration after the release?</summary>


The same metric on a sample of live answers, feedback, the share of handovers to an employee.


</details>

## Code review checklist

- Rules with money and rights are covered by tests without a model.
- An edit of a prompt comes with numbers before and after.
- The set is in the repository, its version is visible in the report.
- The judge has been compared with a person, unparsed answers are counted.
- The threshold takes the size of the set into account.
- The exact version of the model is recorded with the result.

## Related materials

- [Evaluating LLM applications](../../../llm/modules/10-evals/overview.en.md)
- [RAG](../06-rag/overview.en.md)
- [Agents](../08-agents/overview.en.md)

## Sources

- [Evaluation libraries: metrics](https://learn.microsoft.com/dotnet/ai/evaluation/libraries#comprehensive-evaluation-metrics)
- [Binomial proportion confidence interval](https://www.itl.nist.gov/div898/handbook/prc/section2/prc241.htm)

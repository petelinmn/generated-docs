---
title: "10 · Evaluation and testing"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 10-evaluation-and-testing
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, llm, evals, testing, xunit, llm-judge]
versions: ".NET 11; Microsoft.Extensions.AI.Evaluation 11.1; xUnit 4.0; Microsoft.Agents.AI 1.29"
status: draft
updated: 2027-01-01
---

# 10 · Evaluation and testing

🌐 [Русский](overview.ru.md) · **English**

> The code around a model is checked with ordinary tests and a fake model, and the model itself by measuring on an example set: not "passed or not" but "how many are right and has it become worse".

## In brief

The module is about how to know that the assistant works, and to notice when an edit of a prompt or a change of the model has spoiled it.

## Key ideas

- A test checks the rules of the program; the model in it is fake.
- An evaluation measures the answers of a real model on an example set.
- A metric in code is cheaper and more reliable; a model as a judge is needed where code is powerless.
- Search and the answer are measured separately.
- A small set is noisy: a difference of one example means nothing.

## Minimal example

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
Example[] examples =
[
    new("Where is my parcel?", "delivery"),
    new("The courier did not come", "delivery"),
    new("I want my money back", "refund"),
    new("The tea is mouldy, what do I do?", "refund"),
    new("Do you have green tea?", "catalog"),
];
string[] prompts =
[
    "Topic: delivery, refund or catalog.",
    "Topic: delivery, refund or catalog. Complaints about quality are refund.",
];
// A stand-in for a real model: it follows the rule about quality only if the prompt contains it.
using var model = new FakeChatClient((messages, _) => new(ChatRole.Assistant, messages[1].Text switch
{
    var t when t.Contains("parcel") || t.Contains("courier") => "delivery",
    var t when t.Contains("money") => "refund",
    var t when t.Contains("mouldy") && messages[0].Text.Contains("quality") => "refund",
    _ => "catalog",
}));

for (var version = 1; version <= prompts.Length; version++)
{
    var right = 0;
    foreach (var example in examples)
    {
        var answer = (await model.GetResponseAsync([new(ChatRole.System, prompts[version - 1]), new(ChatRole.User, example.Question)])).Text;
        if (answer == example.Topic)
            right++;
        else
            Console.WriteLine($"  v{version} wrong: \"{example.Question}\" -> {answer}, expected {example.Topic}");
    }
    Console.WriteLine($"v{version}: {right} of {examples.Length}");
}

record Example(string Question, string Topic);
```

```text
  v1 wrong: "The tea is mouldy, what do I do?" -> catalog, expected refund
v1: 4 of 5
v2: 5 of 5
```

## When to use it and when not

| Task | Choice |
|---|---|
| check limits, rights, the format of a request | a test with a fake model |
| compare prompts or models | an example set |
| notice a problem of live customers | monitoring |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a test with a fake model, an example set, your own metric |
| [2. Advanced](advanced.en.md) | a model as a judge, search quality, a report and a cache, checking an agent |
| [3. Expert](expert.en.md) | metric reference, measurement noise, judge bias, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 10-evaluation-and-testing level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 10-evaluation-and-testing level 6` |

## Related materials

- [Evaluating LLM applications](../../../llm/modules/10-evals/overview.en.md)
- [RAG](../06-rag/overview.en.md)
- [Agents](../08-agents/overview.en.md)

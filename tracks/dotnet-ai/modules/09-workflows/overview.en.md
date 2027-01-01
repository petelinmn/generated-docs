---
title: "09 · Workflows of several agents"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 09-workflows
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, llm, workflow, agent-framework, human-in-the-loop, checkpoint]
versions: ".NET 11; Microsoft.Agents.AI.Workflows 1.29"
status: draft
updated: 2027-01-01
---

# 09 · Workflows of several agents

🌐 [Русский](overview.ru.md) · **English**

> A workflow is a graph of steps set by the programmer: the model thinks inside a step, while the order, the branching and the waiting for a person are determined by code.

## In brief

The module is about taking a refund through several steps and participants and not losing it on a restart.

## Key ideas

- A step (executor) takes a message of one type and gives another; edges connect the steps.
- A condition on an edge is an ordinary C# function.
- `RequestPort` stops a workflow until a person answers.
- Checkpoints let it continue after a restart.
- Ready-made patterns: a chain, parallel work, a handoff, a group chat.

## Minimal example

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
Func<string, Letter> read = text => new(text, text.Contains("money") ? "refund" : "delivery");
Func<Letter, string> refund = letter => "I will check the order and return the money.";
Func<Letter, string> delivery = letter => "I will ask the courier.";

Workflow Build()                                                    // a new graph for every run
{
    var start = read.BindAsExecutor("read");
    var toRefund = refund.BindAsExecutor("refund");
    var toDelivery = delivery.BindAsExecutor("delivery");
    return new WorkflowBuilder(start)
        .AddEdge<Letter>(start, toRefund, letter => letter!.Topic == "refund")
        .AddEdge<Letter>(start, toDelivery, letter => letter!.Topic == "delivery")
        .WithOutputFrom(toRefund, toDelivery)
        .Build();
}

foreach (var text in new[] { "Where is my parcel?", "I want my money back" })
{
    await using Run run = await InProcessExecution.RunAsync(Build(), text);
    var events = run.NewEvents.ToList();                            // reading NewEvents empties it
    var steps = events.OfType<ExecutorCompletedEvent>().Select(e => e.ExecutorId);
    var output = events.OfType<WorkflowOutputEvent>().Single();
    Console.WriteLine($"{string.Join(" -> ", steps)}: {output.Data}");
}
Console.WriteLine(Build().ToMermaidString());

record Letter(string Text, string Topic);
```

```text
read -> delivery: I will ask the courier.
read -> refund: I will check the order and return the money.
flowchart TD
  read["read (Start)"];
  refund["refund"];
  delivery["delivery"];
  read -. conditional .-> refund;
  read -. conditional .-> delivery;
```

## When to use it and when not

| Task | Choice |
|---|---|
| the order of steps matters and is known | a workflow |
| the steps are unknown | an agent |
| three calls in a row without pauses | an ordinary `async` method |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a graph of steps, branching, waiting for a person |
| [2. Advanced](advanced.en.md) | recovery, parallel steps, agents in a workflow, handing a dialog over |
| [3. Expert](expert.en.md) | reference, supersteps and state, step errors, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 09-workflows level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 09-workflows level 6` |

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)

---
title: "09 · Workflows of several agents: basics"
lang: en
track: dotnet-ai
kind: module
doc: basics
slug: 09-workflows
part: 2
tags: [dotnet, llm, workflow, agent-framework, human-in-the-loop, checkpoint]
versions: ".NET 11; Microsoft.Agents.AI.Workflows 1.29"
status: draft
updated: 2027-01-01
---

# 09 · Workflows of several agents: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [agents](../08-agents/overview.en.md) · **Time:** ~1 h

## What this module is about

The agent from [module 08](../08-agents/overview.en.md) decides what to do itself. This is not acceptable for a refund: first find the order, then check the amount, show a large one to an employee, and only then pay. The employee will answer in an hour, and the server may be restarted in the meantime. After the module the reader can:

- describe the order of steps with a graph;
- branch it with conditions;
- stop a workflow until a person answers.

## Model: a form with a route

Imagine a paper form that travels between offices. The route is drawn on its back: from the first office to the second, and if the amount is over 50, to the manager. Every office does its own job and does not think about the route. If the manager is away, the form waits on the desk.

```mermaid
flowchart LR
  F["find the order"] -- "up to 50" --> A["automatically"]
  F -- "over 50" --> E["employee"]
  A --> P["return the money"]
  E --> P
```

An office is an **executor**, an arrow is an **edge**, the form is a message: an ordinary C# type.

## The first graph

One file `app.cs` is needed; there is no model in the first examples so that the mechanism itself is visible.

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

- `BindAsExecutor` makes a step from an ordinary function. The name of the step is visible in events and on the diagram.
- `AddEdge<Letter>` with a condition lets a message through only if the function returned `true`.
- `WithOutputFrom` says whose result is the output of the workflow.
- A run returns events: which step started, finished, what the output is. A log is built from them, and the progress is shown.
- `Build` builds the graph anew for every run: steps made from functions cannot be reused, the library throws an exception.
- `ToMermaidString` draws the diagram right from the code: the documentation does not diverge from the program.

In a real assistant the step `read` calls a model with [structured output](../02-prompts-and-structured-output/overview.en.md). The rest does not change: the decision of the model is data, the route is code.

## Waiting for a person

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
foreach (var order in new[] { 1042, 7 })
{
    await using Run run = await InProcessExecution.RunAsync(RefundWorkflow.Build(), order);
    Console.WriteLine($"order {order}: {await run.GetStatusAsync()}");

    foreach (var waiting in run.NewEvents.OfType<RequestInfoEvent>().ToList())
    {
        waiting.Request.TryGetDataAs<Refund>(out var refund);
        Console.WriteLine($"  employee, return {refund!.Amount}? yes");
        await run.ResumeAsync([waiting.Request.CreateResponse(new Decision(refund, true))]);
    }
    Console.WriteLine($"  {run.OutgoingEvents.OfType<WorkflowOutputEvent>().Single().Data}");
}

static class RefundWorkflow
{
    public static Workflow Build()
    {
        Func<int, Refund> find = id => new(id, id == 1042 ? 15 : 300);
        Func<Refund, Decision> automatic = refund => new(refund, true);
        Func<Decision, string> finish = d => d.Approved ? $"{d.Refund.Amount} returned" : "refused";

        var first = find.BindAsExecutor("find");
        var small = automatic.BindAsExecutor("automatic");
        var employee = RequestPort.Create<Refund, Decision>("employee");    // asks a question outside the workflow
        var last = finish.BindAsExecutor("finish");

        return new WorkflowBuilder(first)
            .AddEdge<Refund>(first, small, r => r!.Amount <= 50)
            .AddEdge<Refund>(first, employee, r => r!.Amount > 50)
            .AddEdge(small, last)
            .AddEdge(employee, last)
            .WithOutputFrom(last)
            .Build();
    }
}

record Refund(int Order, decimal Amount);
record Decision(Refund Refund, bool Approved);
```

```text
order 1042: Idle
  15 returned
order 7: PendingRequests
  employee, return 300? yes
  300 returned
```

- Order 1042 costs 15: the workflow reached the end itself, the state is `Idle`.
- Order 7 costs 300: the message got into the `RequestPort`, and the workflow stopped in the state `PendingRequests`. No thread is occupied meanwhile.
- The event `RequestInfoEvent` contains the question. The application shows it to an employee and calls `ResumeAsync` with the answer.
- The type of the answer, `Decision`, continues along the graph as if an ordinary step had returned it.

## When to use it

**Suitable:**

- a process with money, approvals, checks;
- work longer than one request: hours and days;
- several agents with different duties in a known order.

**Not suitable, better take something else:**

- one or two calls without pauses → an `async` method;
- the order is unknown → an agent;
- a process without a model over many services → specialized engines: Durable Functions, Temporal.

| | an `async` method | a workflow | an agent |
|---|---|---|---|
| the order is set by | code | a graph | the model |
| survives a restart | no | yes, with checkpoints | the session |
| waits for a person | inconvenient | `RequestPort` | approval of a tool |
| a diagram of the process | no | from the code | no |

## Try it yourself

<details>
<summary>Add the letter "Hello". What will happen to the first example?</summary>


The topic will be `delivery`: this is how the function `read` works. If the topic is made `other`, no edge will fit, there will be no output, and `Single()` will throw an exception. A branch for "everything else" is always needed.


</details>

<details>
<summary>Answer `false` as the employee. What will the output be?</summary>


"refused": the decision went along the same edge, and the step `finish` took the refusal into account.


</details>

<details>
<summary>Make both conditions true for one letter. How many steps will run?</summary>


Both: edges are independent, and a message goes along every suitable one.


</details>

## Beginner mistakes

- ❌ The conditions do not cover all cases → ✅ a default branch.
- ❌ Asking a person inside a step through `Console.ReadLine` → ✅ `RequestPort`.
- ❌ Letting the model choose the next step with money → ✅ the model gives data, the condition is checked by code.
- ❌ A graph of twenty one-line steps → ✅ a step is a complete action.

## Summary

- A workflow is steps and edges with conditions, messages are C# types.
- Waiting for a person is a part of the graph and occupies no thread.
- The route is predictable, the model works inside the steps.

**Next:** part 2 is complete: the assistant searches, asks, returns money. But how well it does this and whether an edit of the prompt has made it worse is in [module 10](../10-evaluation-and-testing/overview.en.md).

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Workflows](https://learn.microsoft.com/agent-framework/workflows/)
- [Human-in-the-loop](https://learn.microsoft.com/agent-framework/workflows/human-in-the-loop)

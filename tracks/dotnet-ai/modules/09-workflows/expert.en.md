---
title: "09 · Workflows of several agents: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 09-workflows
part: 2
tags: [dotnet, llm, workflow, agent-framework, human-in-the-loop, checkpoint]
versions: ".NET 11; Microsoft.Agents.AI.Workflows 1.29"
status: draft
updated: 2027-01-01
---

# 09 · Workflows of several agents: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Reference

| Element | Purpose |
|---|---|
| `Executor<TIn>`, `Executor<TIn, TOut>` | a step as a class; the name is in the constructor |
| `BindAsExecutor` | a step from a function, an agent, a port, a nested workflow |
| `AddEdge`, `AddEdge<T>(…, condition)` | a direct and a conditional edge |
| `AddFanOutEdge`, `AddFanInBarrierEdge` | branching out and collecting |
| `IWorkflowContext.SendMessageAsync` | send one more message |
| `YieldOutputAsync` | give an output, several are possible |
| `ReadOrInitStateAsync`, `QueueStateUpdateAsync` | the state that gets into a checkpoint |
| `RunAsync`, `RunStreamingAsync`, `ResumeAsync` | a run, events as they appear, recovery |
| `RunStatus` | `NotStarted`, `Running`, `Idle`, `PendingRequests`, `Ended` |
| `Run.NewEvents`, `OutgoingEvents` | unread and all events |

## Supersteps

A workflow runs in **supersteps**. In a superstep all steps that have incoming messages work in parallel; their messages are delivered only in the next superstep. A checkpoint is made between supersteps, when nobody is working.

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
Workflow workflow = Build();
await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, 1);
await foreach (var e in run.WatchStreamAsync())
{
    var line = e switch
    {
        SuperStepStartedEvent step => $"superstep {step.StepNumber}",
        ExecutorInvokedEvent invoked => $"  {invoked.ExecutorId} received {invoked.Data}",
        WorkflowOutputEvent output => $"  output {output.Data}",
        _ => null,
    };
    if (line is not null)
        Console.WriteLine(line);
}

static Workflow Build()
{
    Counter counter = new();
    return new WorkflowBuilder(counter).AddEdge<int>(counter, counter, n => n < 3).WithOutputFrom(counter).Build();
}

sealed class Counter() : Executor<int, int>("counter")
{
    public override async ValueTask<int> HandleAsync(int number, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        var sum = await context.ReadOrInitStateAsync("sum", () => 0, cancellationToken) + number;
        await context.QueueStateUpdateAsync("sum", sum, cancellationToken);     // gets into the checkpoint
        return number + 1;
    }
}
```

```text
superstep 0
  counter received 1
  output 2
superstep 1
  counter received 2
  output 3
```

The step with an edge to itself went through two supersteps: at the number 3 the condition of the edge did not hold, there are no new messages, and the workflow ended. An update of the state is queued and applied at the end of the superstep: parallel steps see the same picture. A consequence: the slowest step of a superstep delays the others.

## An error of a step

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
Func<int, string> pay = id => throw new TimeoutException("the bank is silent");
var step = pay.BindAsExecutor("pay");
Workflow workflow = new WorkflowBuilder(step).WithOutputFrom(step).Build();

await using Run run = await InProcessExecution.RunAsync(workflow, 1042);
foreach (var e in run.NewEvents)
    Console.WriteLine(e switch
    {
        ExecutorFailedEvent failed => $"step {failed.ExecutorId}: {failed.Data?.InnerException?.Message ?? failed.Data?.Message}",
        WorkflowErrorEvent error => $"workflow: {error.Exception?.GetType().Name}",
        _ => e.GetType().Name,
    });
Console.WriteLine($"status: {await run.GetStatusAsync()}");
```

```text
WorkflowStartedEvent
SuperStepStartedEvent
ExecutorInvokedEvent
step pay: the bank is silent
workflow: TargetInvocationException
status: Ended
```

The exception does not fly out of `RunAsync` but comes as an event: a forgotten check turns a failure into silence. Retries are made inside a step. A workflow can be continued from the last checkpoint; then the steps of the unfinished superstep run again, so they need idempotency.

## Gotchas

- A second run of the same graph throws `InvalidOperationException`: "Cannot reuse Workflow with shared Executor instances that do not implement IResettableExecutor". The graph is built anew for every run, or `IResettableExecutor` is implemented and the fields are cleared in `ResetAsync`: a forgotten field would carry the data of one request into another.
- `NewEvents` gives only unread events: a second pass over it is empty. The list is saved in a variable.
- Types are checked on delivery: a message that nobody can accept does not arrive, and the workflow ends silently.
- A checkpoint contains the data of messages: this is personal data on a disk.
- A checkpoint from an untrusted source is dangerous: it sets the state of the program.
- A large text is passed by a link and not in a message: it would get into every checkpoint.

## Interview questions

<details>
<summary>How does a workflow differ from an agent?</summary>


The order is set by a graph and not by a model. Predictability is higher, flexibility is lower.


</details>

<details>
<summary>Why not an ordinary `async` method?</summary>


It does not survive a restart and does not wait for days. Without these requirements a method is better.


</details>

<details>
<summary>What is a superstep?</summary>


A step of executing the graph: ready executors work in parallel, messages are delivered in the next superstep.


</details>

<details>
<summary>What happens on a failure in the middle of a superstep?</summary>


A return to the last checkpoint and a repetition of the whole superstep. Actions must be idempotent.


</details>

<details>
<summary>How to wait for a person for three days?</summary>


`RequestPort`, a checkpoint in a database, recovery on the answer. The process is not held.


</details>

<details>
<summary>How to update a workflow that has waiting requests?</summary>


Store the version, finish old ones with the old graph or convert them explicitly.


</details>

<details>
<summary>How does a handoff differ from an agent used as a tool?</summary>


In a handoff the specialist continues the dialog; an agent as a tool returns a result to the main one.


</details>

<details>
<summary>Why a barrier?</summary>


To wait for all parallel branches and get the results together.


</details>

<details>
<summary>How to check a workflow with a test?</summary>


Fake models, a run, a comparison of the sequence of steps and the output; recovery from a checkpoint separately.


</details>

<details>
<summary>When to take Durable Functions or Temporal?</summary>


Many services, timers, millions of processes, strict guarantees. A model is only one of the steps.


</details>

<details>
<summary>Five agents argue about a task. Is it worth it?</summary>


Rarely: price and time grow, quality not always. Compare with one agent by measurements.


</details>

## Code review checklist

- The graph covers all outcomes, there is a branch for "other".
- Payments and sendings are idempotent.
- State is kept in the context and not in fields.
- Error events are handled.
- Checkpoints are protected and deleted.
- Loops are limited in number.
- A decision with money is made by code or a person.

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Workflows: executors](https://learn.microsoft.com/agent-framework/workflows/executors)
- [Workflows: edges](https://learn.microsoft.com/agent-framework/workflows/edges)
- [Workflows: state](https://learn.microsoft.com/agent-framework/workflows/state)

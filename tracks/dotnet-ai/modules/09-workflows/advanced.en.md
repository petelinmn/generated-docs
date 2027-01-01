---
title: "09 · Workflows of several agents: advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 09-workflows
part: 2
tags: [dotnet, llm, workflow, agent-framework, human-in-the-loop, checkpoint]
versions: ".NET 11; Microsoft.Agents.AI.Workflows 1.29"
status: draft
updated: 2027-01-01
---

# 09 · Workflows of several agents: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Continuing after a restart

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Checkpointing;

DirectoryInfo folder = new("checkpoints");
CheckpointInfo saved;
using (FileSystemJsonCheckpointStore files = new(folder))
{
    await using Run run = await InProcessExecution.RunAsync(Build(), 7, CheckpointManager.CreateJson(files));
    saved = run.NewEvents.OfType<SuperStepCompletedEvent>().Last().CompletionInfo!.Checkpoint!;
    Console.WriteLine($"{await run.GetStatusAsync()}; the process stops");
}

using (FileSystemJsonCheckpointStore files = new(folder))           // the next day, a new process
{
    await using Run run = await InProcessExecution.ResumeAsync(Build(), saved, CheckpointManager.CreateJson(files));
    var request = run.NewEvents.OfType<RequestInfoEvent>().Single().Request;
    request.TryGetDataAs<Refund>(out var refund);
    await run.ResumeAsync([request.CreateResponse(new Decision(refund!, false))]);
    Console.WriteLine(run.OutgoingEvents.OfType<WorkflowOutputEvent>().Single().Data);
}
folder.Delete(recursive: true);

static Workflow Build()
{
    Func<int, Refund> find = id => { Console.WriteLine("  the order is being searched for"); return new(id, 300); };
    Func<Decision, string> finish = d => d.Approved ? "returned" : $"refused to return {d.Refund.Amount}";
    var first = find.BindAsExecutor("find");
    var employee = RequestPort.Create<Refund, Decision>("employee");
    var last = finish.BindAsExecutor("finish");
    return new WorkflowBuilder(first).AddEdge(first, employee).AddEdge(employee, last).WithOutputFrom(last).Build();
}

record Refund(int Order, decimal Amount);
record Decision(Refund Refund, bool Approved);
```

```text
  the order is being searched for
PendingRequests; the process stops
refused to return 300
```

A checkpoint is saved after every superstep: where the messages are, the state of the steps, what is being waited for. After the "restart" the order was not searched for again: the line "the order is being searched for" is printed once. The graph is built anew from the same code, with the same step names.

`CheckpointInfo` is stored in a database next to the number of the request: the workflow is found by it when the employee presses the button. For several servers a shared `ICheckpointStore` is needed instead of a folder.

## Parallel steps

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
using System.Diagnostics;

Func<string, string> start = text => text;
Func<string, ValueTask<Finding>> orders = async _ => { await Task.Delay(1000); return new("orders", "delivered on Monday"); };
Func<string, ValueTask<Finding>> rules = async _ => { await Task.Delay(1000); return new("rules", "a return within 30 days"); };

var first = start.BindAsExecutor("start");
var a = orders.BindAsExecutor("orders");
var b = rules.BindAsExecutor("rules");
Collector join = new();
Workflow workflow = new WorkflowBuilder(first)
    .AddFanOutEdge(first, [a, b])
    .AddFanInBarrierEdge([a, b], join)
    .WithOutputFrom(join)
    .Build();

var time = Stopwatch.GetTimestamp();
await using Run run = await InProcessExecution.RunAsync(workflow, "May I return the tea?");
foreach (var output in run.NewEvents.OfType<WorkflowOutputEvent>())
    Console.WriteLine(output.Data);
Console.WriteLine($"less than 1.9 s: {Stopwatch.GetElapsedTime(time).TotalSeconds < 1.9}");

record Finding(string Source, string Text);

sealed partial class Collector() : Executor<Finding>("join")
{
    private readonly List<Finding> _found = [];

    public override async ValueTask HandleAsync(Finding finding, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        _found.Add(finding);
        if (_found.Count == 2)
            await context.YieldOutputAsync(string.Join("; ", _found.OrderBy(f => f.Source).Select(f => $"{f.Source}: {f.Text}")), cancellationToken);
    }

    protected override ProtocolBuilder ConfigureProtocol(ProtocolBuilder protocol) =>
        base.ConfigureProtocol(protocol).YieldsOutput<string>();
}
```

```text
orders: delivered on Monday; rules: a return within 30 days
less than 1.9 s: True
```

The fan-out sends the message to both steps, the barrier waits for both results and passes them on together. Two pauses of a second took less than 1.9 s: the steps ran at the same time. Independent requests to a model are sped up this way.

## Agents in a chain

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
AIAgent writer = new FakeChatClient((messages, _) => new(ChatRole.Assistant, "We sent your tea yesterday!!!"))
    .AsAIAgent(name: "writer", instructions: "Write a draft of an answer.");
AIAgent editor = new FakeChatClient((messages, _) => new(ChatRole.Assistant, messages[^1].Text.Trim().TrimEnd('!') + "."))
    .AsAIAgent(name: "editor", instructions: "Make the draft calm and brief.");

AIAgent team = AgentWorkflowBuilder.BuildSequential([writer, editor]).AsAIAgent(name: "team");
AgentResponse response = await team.RunAsync("Where is my tea?");
foreach (var message in response.Messages)
    Console.WriteLine($"{message.AuthorName}: {message.Text}");
```

```text
writer: We sent your tea yesterday!!!
editor: We sent your tea yesterday.
```

A ready-made builder connects agents: the output of one is the input of the next. `AsAIAgent` turns the whole workflow into an agent again, and the calling code does not know that there is a team inside. The pair "writes — checks" is useful when the checker has other instructions and criteria.

## Handing a dialog over

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
AIAgent triage = new FakeChatClient((messages, options) =>
    {
        var target = options!.Tools!.Single(t => t.Description.Contains(messages[^1].Text.Contains("money") ? "refunds" : "delivery"));
        return new(ChatRole.Assistant, [new FunctionCallContent("1", target.Name)]);
    }).AsAIAgent(name: "triage", instructions: "Hand the customer over to a specialist.");
AIAgent refund = new FakeChatClient((_, _) => new(ChatRole.Assistant, "I will return the money in 5 days."))
    .AsAIAgent(name: "refund", description: "refunds");
AIAgent delivery = new FakeChatClient((_, _) => new(ChatRole.Assistant, "The courier comes tomorrow."))
    .AsAIAgent(name: "delivery", description: "delivery");

AIAgent support = AgentWorkflowBuilder.CreateHandoffBuilderWith(triage)
    .WithHandoffs(triage, [refund, delivery])
    .Build().AsAIAgent(name: "support");
foreach (var text in new[] { "Give me my money back", "Where is the courier?" })
{
    var last = (await support.RunAsync(text)).Messages.Last(m => m.Text.Length > 0);
    Console.WriteLine($"{last.AuthorName}: {last.Text}");
}
```

```text
refund: I will return the money in 5 days.
delivery: The courier comes tomorrow.
```

The dispatcher gets a "hand over" tool for every specialist and chooses by the description. The difference from the agent used as a tool in module 08: after a handoff the specialist talks to the customer itself, not through the dispatcher's retelling.

| Pattern | When |
|---|---|
| a chain | the order is known: draft → edit → translation |
| parallel | independent opinions or searches |
| a handoff | one interlocutor, different specialists |
| a group chat, Magentic | an open task; expensive and hard to predict |

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| a payment in a step without a key | a repetition after recovery | idempotency |
| a step renamed while requests are waiting | an old checkpoint does not fit the graph | the version of the workflow next to the checkpoint |
| state in the fields of a step | lost on recovery | the state of the context |
| waiting for an answer forever | forgotten requests | a deadline and a reminder from outside |

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Checkpoints](https://learn.microsoft.com/agent-framework/workflows/checkpoints)
- [Handoff orchestration](https://learn.microsoft.com/agent-framework/workflows/orchestrations/handoff)

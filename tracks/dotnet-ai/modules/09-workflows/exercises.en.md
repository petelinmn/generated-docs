---
title: "Exercises: 09 · Workflows of several agents"
lang: en
track: dotnet-ai
kind: module
doc: exercises
slug: 09-workflows
part: 2
tags: [dotnet, llm, workflow, agent-framework, human-in-the-loop, checkpoint]
versions: ".NET 11; Microsoft.Agents.AI.Workflows 1.29"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Workflows of several agents

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## 1. Three levels of approval

**Task:** a refund up to 50 at once, up to 1000 by an employee, above by the director. Check the boundaries.

<details>
<summary>Hint</summary>


The conditions must neither overlap nor leave gaps.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
Func<int, int> check = amount => amount;
Func<int, string> automatic = amount => $"{amount}: returned";
Func<int, string> employee = amount => $"{amount}: to an employee";
Func<int, string> director = amount => $"{amount}: to the director";
foreach (var amount in new[] { 50, 51, 5000 })
{
    await using Run run = await InProcessExecution.RunAsync(Build(), amount);
    Console.WriteLine(run.NewEvents.OfType<WorkflowOutputEvent>().Single().Data);
}

Workflow Build()
{
    var first = check.BindAsExecutor("check");
    ExecutorBinding a = automatic.BindAsExecutor("automatic"), b = employee.BindAsExecutor("employee"), c = director.BindAsExecutor("director");
    return new WorkflowBuilder(first)
        .AddEdge<int>(first, a, x => x <= 50)
        .AddEdge<int>(first, b, x => x is > 50 and <= 1000)
        .AddEdge<int>(first, c, x => x > 1000)
        .WithOutputFrom(a, b, c)
        .Build();
}
```

```text
50: returned
51: to an employee
5000: to the director
```


</details>

## 2. A draft with a check

**Task:** a model writes an answer, code checks the length. A bad draft is rewritten, at most three times, then it goes to an employee.

<details>
<summary>Hint</summary>


An edge may lead back; keep the attempt number in the message.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
Queue<string> drafts = new(["Wait!", "Your parcel will arrive tomorrow."]);
using IChatClient model = new FakeChatClient((_, _) => new(ChatRole.Assistant, drafts.Dequeue()));

Func<Draft, ValueTask<Draft>> write = async draft => new((await model.GetResponseAsync("Write an answer")).Text, draft.Attempt + 1, false);
Func<Draft, Draft> check = draft => draft with { Good = draft.Text.Length >= 20 };
Func<Draft, string> send = draft => $"attempt {draft.Attempt}: {draft.Text}";
Func<Draft, string> giveUp = draft => "to an employee";
ExecutorBinding w = write.BindAsExecutor("write"), c = check.BindAsExecutor("check"), s = send.BindAsExecutor("send"), g = giveUp.BindAsExecutor("give up");

Workflow workflow = new WorkflowBuilder(w)
    .AddEdge(w, c)
    .AddEdge<Draft>(c, s, d => d!.Good)
    .AddEdge<Draft>(c, w, d => !d!.Good && d.Attempt < 3)
    .AddEdge<Draft>(c, g, d => !d!.Good && d.Attempt >= 3)
    .WithOutputFrom(s, g)
    .Build();
await using Run run = await InProcessExecution.RunAsync(workflow, new Draft("", 0, false));
Console.WriteLine(run.NewEvents.OfType<WorkflowOutputEvent>().Single().Data);

record Draft(string Text, int Attempt, bool Good);
```

```text
attempt 2: Your parcel will arrive tomorrow.
```


</details>

## 3. A payment once

**Task:** the same refund is started twice. The money must be sent once.

<details>
<summary>Hint</summary>


The key is the number of the refund; the previous result is returned without an action.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
var paid = 0;
Dictionary<int, string> payments = [];                              // a table with a unique key in a database
Func<int, string> pay = id =>
{
    if (payments.TryGetValue(id, out var done))
        return $"already done: {done}";
    paid++;
    return payments[id] = $"payment {id}";
};
for (var i = 0; i < 2; i++)
{
    var step = pay.BindAsExecutor("pay");
    Workflow workflow = new WorkflowBuilder(step).WithOutputFrom(step).Build();
    await using Run run = await InProcessExecution.RunAsync(workflow, 1042);
    Console.WriteLine(run.NewEvents.OfType<WorkflowOutputEvent>().Single().Data);
}
Console.WriteLine($"money was sent {paid} time(s)");
```

```text
payment 1042
already done: payment 1042
money was sent 1 time(s)
```

In a database the check and the write are done in one operation: a unique key.


</details>

---
title: "Упражнения: 09 · Сценарии из нескольких агентов"
lang: ru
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

# Упражнения: 09 · Сценарии из нескольких агентов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## 1. Три уровня согласования

**Задача:** возврат до 50 — сразу, до 1000 — сотрудник, выше — директор. Проверьте границы.

<details>
<summary>Подсказка</summary>


Условия не должны пересекаться и оставлять дыр.


</details>

<details>
<summary>Решение</summary>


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

## 2. Черновик с проверкой

**Задача:** модель пишет ответ, код проверяет длину. Плохой черновик переписывается, не больше трёх раз, потом — сотруднику.

<details>
<summary>Подсказка</summary>


Ребро может вести назад; номер попытки держите в сообщении.


</details>

<details>
<summary>Решение</summary>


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

## 3. Платёж один раз

**Задача:** один и тот же возврат запущен дважды. Деньги должны уйти один раз.

<details>
<summary>Подсказка</summary>


Ключ — номер возврата; прежний результат возвращается без действия.


</details>

<details>
<summary>Решение</summary>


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

В базе проверку и запись делают одной операцией: уникальный ключ.


</details>

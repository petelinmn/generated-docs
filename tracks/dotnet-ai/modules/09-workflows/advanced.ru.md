---
title: "09 · Сценарии из нескольких агентов: продвинутая теория"
lang: ru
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

# 09 · Сценарии из нескольких агентов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Продолжить после перезапуска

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

Контрольная точка сохраняется после каждого такта: где находятся сообщения, состояние шагов, чего ждут. После «перезапуска» заказ второй раз не искали: строка «the order is being searched for» напечатана один раз. Граф при этом строят заново из того же кода, с теми же именами шагов.

`CheckpointInfo` хранят в базе рядом с номером заявки: по нему сценарий находят, когда сотрудник нажмёт кнопку. Для нескольких серверов вместо папки нужен общий `ICheckpointStore`.

## Параллельные шаги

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

Разветвление отправляет сообщение обоим шагам, барьер ждёт оба результата и передаёт их вместе. Две паузы по секунде заняли меньше 1,9 с: шаги шли одновременно. Так ускоряют независимые запросы к модели.

## Агенты по цепочке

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

Готовый построитель соединяет агентов: вывод одного — вход следующего. `AsAIAgent` превращает весь сценарий снова в агента, и вызывающий код не знает, что внутри команда. Пара «пишет — проверяет» полезна, когда у проверяющего другие инструкции и критерии.

## Передача диалога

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

Диспетчер получает инструмент «передать» на каждого специалиста и выбирает по описанию. Отличие от агента-инструмента из модуля 08: после передачи с покупателем говорит сам специалист, а не пересказ диспетчера.

| Схема | Когда |
|---|---|
| цепочка | порядок известен: черновик → правка → перевод |
| параллель | независимые мнения или поиски |
| передача | один собеседник, разные специалисты |
| групповой чат, Magentic | открытая задача; дорого и трудно предсказать |

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| платёж в шаге без ключа | повтор после восстановления | идемпотентность |
| переименован шаг, пока заявки ждут | старая точка не подходит к графу | версия сценария рядом с точкой |
| состояние в полях шага | теряется при восстановлении | состояние контекста |
| ждать ответа вечно | забытые заявки | срок и напоминание снаружи |

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Checkpoints](https://learn.microsoft.com/agent-framework/workflows/checkpoints)
- [Handoff orchestration](https://learn.microsoft.com/agent-framework/workflows/orchestrations/handoff)

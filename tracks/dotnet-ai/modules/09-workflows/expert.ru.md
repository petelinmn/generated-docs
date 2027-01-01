---
title: "09 · Сценарии из нескольких агентов: экспертная теория"
lang: ru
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

# 09 · Сценарии из нескольких агентов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник

| Элемент | Назначение |
|---|---|
| `Executor<TIn>`, `Executor<TIn, TOut>` | шаг-класс; имя — в конструкторе |
| `BindAsExecutor` | шаг из функции, агента, порта, вложенного сценария |
| `AddEdge`, `AddEdge<T>(…, условие)` | прямое и условное ребро |
| `AddFanOutEdge`, `AddFanInBarrierEdge` | разветвление и сбор |
| `IWorkflowContext.SendMessageAsync` | отправить ещё сообщение |
| `YieldOutputAsync` | выдать итог, можно несколько |
| `ReadOrInitStateAsync`, `QueueStateUpdateAsync` | состояние, попадающее в контрольную точку |
| `RunAsync`, `RunStreamingAsync`, `ResumeAsync` | запуск, события по мере появления, восстановление |
| `RunStatus` | `NotStarted`, `Running`, `Idle`, `PendingRequests`, `Ended` |
| `Run.NewEvents`, `OutgoingEvents` | непрочитанные и все события |

## Такты

Сценарий выполняется **тактами** (superstep). В такте все шаги, у которых есть входящие сообщения, работают параллельно; их сообщения доставляются только в следующем такте. Контрольная точка ставится между тактами, когда никто не работает.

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

Шаг с ребром на самого себя прошёл два такта: на числе 3 условие ребра не выполнилось, новых сообщений нет, и сценарий закончился. Обновление состояния поставлено в очередь и применяется в конце такта: параллельные шаги видят одинаковую картину. Следствие: самый медленный шаг такта задерживает остальных.

## Ошибка шага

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

Исключение не вылетает из `RunAsync`, а приходит событием: забытая проверка превращает сбой в тишину. Повторы делают внутри шага. Сценарий можно продолжить с последней контрольной точки — тогда шаги незавершённого такта выполнятся снова, поэтому им нужна идемпотентность.

## Подвохи

- Второй запуск того же графа бросает `InvalidOperationException`: «Cannot reuse Workflow with shared Executor instances that do not implement IResettableExecutor». Граф строят заново на каждый запуск или реализуют `IResettableExecutor` и в `ResetAsync` очищают поля: забытое поле перенесёт данные одной заявки в другую.
- `NewEvents` отдаёт только непрочитанные события: второй проход по нему пуст. Список сохраняют в переменную.
- Типы проверяются при доставке: сообщение, которое никто не умеет принять, не доходит, и сценарий молча заканчивается.
- Контрольная точка содержит данные сообщений: это личные данные на диске.
- Точка из недоверенного источника опасна: она задаёт состояние программы.
- Большой текст передают ссылкой, а не сообщением: он попадёт в каждую точку.

## Вопросы с собеседований

<details>
<summary>Чем сценарий отличается от агента?</summary>


Порядок задаёт граф, а не модель. Предсказуемость выше, гибкость ниже.


</details>

<details>
<summary>Почему не обычный метод `async`?</summary>


Он не переживёт перезапуск и не ждёт днями. Без этих требований метод лучше.


</details>

<details>
<summary>Что такое такт?</summary>


Шаг выполнения графа: готовые исполнители работают параллельно, сообщения доставляются в следующем такте.


</details>

<details>
<summary>Что произойдёт при сбое посреди такта?</summary>


Возврат к последней точке и повтор всего такта. Действия должны быть идемпотентны.


</details>

<details>
<summary>Как ждать человека трое суток?</summary>


`RequestPort`, контрольная точка в базе, восстановление по ответу. Процесс не держат.


</details>

<details>
<summary>Как обновить сценарий, у которого есть ожидающие заявки?</summary>


Хранить версию, старые завершать старым графом или переводить явно.


</details>

<details>
<summary>Чем передача отличается от агента-инструмента?</summary>


При передаче диалог продолжает специалист; агент-инструмент возвращает результат главному.


</details>

<details>
<summary>Зачем барьер?</summary>


Дождаться всех параллельных ветвей и получить результаты вместе.


</details>

<details>
<summary>Как проверить сценарий тестом?</summary>


Подставные модели, запуск, сравнение последовательности шагов и итога; отдельно — восстановление из точки.


</details>

<details>
<summary>Когда взять Durable Functions или Temporal?</summary>


Много служб, таймеры, миллионы процессов, строгие гарантии. Модель — лишь один из шагов.


</details>

<details>
<summary>Пять агентов спорят о задаче. Стоит ли?</summary>


Редко: цена и время растут, качество — не всегда. Сравнивают с одним агентом на измерениях.


</details>

## Чек-лист code review

- Граф покрывает все исходы, есть ветка «прочее».
- Платежи и отправки идемпотентны.
- Состояние хранится в контексте, а не в полях.
- События ошибок обрабатываются.
- Контрольные точки защищены и удаляются.
- Циклы ограничены по числу.
- Решение с деньгами принимает код или человек.

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Workflows: исполнители](https://learn.microsoft.com/agent-framework/workflows/executors)
- [Workflows: рёбра](https://learn.microsoft.com/agent-framework/workflows/edges)
- [Workflows: состояние](https://learn.microsoft.com/agent-framework/workflows/state)

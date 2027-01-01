---
title: "09 · Сценарии из нескольких агентов: базовая теория"
lang: ru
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

# 09 · Сценарии из нескольких агентов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [агенты](../08-agents/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Агент из [модуля 08](../08-agents/overview.ru.md) сам решает, что делать. С возвратом денег так нельзя: сначала найти заказ, потом проверить сумму, крупную показать сотруднику и только затем платить. Сотрудник ответит через час, а сервер за это время могут перезапустить. После модуля читатель умеет:

- описать порядок шагов графом;
- ветвить его условиями;
- остановить сценарий до ответа человека.

## Модель: бланк с маршрутом

Представьте бумажный бланк, который ходит по кабинетам. На обороте нарисован маршрут: из первого кабинета — во второй, а если сумма больше 50 — к начальнику. В каждом кабинете делают своё дело и не думают о маршруте. Если начальник ушёл, бланк ждёт на столе.

```mermaid
flowchart LR
  F["найти заказ"] -- "до 50" --> A["автоматически"]
  F -- "больше 50" --> E["сотрудник"]
  A --> P["вернуть деньги"]
  E --> P
```

Кабинет — **исполнитель** (executor), стрелка — **ребро** (edge), бланк — сообщение: обычный тип C#.

## Первый граф

Нужен один файл `app.cs`; модели в первых примерах нет, чтобы был виден сам механизм.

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

- `BindAsExecutor` делает шаг из обычной функции. Имя шага видно в событиях и на схеме.
- `AddEdge<Letter>` с условием пропускает сообщение, только если функция вернула `true`.
- `WithOutputFrom` говорит, чей результат — итог сценария.
- Запуск возвращает события: какой шаг начат, закончен, какой итог. По ним строят журнал и показывают ход работы.
- `Build` строит граф заново для каждого запуска: шаги из функций повторно использовать нельзя, библиотека бросит исключение.
- `ToMermaidString` рисует схему прямо из кода: документация не расходится с программой.

В настоящем помощнике шаг `read` вызывает модель со [структурированным ответом](../02-prompts-and-structured-output/overview.ru.md). Остальное не меняется: решение модели — данные, маршрут — код.

## Ожидание человека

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

- Заказ 1042 стоит 15: сценарий дошёл до конца сам, состояние `Idle`.
- Заказ 7 стоит 300: сообщение попало в `RequestPort`, и сценарий остановился в состоянии `PendingRequests`. Никакой поток при этом не занят.
- Событие `RequestInfoEvent` содержит вопрос. Приложение показывает его сотруднику и вызывает `ResumeAsync` с ответом.
- Тип ответа `Decision` продолжает путь по графу, как будто его вернул обычный шаг.

## Когда использовать

**Подходит:**

- процесс с деньгами, согласованиями, проверками;
- работа дольше одного запроса: часы и дни;
- несколько агентов с разными обязанностями в известном порядке.

**Не подходит, лучше взять другое:**

- один-два вызова без пауз → метод `async`;
- порядок неизвестен → агент;
- процесс без модели на множество служб → специализированные движки: Durable Functions, Temporal.

| | метод `async` | сценарий | агент |
|---|---|---|---|
| порядок задаёт | код | граф | модель |
| переживает перезапуск | нет | да, с контрольными точками | сеанс |
| ждёт человека | неудобно | `RequestPort` | подтверждение инструмента |
| схема процесса | нет | из кода | нет |

## Попробуйте сами

<details>
<summary>Добавьте письмо «Hello». Что произойдёт с первым примером?</summary>


Тема будет `delivery`: так устроена функция `read`. Если сделать тему `other`, ни одно ребро не подойдёт, итога не будет, и `Single()` бросит исключение. Ветка «всё остальное» нужна всегда.


</details>

<details>
<summary>Ответьте сотрудником `false`. Какой будет итог?</summary>


«refused»: решение прошло по тому же ребру, а шаг `finish` учёл отказ.


</details>

<details>
<summary>Сделайте оба условия верными для одного письма. Сколько шагов сработает?</summary>


Оба: рёбра независимы, сообщение уйдёт по каждому подходящему.


</details>

## Ошибки новичка

- ❌ Условия не покрывают все случаи → ✅ ветка по умолчанию.
- ❌ Спрашивать человека внутри шага через `Console.ReadLine` → ✅ `RequestPort`.
- ❌ Поручить модели выбор следующего шага с деньгами → ✅ модель даёт данные, условие проверяет код.
- ❌ Граф из двадцати шагов по одной строке → ✅ шаг — законченное действие.

## Итоги

- Сценарий — шаги и рёбра с условиями, сообщения — типы C#.
- Ожидание человека — часть графа и не занимает поток.
- Маршрут предсказуем, модель работает внутри шагов.

**Дальше:** часть 2 пройдена: помощник ищет, спрашивает, возвращает деньги. Но насколько хорошо он это делает и не стало ли хуже после правки промпта — [модуль 10](../10-evaluation-and-testing/overview.ru.md).

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Workflows](https://learn.microsoft.com/agent-framework/workflows/)
- [Human-in-the-loop](https://learn.microsoft.com/agent-framework/workflows/human-in-the-loop)

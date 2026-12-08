---
title: "08 · Serverless: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 08-serverless
part: 2
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-08
---

# 08 · Serverless: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Durable Functions и replay

Durable Functions позволяют писать состояние процесса обычным кодом: **orchestrator** вызывает **activity** функции и ждёт, **entity** функции хранят состояние. Оркестратор не «спит» в памяти: после каждого ожидания он выполняется заново с начала, а уже выполненные шаги берутся из истории. Модель:

```csharp
var history = new List<(string Name, string Result)>();
Console.WriteLine("first run:");
Run(() => Orchestrate(history, () => false), steps: 1); // the host stops after one activity
Console.WriteLine("replay:");
Run(() => Orchestrate(history, () => false), steps: 2);
Console.WriteLine("replay with a decision that changed:");
Run(() => Orchestrate(history, () => true), steps: 2);

void Run(Action orchestration, int steps)
{
    try { Budget.Left = steps; orchestration(); }
    catch (Suspend) { Console.WriteLine("  suspended"); }
    catch (InvalidOperationException e) { Console.WriteLine($"  {e.Message}"); }
}

static void Orchestrate(List<(string Name, string Result)> history, Func<bool> isNight)
{
    var step = 0;
    // isNight stands for DateTime.Now, Random or Guid.NewGuid inside an orchestrator.
    Call(isNight() ? "notify-later" : "charge");
    Call("ship");
    Console.WriteLine("  done");

    void Call(string name)
    {
        if (step < history.Count)
        {
            var recorded = history[step++];
            if (recorded.Name != name)
                throw new InvalidOperationException($"nondeterministic: history has {recorded.Name}, code asks {name}");
            Console.WriteLine($"  {name}: from history");
            return;
        }
        if (Budget.Left-- == 0) throw new Suspend();
        Console.WriteLine($"  {name}: executed");
        history.Add((name, "ok"));
        step++;
    }
}

static class Budget { public static int Left; }
sealed class Suspend : Exception;
```

```text
first run:
  charge: executed
  suspended
replay:
  charge: from history
  ship: executed
  done
replay with a decision that changed:
  nondeterministic: history has charge, code asks notify-later
```

Поэтому в оркестраторе запрещены текущее время, случайные числа и новые GUID (есть замены в контексте), прямые обращения к сети и базе, чтение изменяющегося окружения и обычные задержки (есть durable-таймеры). Всё это выносят в activity.

> ⚠️ Проверить: 

## Шаблоны и версионирование

| Шаблон | Суть |
|---|---|
| Цепочка | шаги по очереди |
| Fan-out/fan-in | много параллельных activity и сбор результатов |
| Асинхронный HTTP | принять, вернуть адрес статуса |
| Ожидание события | например, подтверждения человеком, с таймаутом |

Изменение кода оркестратора при незавершённых экземплярах ломает их replay (как в модели выше): планируйте версионирование. Компенсации при частичном сбое — это сага, см. [распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md).

> ⚠️ Проверить: 

## Соответствия и границы

- Функция должна делать одно дело; «монолит из функций» с цепочками HTTP-вызовов хрупок.
- Между шагами ставьте очереди или оркестратор.
- Наблюдаемость обязательна: без трассировки путь события не восстановить.

| Azure | AWS | Google Cloud |
|---|---|---|
| Azure Functions | Lambda | Cloud Functions |
| Durable Functions | Step Functions | Workflows |
| Event Grid triggers | EventBridge rules | Eventarc |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Сколько триггеров у функции?</summary>

Ровно один.

→ [основы](basics.ru.md#триггеры-и-привязки)

</details>

<details><summary>2. Зачем класть работу в очередь из HTTP-функции?</summary>

Быстрый ответ и повторы.

→ [основы](basics.ru.md#функция-на-net)

</details>

<details><summary>3. Что такое isolated worker?</summary>

Отдельный процесс .NET от хоста.

→ [основы](basics.ru.md#модели-net-и-планы)

</details>

<details><summary>4. Что будет с сообщением после пяти неудач?</summary>

Уйдёт в poison-очередь.

→ [продвинутая](advanced.ru.md#повторы-и-poison-очередь)

</details>

<details><summary>5. Что такое холодный старт?</summary>

Задержка запуска экземпляра после простоя.

→ [продвинутая](advanced.ru.md#масштабирование-и-холодный-старт)

</details>

<details><summary>6. Почему клиенты создают один раз?</summary>

Чтобы не исчерпать соединения.

→ [продвинутая](advanced.ru.md#масштабирование-и-холодный-старт)

</details>

<details><summary>7. Почему оркестратор детерминирован?</summary>

Он переигрывается по истории.

→ [эксперт](expert.ru.md#durable-functions-и-replay)

</details>

<details><summary>8. Где делать запрос в базу?</summary>

В activity.

→ [эксперт](expert.ru.md#durable-functions-и-replay)

</details>

<details><summary>9. Чем опасен деплой во время работы оркестраций?</summary>

Новый код не совпадёт с историей.

→ [эксперт](expert.ru.md#шаблоны-и-версионирование)

</details>

<details><summary>10. Когда не нужен serverless?</summary>

Равномерная высокая нагрузка или долгие вычисления.

→ [эксперт](expert.ru.md#соответствия-и-границы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [07 · Обмен сообщениями](../../modules/07-messaging/overview.ru.md)
- [Фоновые задачи в C#](../../../csharp/recipes/background-jobs/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Triggers and bindings](https://learn.microsoft.com/en-us/azure/azure-functions/functions-triggers-bindings)
- [.NET isolated worker](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide)
- [Queue Storage trigger](https://learn.microsoft.com/en-us/azure/azure-functions/functions-bindings-storage-queue-trigger)
- [Durable Functions overview](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-overview)
- [Orchestrator code constraints](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-code-constraints)
- [Hosting plans](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)

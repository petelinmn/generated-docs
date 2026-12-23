---
title: "Сообщения и события: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 08-messaging-and-events
part: 2
tags: [messaging, events, queue, log, delivery-semantics, backpressure, dead-letter]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Сообщения и события: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Согласованность и CAP](../07-consistency-and-cap/basics.ru.md), async/await · **Время:** ~2 ч

## О чём этот модуль

Оформление заказа в интернет-магазине должно списать деньги, зарезервировать товар на складе, отправить письмо и обновить поиск. Если сервис заказов вызывает все четыре сервиса синхронно, то сбой почты ломает заказ, задержки складываются, а добавление пятого получателя требует менять сервис заказов. [Модуль 07](../07-consistency-and-cap/basics.ru.md) показал, что строгая согласованность между сервисами дорога. Альтернатива — **сообщения**: сервис записывает факт «заказ оплачен» и идёт дальше, а остальные обрабатывают его позже, каждый в своём темпе.

Модуль отвечает на вопросы:

1. **Что передают в сообщениях** (команды и события) и **как они хранятся** (очередь или журнал).
2. **Что гарантирует доставка** и почему сообщение может прийти дважды или не прийти.
3. **Что делать, когда получатель не успевает** (backpressure) и когда сообщение «ядовитое» (dead-letter queue).

После модуля можно выбрать между очередью и журналом, расставить подтверждения так, чтобы сбой не терял и не дублировал работу, и защитить систему от перегрузки. Следующий шаг — [паттерны надёжности](../09-reliability-patterns/basics.ru.md): как сделать надёжными вызовы, которые всё-таки остаются синхронными.

## Команды и события

Аналогия: почта. Письмо-приказ («пришлите смету») адресовано конкретному получателю и ждёт выполнения. Объявление на доске («смета утверждена») читает кто угодно — и кто-то среагирует, а кто-то нет. **Команда** — просьба что-то сделать: одному владельцу. **Событие** — сообщение о том, что уже произошло: его могут читать любые подписчики, и отправитель не знает о них.

| | Команда | Событие |
|---|---|---|
| Смысл | «сделай» | «произошло» |
| Имя | `ChargeCard` (повелительное) | `OrderPaid` (прошедшее время) |
| Получатель | один владелец | сколько угодно подписчиков |
| Отправитель знает получателя | да | нет |

Событие связывает сервисы слабее: заказ публикует `OrderPaid`, а склад, почта и поиск подписываются независимо; добавить шестого подписчика можно, не трогая заказ.

```mermaid
flowchart LR
    O[Заказы] -->|OrderPaid| B{{Брокер}}
    B --> W[Склад]
    B --> M[Почта]
    B --> S[Поиск]
```

## Очередь и журнал

Брокер сообщений — посредник, который принимает сообщения и отдаёт их получателям. Хранит он их двумя способами:

| | Очередь | Журнал |
|---|---|---|
| После обработки | сообщение удаляется | остаётся до истечения срока хранения |
| Позицию чтения ведёт | брокер | сам потребитель или его группа (offset) |
| Повторное чтение | обычно нет | да, можно перемотать назад |
| Несколько независимых читателей | через отдельные очереди | естественно: у каждой группы свой offset |
| Пример | [RabbitMQ](../../../rabbitmq/modules/01-messaging-basics/overview.ru.md) | [Kafka](../../../kafka/modules/01-kafka-basics/overview.ru.md) |

Очередь подходит для задач («отправь письмо»): задача выполнена и больше не нужна. Журнал — для событий, которые нужны разным читателям и, возможно, снова позже (построить новый индекс, исправить ошибку и пересчитать).

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o messaging
cd messaging
```

Файлы `Ex01_Backpressure.cs`, `Ex02_Delivery.cs`, `Ex03_Log.cs` и `Ex04_DeadLetter.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Брокер в примерах — объекты в одном процессе: так сбои задаются явно, а вывод повторяется при каждом запуске. Настоящие брокеры разобраны в треках RabbitMQ и Kafka.

## Гарантии доставки и подтверждения

Потребитель получает сообщение, обрабатывает его и **подтверждает** (ack) — сообщает брокеру, что сообщение можно забыть. Пока подтверждения нет, брокер считает его незавершённым и доставит снова. Всё зависит от того, где в этой цепочке случится сбой, и от порядка «подтвердить» и «обработать».

Файл `Ex02_Delivery.cs` моделирует потребителя, который один раз падает на заданном сообщении между двумя шагами и перезапускается:

```csharp
// Example: the position of the acknowledgement decides what a crash does.
// Module: system-design/08-messaging-and-events (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Delivery"
namespace Messaging.Examples;

public sealed record Message(string Id, int Amount);

public enum Ack { BeforeProcessing, AfterProcessing }

public sealed class Account
{
    private readonly HashSet<string> _processed = [];

    public int Balance { get; private set; }

    public void Apply(Message message) => Balance += message.Amount;

    // In a real system the id and the effect are saved in one transaction.
    public void ApplyOnce(Message message)
    {
        if (_processed.Add(message.Id)) Balance += message.Amount;
    }
}

public static class Delivery
{
    // The consumer crashes once, on the given message, between the two steps, then restarts.
    public static void Consume(IReadOnlyList<Message> queue, Ack ack, string crashOn, Action<Message> handle)
    {
        int committed = 0; // offset of the next message after a restart
        bool crashed = false;

        while (committed < queue.Count)
        {
            Message message = queue[committed];
            bool crashNow = !crashed && message.Id == crashOn;
            crashed |= crashNow;

            if (ack == Ack.BeforeProcessing)
            {
                committed++;
                if (crashNow) continue; // acknowledged, never processed: lost
                handle(message);
            }
            else
            {
                handle(message);
                if (crashNow) continue; // processed, not acknowledged: delivered again
                committed++;
            }
        }
    }
}
```

Три сообщения — зачисления на счёт 10, 20 и 30; потребитель падает на втором. Начало `Program.cs`:

```csharp
using System.Threading.Channels;
using Messaging.Examples;

// 1. Where the acknowledgement stands decides what a crash does.
Message[] queue = [new("m1", 10), new("m2", 20), new("m3", 30)];

var atMostOnce = new Account();
Delivery.Consume(queue, Ack.BeforeProcessing, crashOn: "m2", atMostOnce.Apply);
Console.WriteLine($"ack before, crash on m2: balance = {atMostOnce.Balance} (m2 lost)");

var atLeastOnce = new Account();
Delivery.Consume(queue, Ack.AfterProcessing, crashOn: "m2", atLeastOnce.Apply);
Console.WriteLine($"ack after,  crash on m2: balance = {atLeastOnce.Balance} (m2 applied twice)");

var effectivelyOnce = new Account();
Delivery.Consume(queue, Ack.AfterProcessing, crashOn: "m2", effectivelyOnce.ApplyOnce);
Console.WriteLine($"ack after + dedup:       balance = {effectivelyOnce.Balance} (correct)");
```

```text
ack before, crash on m2: balance = 40 (m2 lost)
ack after,  crash on m2: balance = 80 (m2 applied twice)
ack after + dedup:       balance = 60 (correct)
```

Разбор:

- **Подтверждение до обработки** (at-most-once, «не более одного раза»): сообщение подтверждено, потребитель упал, не успев его обработать, — оно потеряно, баланс 40 вместо 60.
- **Подтверждение после обработки** (at-least-once, «не менее одного раза»): потребитель обработал, упал до подтверждения; после перезапуска брокер доставил сообщение снова, и 20 зачислено дважды: баланс 80.
- **Подтверждение после обработки плюс дедупликация** (`ApplyOnce`): повтор узнаётся по идентификатору и пропускается: баланс 60. Это **идемпотентный потребитель** — тот же принцип, что `Idempotency-Key` в [модуле 05](../05-api-design/basics.ru.md).

Вывод, на который опирается вся практика: «ровно один раз» на уровне доставки получить нельзя, но можно получить **ровно один эффект**, сочетая доставку «не менее одного раза» и идемпотентную обработку. В реальной системе идентификатор обработанного сообщения и результат записываются в одной транзакции. Автоматическое подтверждение в брокерах («отправил и забыл») соответствует варианту с потерей и небезопасно для важных данных.

## Журнал

Файл `Ex03_Log.cs` — журнал только для добавления, у каждой группы потребителей своя позиция (offset):

```csharp
// Example: an append-only log: reading does not remove, each group has its own offset.
// Module: system-design/08-messaging-and-events (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~EventLog"
namespace Messaging.Examples;

public sealed class EventLog
{
    private readonly List<string> _events = [];
    private readonly Dictionary<string, int> _offsets = [];

    public void Append(string e) => _events.Add(e);

    public IReadOnlyList<string> Poll(string group, int max = 100)
    {
        int offset = _offsets.GetValueOrDefault(group);
        return _events.GetRange(offset, Math.Min(max, _events.Count - offset));
    }

    public void Commit(string group, int count) => _offsets[group] = _offsets.GetValueOrDefault(group) + count;

    // Replay: move the offset back and read history again.
    public void Seek(string group, int offset) => _offsets[group] = offset;

    public int Lag(string group) => _events.Count - _offsets.GetValueOrDefault(group);
}
```

Продолжение `Program.cs`:

```csharp
// 2. A log: reading does not remove; every group has its own offset.
var log = new EventLog();
foreach (var e in new[] { "OrderCreated", "OrderPaid", "OrderShipped", "OrderDelivered" }) log.Append(e);
var billing = log.Poll("billing");
log.Commit("billing", billing.Count);
var search = log.Poll("search", max: 2);
log.Commit("search", search.Count);
Console.WriteLine($"billing read {billing.Count}, lag {log.Lag("billing")}; search read {search.Count}, lag {log.Lag("search")}");
log.Seek("billing", 0);
Console.WriteLine($"billing replays from the start: {string.Join(", ", log.Poll("billing", max: 2))}");
```

```text
billing read 4, lag 0; search read 2, lag 2
billing replays from the start: OrderCreated, OrderPaid
```

Разбор: чтение не удаляет события. Группа `billing` дочитала всё (отставание `lag` равно 0), а `search` прочитала два и отстаёт на два: у каждой группы своя позиция. После `Seek("billing", 0)` группа читает историю заново — так восстанавливают данные после ошибки или строят новый индекс. Сообщения живут, пока не истечёт срок хранения журнала.

## Перегрузка и backpressure

Если производитель пишет быстрее, чем потребитель читает, буфер растёт, пока не кончится память. **Backpressure** (обратное давление) — механизм, который не даёт буферу расти бесконечно: буфер ограничивают и решают, что делать при переполнении. Файл `Ex01_Backpressure.cs` использует ограниченный канал .NET:

```csharp
// Example: a bounded channel: wait (backpressure) or drop when the consumer is slow.
// Module: system-design/08-messaging-and-events (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Backpressure"
using System.Threading.Channels;

namespace Messaging.Examples;

public static class Backpressure
{
    public static Channel<int> Create(int capacity, BoundedChannelFullMode mode) =>
        Channel.CreateBounded<int>(new BoundedChannelOptions(capacity) { FullMode = mode });

    // Writes 1..count without a consumer and reports what was kept.
    public static (int Accepted, int[] Buffered) Overflow(BoundedChannelFullMode mode, int capacity, int count)
    {
        Channel<int> channel = Create(capacity, mode);
        int accepted = Enumerable.Range(1, count).Count(i => channel.Writer.TryWrite(i));

        var buffered = new List<int>();
        while (channel.Reader.TryRead(out int item)) buffered.Add(item);
        return (accepted, [.. buffered]);
    }
}
```

Продолжение `Program.cs`:

```csharp
// 3. A bounded buffer: what to do when the consumer is slow.
foreach (var mode in new[] { BoundedChannelFullMode.Wait, BoundedChannelFullMode.DropOldest, BoundedChannelFullMode.DropWrite })
{
    var (accepted, buffered) = Backpressure.Overflow(mode, capacity: 3, count: 5);
    Console.WriteLine($"{mode,-10} accepted {accepted}, buffered [{string.Join(",", buffered)}]");
}
```

```text
Wait       accepted 3, buffered [1,2,3]
DropOldest accepted 5, buffered [3,4,5]
DropWrite  accepted 5, buffered [1,2,3]
```

Разбор: в буфер на три места пишут пять сообщений без потребителя.

- `Wait`: при переполнении писатель ждёт (в примере используется неблокирующая попытка записи, поэтому принято 3 и два сообщения не вошли): производитель притормаживается, пока потребитель не освободит место. Это настоящее «давление назад»: нагрузка не теряется, а замедляется.
- `DropOldest`: приняты все пять, но в буфере остались три самых свежих (3, 4, 5): старые вытеснены. Подходит для данных, где важно последнее (положение курьера на карте).
- `DropWrite`: запись «успешна» все пять раз, но в буфере остались первые три, а новые тихо отброшены. Подходит, когда новые данные менее важны или их можно перезапросить.

Выбор зависит от данных: платёж нельзя потерять (ждать или отказывать вызывающему), позицию курьера можно (достаточно свежей).

## Ядовитые сообщения и dead-letter queue

Сообщение, которое всегда вызывает ошибку (битый формат, несуществующий заказ), называют **ядовитым**. Если его доставлять бесконечно, потребитель застрянет. Решение — ограничить число попыток и отправлять сообщение в **dead-letter queue** (очередь «недоставленных», DLQ) для разбора человеком. Файл `Ex04_DeadLetter.cs`:

```csharp
// Example: bounded redelivery and a dead-letter queue for poison messages.
// Module: system-design/08-messaging-and-events (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~DeadLetter"
namespace Messaging.Examples;

public sealed class WorkQueue(int maxAttempts)
{
    private readonly Queue<(string Body, int Attempt)> _queue = new();

    public List<string> DeadLetters { get; } = [];
    public List<string> Done { get; } = [];

    public void Publish(string body) => _queue.Enqueue((body, 1));

    public void Drain(Action<string> handle)
    {
        while (_queue.TryDequeue(out var item))
        {
            try
            {
                handle(item.Body);
                Done.Add(item.Body);
            }
            catch (Exception)
            {
                // Requeue at the tail so a failing message does not block the others.
                if (item.Attempt < maxAttempts) _queue.Enqueue((item.Body, item.Attempt + 1));
                else DeadLetters.Add(item.Body);
            }
        }
    }
}
```

Конец `Program.cs`:

```csharp
// 4. A poison message goes to the dead-letter queue after three attempts.
var work = new WorkQueue(maxAttempts: 3);
foreach (var body in new[] { "ok-1", "poison", "ok-2" }) work.Publish(body);
int attempts = 0;
work.Drain(body =>
{
    if (body == "poison") { attempts++; throw new InvalidOperationException("cannot parse"); }
});
Console.WriteLine($"done: [{string.Join(",", work.Done)}], dead letters: [{string.Join(",", work.DeadLetters)}], poison attempts: {attempts}");
```

```text
done: [ok-1,ok-2], dead letters: [poison], poison attempts: 3
```

Разбор: хорошие сообщения обработаны, ядовитое пробовали три раза и отложили в DLQ, не блокируя остальные (возвращённое в хвост очереди, оно не мешает идущим за ним). Мониторинг DLQ обязателен: растущая очередь недоставленных — сигнал проблемы, а ручной разбор потом либо исправляет сообщение и возвращает его, либо отбрасывает.

## Когда использовать

| Ситуация | Подходит ли |
|---|---|
| Операцию можно сделать позже (письмо, пересчёт, индексация) | да: ответ пользователю не ждёт |
| Одно событие нужно нескольким независимым сервисам | да: журнал или публикация-подписка |
| Нужен мгновенный ответ с результатом (проверка пароля) | нет: синхронный вызов |
| Нужно сгладить пики нагрузки | да: очередь принимает всплеск, потребители разгребают |
| Строгая согласованность между сервисами «сразу» | осторожно: сообщения дают согласованность в конечном счёте |

| Критерий | Очередь (RabbitMQ) | Журнал (Kafka) | Прямой вызов |
|---|---|---|---|
| Повторное чтение | нет | да | — |
| Порядок | в пределах очереди | в пределах партиции | как вызвали |
| Развязка по времени | да | да | нет |
| Сложность | средняя | выше | низкая |
| Задержка | низкая | низкая–средняя | самая низкая |

Фоновые задачи внутри одного приложения на .NET — [рецепт](../../../csharp/recipes/background-jobs/overview.ru.md); отдельный брокер нужен, когда сообщения идут между сервисами или должны пережить перезапуск.

## Попробуйте сами

<details>
<summary>1. Поменяйте <code>crashOn</code> на <code>"m3"</code> в варианте «подтверждение после обработки». Какой будет баланс?</summary>

Упавшее на последнем сообщении 30 будет доставлено повторно: сообщения 10 и 20 учтены один раз, а 30 — дважды, итого 10 + 20 + 30 + 30 = 90. С `ApplyOnce` баланс 60. Повтор возможен для любого сообщения, на котором упали.

</details>

<details>
<summary>2. Что произойдёт с <code>poison</code>, если поднять <code>maxAttempts</code> до 100?</summary>

Сообщение будет пробоваться до ста раз, прежде чем попадёт в DLQ, и всё это время расходовать ресурсы потребителя и задерживать повторы других сообщений. Число попыток выбирают небольшим, а между попытками делают паузу (повтор с задержкой — [модуль 09](../09-reliability-patterns/basics.ru.md)).

</details>

<details>
<summary>3. Группа <code>search</code> внезапно упала на сутки. Что произойдёт в журнале и в очереди?</summary>

В журнале события остаются (до окончания срока хранения), и после возвращения группа прочитает всё с места, где остановилась; важно, чтобы срок хранения был больше возможного простоя. В очереди сообщения копятся в её очереди, и растущая длина — сигнал для мониторинга и повод применить backpressure.

</details>

## Типичные ошибки новичков

- ❌ Подтверждать сообщение до обработки → ✅ после обработки, с идемпотентным потребителем.
- ❌ Считать, что сообщение придёт ровно один раз → ✅ быть готовым к повтору.
- ❌ Класть в сообщение объект на десятки мегабайт → ✅ класть ссылку на файл в объектном хранилище.
- ❌ Называть событие приказом (`SendEmail`) → ✅ прошедшее время (`OrderPaid`).
- ❌ Оставить буфер без ограничения → ✅ ограничить размер и решить, что делать при переполнении.
- ❌ Не мониторить DLQ → ✅ недоставленные сообщения должны вызывать тревогу.

## Итоги

- Сообщения развязывают сервисы по времени: отправитель не ждёт получателей; команда адресована одному владельцу, событие — любому числу подписчиков.
- Очередь удаляет сообщение после обработки, журнал хранит его и позволяет читать повторно у каждой группы со своей позицией.
- Подтверждение до обработки теряет сообщения, после — приводит к повторам; ровно один эффект даёт повтор плюс идемпотентный потребитель.
- Backpressure ограничивает буфер: ждать, вытеснять старое или отбрасывать новое — по смыслу данных.
- Ядовитые сообщения после нескольких попыток уходят в DLQ, не блокируя остальные.

**Дальше:** сообщения решают развязку, но между сервисами остаются синхронные вызовы, которые зависают и падают. Как их сделать надёжными — в [модуле 09 · Паттерны надёжности](../09-reliability-patterns/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — семантики доставки, порядок, backpressure, dead letter
- До этого: [07 · Согласованность и CAP](../07-consistency-and-cap/basics.ru.md)
- Следующий модуль: [09 · Паттерны надёжности](../09-reliability-patterns/basics.ru.md)
- Аналог: [RabbitMQ](../../../rabbitmq/modules/01-messaging-basics/overview.ru.md), [Kafka](../../../kafka/modules/01-kafka-basics/overview.ru.md), [Фоновые задачи в .NET](../../../csharp/recipes/background-jobs/overview.ru.md)

## Источники

- [RabbitMQ: подтверждения](https://www.rabbitmq.com/docs/confirms)
- [Паттерн Competing Consumers](https://learn.microsoft.com/azure/architecture/patterns/competing-consumers)

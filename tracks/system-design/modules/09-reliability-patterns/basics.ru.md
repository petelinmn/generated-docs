---
title: "Паттерны надёжности: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 09-reliability-patterns
part: 2
tags: [reliability, timeout, retry, circuit-breaker, bulkhead, rate-limiting, load-shedding, polly]
versions: ".NET 11, C# 15; Polly.Core 8.9.1; System.Threading.RateLimiting 11.0.0 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Паттерны надёжности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Сообщения и события](../08-messaging-and-events/basics.ru.md), async/await, `CancellationToken` · **Время:** ~2 ч

## О чём этот модуль

Сообщения из [модуля 08](../08-messaging-and-events/basics.ru.md) снимают часть синхронных вызовов, но многие остаются: сервис заказов обращается к сервису цен, тот — к базе. Что будет, если одна зависимость не отказала совсем, а просто **замедлилась**? Вызывающие ждут и копят потоки, соединения и память; вскоре перестаёт отвечать уже вся система, хотя сломалась одна деталь. Это **каскадный отказ**, и он опаснее полного падения, потому что выглядит как «всё работает, только медленно».

Модуль отвечает на вопросы:

1. **Как ограничить ожидание и повторить временный сбой**: таймауты, повторы, backoff и jitter.
2. **Как перестать бить по упавшей зависимости**: circuit breaker.
3. **Как защитить себя от перегрузки**: ограничение частоты, bulkhead и сброс нагрузки.

После модуля можно настроить таймаут и повторы для вызова, объяснить, какие ошибки повторять нельзя, и посчитать, как повторы на нескольких уровнях умножаются в лавину. Следующий шаг — [распределённые транзакции](../10-distributed-transactions/basics.ru.md): как довести до конца операцию, которая затрагивает несколько сервисов.

## Каскадный отказ и защитные механизмы

Аналогия: электрощиток. Перегруженная розетка не должна сжечь весь дом: автомат отключает цепь, а остальные продолжают работать. Паттерны надёжности — такие же «автоматы» для вызовов между сервисами.

```mermaid
flowchart LR
    C[Вызывающий] --> T[Таймаут]
    T --> R[Повтор с backoff]
    R --> B[Circuit breaker]
    B --> BH[Bulkhead]
    BH --> D[(Зависимость)]
```

| Паттерн | От чего защищает |
|---|---|
| Таймаут | от бесконечного ожидания |
| Повтор (retry) | от временного сбоя |
| Circuit breaker | от бесполезных вызовов к упавшей зависимости |
| Ограничение частоты (rate limiting) | от перегрузки слишком частыми запросами |
| Bulkhead («переборка») | от того, что одна медленная зависимость займёт все ресурсы |
| Сброс нагрузки (load shedding) | от потери всего сервиса при пике: лучше обслужить часть |

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект и подключите библиотеки: **Polly** — стандартная библиотека устойчивости для .NET, а `System.Threading.RateLimiting` входит в платформу и реализует ограничители.

```bash
dotnet new console -o reliability
cd reliability
dotnet add package Polly.Core --version 8.9.1
dotnet add package System.Threading.RateLimiting
```

Файлы `Ex01_Pipelines.cs`, `Ex02_Limits.cs` и `Ex03_Amplification.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям; в примерах используются реальные короткие задержки, и последний опыт с breaker занимает около пяти секунд. Подробнее о библиотеке — [Polly](../../../csharp/libraries/polly/overview.ru.md).

## Таймауты

Без таймаута ожидание может длиться бесконечно: зависший сервис держит поток и соединение вызывающего, пока не кончатся ресурсы. Таймаут обрывает ожидание через `CancellationToken`: код вызова обязан принимать токен и уважать отмену, иначе таймаут не сработает по существу.

Файл `Ex01_Pipelines.cs` собирает три **конвейера устойчивости** Polly — последовательности стратегий, оборачивающих вызов:

```csharp
// Example: Polly pipelines: retry, timeout and circuit breaker.
// Module: system-design/09-reliability-patterns (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Pipeline"
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace Reliability.Examples;

// A failure that is worth repeating. Everything else is a bug or a permanent error.
public sealed class TransientException : Exception;

public static class Pipelines
{
    public static ResiliencePipeline Retry(int maxRetries, TimeSpan delay, TimeProvider clock) =>
        new ResiliencePipelineBuilder { TimeProvider = clock }
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<TransientException>(),
                MaxRetryAttempts = maxRetries, // retries, not counting the first call
                Delay = delay,
                BackoffType = DelayBackoffType.Exponential,
            })
            .Build();

    public static ResiliencePipeline Timeout(TimeSpan timeout, TimeProvider clock) =>
        new ResiliencePipelineBuilder { TimeProvider = clock }
            .AddTimeout(new TimeoutStrategyOptions { Timeout = timeout })
            .Build();

    public static ResiliencePipeline Breaker(TimeProvider clock) =>
        new ResiliencePipelineBuilder { TimeProvider = clock }
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<TransientException>(),
                FailureRatio = 0.5,
                MinimumThroughput = 4, // do not judge by one or two calls
                SamplingDuration = TimeSpan.FromSeconds(10),
                BreakDuration = TimeSpan.FromSeconds(5),
            })
            .Build();
}
```

Начало `Program.cs` (опыт с таймаутом, 200 мс):

```csharp
using System.Diagnostics;
using Polly.CircuitBreaker;
using Polly.Timeout;
using Reliability.Examples;

var ct = CancellationToken.None;
var sw = new Stopwatch();
int calls = 0;

// 1. Timeout: a call that never finishes is cancelled after 200 ms.
var timeout = Pipelines.Timeout(TimeSpan.FromMilliseconds(200), TimeProvider.System);
sw.Restart();
try { await timeout.ExecuteAsync(async token => await Task.Delay(Timeout.InfiniteTimeSpan, token), ct); }
catch (TimeoutRejectedException) { Console.WriteLine($"timeout: TimeoutRejectedException, took at least 200 ms: {sw.ElapsedMilliseconds >= 200}"); }
```

```text
timeout: TimeoutRejectedException, took at least 200 ms: True
```

Вызов `Task.Delay(Timeout.InfiniteTimeSpan, token)` не завершился бы никогда; через 200 мс Polly отменил токен и бросил `TimeoutRejectedException`. Вызывающий получил быструю ошибку вместо вечного ожидания и может ответить пользователю или попробовать запасной вариант.

## Повторы

Многие сбои временные: оборвалось соединение, сервис перезапускается. Повтор часто решает проблему. Стратегия повтора в `Pipelines.Retry` перехватывает только `TransientException` (временную ошибку); `MaxRetryAttempts = 3` означает три **повтора** — то есть четыре вызова всего; задержка растёт по экспоненте (`DelayBackoffType.Exponential`): 100 мс, потом 200 мс. Дополните `Program.cs`:

```csharp
// 2. Retry: a flaky call fails twice and succeeds on the third attempt.
var retry = Pipelines.Retry(maxRetries: 3, delay: TimeSpan.FromMilliseconds(100), TimeProvider.System);
sw.Restart();
string result = await retry.ExecuteAsync(_ =>
{
    calls++;
    if (calls < 3) throw new TransientException();
    return ValueTask.FromResult("ok");
}, ct);
Console.WriteLine($"flaky call: {result} after {calls} calls, waited at least 300 ms: {sw.ElapsedMilliseconds >= 300}");

// 3. All retries exhausted: 1 call + 3 retries. A non-transient error is not retried at all.
calls = 0;
try { await retry.ExecuteAsync(_ => { calls++; throw new TransientException(); }, ct); }
catch (TransientException) { Console.WriteLine($"always failing: {calls} calls, then the exception"); }
calls = 0;
try { await retry.ExecuteAsync(_ => { calls++; throw new ArgumentException(); }, ct); }
catch (ArgumentException) { Console.WriteLine($"non-transient:   {calls} call"); }
```

```text
flaky call: ok after 3 calls, waited at least 300 ms: True
always failing: 4 calls, then the exception
non-transient:   1 call
```

Разбор:

- Нестабильный вызов провалился дважды и удался на третьей попытке; пауза составила 100 + 200 = 300 мс: вызывающий получил результат, не заметив сбоя.
- Постоянно падающий вызов выполнен четыре раза (один обычный и три повтора), после чего исключение дошло до вызывающего.
- `ArgumentException` не перечислено в `ShouldHandle`, поэтому повторов нет: ошибка программиста или данных от повтора не исчезнет.

| Повторять | Не повторять |
|---|---|
| обрыв соединения, таймаут | ошибка проверки данных |
| ответы 408, 429, 5xx | большинство других 4xx |
| идемпотентные операции | POST без ключа идемпотентности ([модуль 05](../05-api-design/basics.ru.md)) |

Повторять можно только операции, безопасные при повторе: повтор неидемпотентного POST способен создать второй заказ. Задержку делают растущей, чтобы дать зависимости восстановиться, и добавляют **jitter** — случайный разброс (в Polly — параметр `UseJitter` стратегии повтора), чтобы тысячи клиентов не повторили запрос в один и тот же момент и не уронили сервис снова.

## Circuit breaker

Если зависимость лежит, повторы только добавляют ей нагрузки. **Circuit breaker** («предохранитель») следит за долей ошибок и при превышении порога **размыкает цепь**: вызовы сразу отклоняются, не доходя до зависимости; через некоторое время он пропускает пробный вызов и, если тот удался, замыкает цепь обратно.

```mermaid
stateDiagram-v2
    [*] --> Closed
    Closed --> Open: доля ошибок выше порога
    Open --> HalfOpen: прошло BreakDuration
    HalfOpen --> Closed: пробный вызов удался
    HalfOpen --> Open: пробный вызов провалился
```

В `Pipelines.Breaker` порог — 50% ошибок при минимум 4 вызовах за 10 секунд, пауза — 5 секунд. Продолжение `Program.cs`:

```csharp
// 4. Circuit breaker: after repeated failures calls are rejected without touching the dependency.
var breaker = Pipelines.Breaker(TimeProvider.System);
int dependencyCalls = 0;
for (int i = 0; i < 4; i++)
{
    try { await breaker.ExecuteAsync(_ => { dependencyCalls++; throw new TransientException(); }, ct); }
    catch (TransientException) { }
}
try { await breaker.ExecuteAsync(_ => { dependencyCalls++; throw new TransientException(); }, ct); }
catch (BrokenCircuitException) { Console.WriteLine($"breaker open: call rejected, dependency was called {dependencyCalls} times"); }
await Task.Delay(TimeSpan.FromSeconds(5.2));
await breaker.ExecuteAsync(_ => ValueTask.CompletedTask, ct); // half-open: one probe call
Console.WriteLine("after 5 s the probe call succeeded: the circuit is closed again");
```

```text
breaker open: call rejected, dependency was called 4 times
after 5 s the probe call succeeded: the circuit is closed again
```

Разбор: четыре подряд упавших вызова разомкнули цепь; пятый вызов отклонён исключением `BrokenCircuitException`, а счётчик `dependencyCalls` остался равен 4: зависимость не была затронута. Через 5 секунд пробный вызов прошёл и цепь замкнулась. Так зависимость получает время на восстановление, а вызывающий — быстрый отказ вместо ожидания.

## Ограничение частоты, bulkhead и сброс нагрузки

Файл `Ex02_Limits.cs` использует ограничители из `System.Threading.RateLimiting`:

```csharp
// Example: rate limiting, bulkhead and load shedding with System.Threading.RateLimiting.
// Module: system-design/09-reliability-patterns (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Limits"
using System.Threading.RateLimiting;

namespace Reliability.Examples;

public static class Limits
{
    // Manual replenishment keeps the example independent of the wall clock.
    public static TokenBucketRateLimiter TokenBucket(int burst, int perPeriod) => new(new TokenBucketRateLimiterOptions
    {
        TokenLimit = burst,
        TokensPerPeriod = perPeriod,
        ReplenishmentPeriod = TimeSpan.FromMilliseconds(1),
        QueueLimit = 0, // reject at once instead of queueing
        AutoReplenishment = false,
    });

    // A bulkhead: one slow dependency can occupy only its own slots.
    public static ConcurrencyLimiter Bulkhead(int slots) =>
        new(new ConcurrencyLimiterOptions { PermitLimit = slots, QueueLimit = 0 });

    public static async Task<(bool Accepted, T? Result)> RunOrShedAsync<T>(RateLimiter limiter, Func<Task<T>> action)
    {
        using RateLimitLease lease = limiter.AttemptAcquire();
        if (!lease.IsAcquired) return (false, default);

        return (true, await action()); // disposing the lease returns the slot
    }
}
```

- **Token bucket** («ведро токенов») допускает всплеск до `burst` запросов, а дальше пропускает с постоянной скоростью: токены пополняются со временем. Так ограничивают частоту обращений клиента к API.
- **Bulkhead** ограничивает число одновременных вызовов к одной зависимости: если она «зависла», она займёт только свои слоты, а не все потоки приложения.
- `RunOrShedAsync` — **сброс нагрузки**: если слота нет, запрос сразу отклоняется, а не встаёт в бесконечную очередь. Лучше быстро ответить «занято» части клиентов, чем медленно отвечать всем.

Продолжение `Program.cs`:

```csharp
// 5. Rate limiting: a burst of 3, then rejections until tokens are replenished.
using var bucket = Limits.TokenBucket(burst: 3, perPeriod: 1);
int accepted = Enumerable.Range(0, 10).Count(_ => bucket.AttemptAcquire().IsAcquired);
Console.WriteLine($"token bucket: {accepted} of 10 accepted");
bucket.TryReplenish();
Console.WriteLine($"after one replenishment: next request accepted = {bucket.AttemptAcquire().IsAcquired}");

// 6. Bulkhead: two slots; the third concurrent call is shed.
using var bulkhead = Limits.Bulkhead(slots: 2);
var gate = new TaskCompletionSource<int>();
var first = Limits.RunOrShedAsync(bulkhead, () => gate.Task);
var second = Limits.RunOrShedAsync(bulkhead, () => gate.Task);
var third = await Limits.RunOrShedAsync(bulkhead, () => Task.FromResult(3));
Console.WriteLine($"bulkhead: third call accepted = {third.Accepted}");
gate.SetResult(1);
await Task.WhenAll(first, second);
Console.WriteLine($"after the slots are released: accepted = {(await Limits.RunOrShedAsync(bulkhead, () => Task.FromResult(4))).Accepted}");
```

```text
token bucket: 3 of 10 accepted
after one replenishment: next request accepted = True
bulkhead: third call accepted = False
after the slots are released: accepted = True
```

Разбор:

- Десять запросов подряд: три прошли (всплеск), семь отклонены. После пополнения на один токен следующий запрос снова проходит. В примере пополнение ручное, чтобы вывод не зависел от часов.
- У bulkhead два слота, оба заняты зависшими вызовами (`gate` не завершён): третий вызов отклонён мгновенно. Когда вызовы завершились, слоты освободились, и новый запрос принят.

## Повторы умножаются

Повторы на нескольких уровнях перемножаются, и это частая причина катастроф. Допустим, три уровня сервисов вызывают друг друга, и на каждом по четыре попытки (как в стратегии `Pipelines.Retry`: один вызов и три повтора). Если нижний сервис недоступен, один пользовательский запрос порождает до 4 × 4 × 4 вызовов. Последний опыт `Program.cs`:

```csharp
// 7. Retries at several layers multiply.
Console.WriteLine($"4 attempts per layer, 3 layers: {Amplification.CallsAtTheBottom(4, 3)} calls to the dependency per user request");
```

Метод — файл `Ex03_Amplification.cs`:

```csharp
// Example: retries at several layers multiply.
// Module: system-design/09-reliability-patterns (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Amplification"
namespace Reliability.Examples;

public static class Amplification
{
    // Calls that reach the failing dependency for one user request.
    public static int CallsAtTheBottom(int attemptsPerLayer, int layers) =>
        Enumerable.Repeat(attemptsPerLayer, layers).Aggregate(1, (total, n) => total * n);
}
```

```text
4 attempts per layer, 3 layers: 64 calls to the dependency per user request
```

64 вызова вместо одного: зависимость, которой и так плохо, получает в 64 раза больше нагрузки и не может подняться. Поэтому повторы делают на одном уровне (обычно ближайшем к зависимости), ограничивают их общее число и сочетают с circuit breaker. Подробнее — в [продвинутой теории](advanced.ru.md).

## Когда использовать

| Ситуация | Что применить |
|---|---|
| Любой сетевой вызов | таймаут всегда |
| Редкие временные сбои (сеть, перезапуск) | повтор с backoff и jitter, только для идемпотентных операций |
| Зависимость регулярно падает | circuit breaker вместе с таймаутом |
| Один медленный сервис может занять все потоки | bulkhead |
| Публичный API, клиенты могут слать много | rate limiting |
| Пик превышает мощность | load shedding: отказ части запросов вместо падения всего |

| Подход | Плюсы | Минусы |
|---|---|---|
| Polly в коде | гибкая настройка, понятна разработчику | нужно настраивать в каждом сервисе |
| `Microsoft.Extensions.Http.Resilience` (на основе Polly) | готовые стандартные настройки для `HttpClient` | менее гибко |
| Service mesh (Istio, Envoy) | одинаково для всех сервисов без правок кода | дополнительная инфраструктура ([Kubernetes](../../../kubernetes/overview.ru.md)) |
| Очередь сообщений вместо вызова | развязка по времени ([модуль 08](../08-messaging-and-events/basics.ru.md)) | задержка, согласованность в конечном счёте |

## Попробуйте сами

<details>
<summary>1. Что произойдёт, если убрать таймаут и вызвать зависимость, которая зависла навсегда, из 100 параллельных запросов?</summary>

Каждый запрос займёт поток (или задачу) и соединение навсегда; через некоторое время ресурсы кончатся, и сервис перестанет отвечать даже на запросы, не связанные с зависимостью. Таймаут ограничивает потери: ресурс освобождается через заданное время.

</details>

<details>
<summary>2. Поставьте <code>MinimumThroughput = 100</code> в breaker. Что изменится в опыте?</summary>

Четыре упавших вызова перестанут размыкать цепь: порог не набран, пятый вызов снова дойдёт до зависимости (`dependencyCalls` станет 5). Минимум вызовов защищает от решения по одному-двум случайным сбоям, но при слишком большом значении breaker размыкается поздно.

</details>

<details>
<summary>3. Почему повторы нужно делать только для идемпотентных операций?</summary>

Если запрос выполнился, но ответ потерялся (таймаут), повтор выполнит его второй раз: два заказа, два списания. Идемпотентность (ключ, проверка по id) делает повтор безопасным ([модуль 05](../05-api-design/basics.ru.md), [модуль 08](../08-messaging-and-events/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Нет таймаута → ✅ задавать для каждого сетевого вызова.
- ❌ Повторять всё подряд → ✅ только временные ошибки и идемпотентные операции.
- ❌ Мгновенные повторы без паузы → ✅ экспоненциальный backoff с jitter.
- ❌ Повторы на каждом уровне цепочки → ✅ на одном уровне, иначе они перемножаются.
- ❌ Игнорировать `CancellationToken` → ✅ передавать токен вызовам вниз по стеку.
- ❌ Очередь без ограничения → ✅ ограничить длину и отклонять лишнее.

## Итоги

- Каскадный отказ начинается с одной медленной зависимости; защита — набор стратегий вокруг вызова.
- Таймаут обрывает ожидание; повтор лечит временные сбои, но только для идемпотентных операций, с backoff и jitter.
- Circuit breaker перестаёт вызывать упавшую зависимость и пробным вызовом проверяет её восстановление.
- Rate limiting, bulkhead и load shedding ограничивают нагрузку и изолируют отказ.
- Повторы на нескольких уровнях умножаются: 4 попытки на 3 уровнях дают 64 вызова.

**Дальше:** теперь отдельные вызовы надёжны, но операция, которая меняет данные сразу в нескольких сервисах, всё равно может застрять посередине. Как довести её до конца или откатить — в [модуле 10 · Распределённые транзакции](../10-distributed-transactions/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — circuit breaker, bulkhead, rate limiting, порядок стратегий
- До этого: [08 · Сообщения и события](../08-messaging-and-events/basics.ru.md)
- Следующий модуль: [10 · Распределённые транзакции](../10-distributed-transactions/basics.ru.md)
- Аналог: [Polly](../../../csharp/libraries/polly/overview.ru.md)

## Источники

- [Polly: retry](https://www.pollydocs.org/strategies/retry.html)
- [Polly: timeout](https://www.pollydocs.org/strategies/timeout.html)
- [Polly: circuit breaker](https://www.pollydocs.org/strategies/circuit-breaker.html)

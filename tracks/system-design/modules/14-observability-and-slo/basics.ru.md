---
title: "Наблюдаемость и SLO: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 14-observability-and-slo
part: 3
tags: [system-design, observability, metrics, tracing, logs, slo, histogram, opentelemetry]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Наблюдаемость и SLO: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Процесс проектирования](../01-design-process/basics.ru.md) (SLI, SLO), [08 · Сообщения и события](../08-messaging-and-events/basics.ru.md), веб-приложения на .NET · **Время:** ~2 ч

## О чём этот модуль

Система, которую строили предыдущие модули, состоит из многих сервисов, очередей и баз данных, а отказы в ней частичны ([модуль 09](../09-reliability-patterns/basics.ru.md)). «Всё тормозит» — не диагноз: нужно знать, какая доля запросов страдает, с какого момента и на каком участке. В [модуле 01](../01-design-process/basics.ru.md#sli-slo-и-sla) цель по качеству была задана как SLO («99,9% запросов успешны»), но не было сказано, откуда берутся цифры для её проверки.

**Наблюдаемость** (observability) — свойство системы, позволяющее по данным, которые она выдаёт наружу, понять, что происходит внутри, в том числе при ранее не встречавшихся проблемах. Модуль отвечает на вопросы:

1. **Какие бывают сигналы** (метрики, трассировки, логи) и на какие вопросы отвечает каждый.
2. **Как собрать метрики и спаны в .NET** и почему без слушателя ничего не собирается.
3. **Как по метрикам получить SLI** и проверить SLO.
4. **Почему перцентили задержки считают по гистограммам**, а не усредняют.

После модуля можно инструментировать сервис счётчиком, гистограммой и спаном, вычислить долю успешных запросов и понять погрешность перцентиля из корзин. Следующий шаг — [безопасность архитектуры](../15-security-architecture/basics.ru.md).

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o observability
cd observability
```

Файлы `Ex01_Instrumentation.cs` и `Ex02_Histogram.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Дополнительные пакеты не нужны: метрики и трассировки входят в `System.Diagnostics`. Сквозной пример — сервис оформления заказов `CheckoutService`.

## Три сигнала

Аналогия: больница. Термометр и анализы пациента — **метрики**: числа, которые легко сравнить и отложить на график («температура 38,5»). История болезни по шагам лечения — **трассировка**: что, когда и в каком отделении сделали с этим пациентом. Записи врача — **логи**: подробный рассказ о конкретном случае. Метрики сообщают, что что-то не так; трассировка показывает, где; лог объясняет, что именно произошло.

| Сигнал | Что это | Отвечает на | Цена растёт с |
|---|---|---|---|
| Метрики | числа во времени (счётчики, распределения) | сколько и как часто, какова доля ошибок | числом комбинаций тегов |
| Трассировки | дерево **спанов** — отрезков работы одного запроса через все сервисы | где прошло время, кто кого вызвал | числом сохранённых спанов |
| Логи | записи о событиях | что именно случилось в этом запросе | объёмом событий |

```mermaid
flowchart LR
    S[Сервис] -->|счётчики, гистограммы| M[(Метрики)]
    S -->|спаны| T[(Трассировки)]
    S -->|записи| L[(Логи)]
    M -->|SLI| SLO{SLO нарушается?}
    SLO -->|да| A[Алерт]
    A --> T
    T --> L
```

Типичный путь расследования идёт слева направо: алерт по метрике (ошибок стало больше), трассировка медленного запроса показывает, какой вызов тормозит, лог этого запроса объясняет почему. Чтобы переходить между сигналами, в логи и спаны добавляют общий `trace_id`.

Спан — единица трассировки: операция с началом, длительностью, статусом и тегами. Спаны одного запроса образуют дерево, а общий идентификатор `trace_id` связывает их, даже если они происходили в разных сервисах (как идентификатор передаётся между сервисами — в [продвинутой теории](advanced.ru.md#распространение-контекста)). Для сбора и отправки данных наружу часто используют стандарт OpenTelemetry, а в .NET инструментирование делается стандартными классами, которые он подхватывает; о сборе и анализе — [трек «Наблюдаемость»](../../../observability/overview.ru.md).

## Метрики и спаны в .NET

Типы метрик в `System.Diagnostics.Metrics`:

| Инструмент | Для чего |
|---|---|
| `Counter` | значение только растёт: число запросов, ошибок |
| `UpDownCounter` | растёт и убывает: число элементов в очереди |
| `Gauge`, `ObservableGauge` | текущее значение: температура, занятая память |
| `Histogram` | распределение значений: длительности запросов |

Метрика описывается именем, единицей и **тегами** — парами «ключ — значение», по которым данные разбиваются на независимые ряды (`outcome=ok` и `outcome=error`). В .NET спан называется `Activity`, а источник спанов — `ActivitySource`. Файл `Ex01_Instrumentation.cs` инструментирует оформление заказа:

```csharp
// Example: metrics and traces with System.Diagnostics.
// Module: system-design/14-observability-and-slo (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Instrumentation"
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Observability.Examples;

public sealed class CheckoutService : IDisposable
{
    private readonly Meter _meter;
    private readonly Counter<long> _orders;
    private readonly Histogram<double> _duration;

    public ActivitySource Source { get; }

    // The name is a parameter only so that parallel tests do not hear each other.
    public CheckoutService(string name = "Shop.Checkout")
    {
        _meter = new Meter(name);
        _orders = _meter.CreateCounter<long>("shop.checkout.orders");
        _duration = _meter.CreateHistogram<double>("shop.checkout.duration", unit: "s");
        Source = new ActivitySource(name);
    }

    public void Place(bool succeed, double seconds)
    {
        // Null when nobody listens, hence the "?." below.
        using Activity? activity = Source.StartActivity("PlaceOrder");

        // Tags take few distinct values: never a user id or an order id.
        var outcome = new KeyValuePair<string, object?>("outcome", succeed ? "ok" : "error");
        _orders.Add(1, outcome);
        _duration.Record(seconds, outcome);

        if (!succeed) activity?.SetStatus(ActivityStatusCode.Error);
    }

    public void Dispose()
    {
        _meter.Dispose();
        Source.Dispose();
    }
}
```

Метод `Place` создаёт спан `PlaceOrder`, увеличивает счётчик заказов и записывает длительность в гистограмму; результат (`ok` или `error`) — тег. Тег принимает мало разных значений: идентификатор пользователя или заказа в тег класть нельзя, иначе число рядов вырастет до миллионов (**кардинальность**, [продвинутая теория](advanced.ru.md#кардинальность)). Имена метрик пишут строчными буквами через точки, а единицу указывают отдельно (`s` для секунд).

Главная особенность в том, что **сам по себе код ничего не собирает**. Метрики и спаны попадают в экспортёр только тогда, когда на них подписан **слушатель**: `MeterListener` для метрик и `ActivityListener` для спанов. В приложении слушателем служит библиотека (например, OpenTelemetry), здесь он написан вручную, чтобы увидеть механику. Если слушателя нет, `StartActivity` возвращает `null`, и нужно писать `activity?.SetStatus(...)`, а метрики ничего не стоят. Начало `Program.cs`:

```csharp
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Observability.Examples;

using var service = new CheckoutService();

// Without a listener nobody collects anything: StartActivity returns null.
Console.WriteLine($"activity without a listener: {service.Source.StartActivity("Probe") is null}");

// 1. Listen to the metrics the way an exporter would.
long good = 0, total = 0;
var durations = new List<double>();
using var meterListener = new MeterListener();
meterListener.InstrumentPublished = (instrument, l) =>
{
    if (instrument.Meter.Name == "Shop.Checkout") l.EnableMeasurementEvents(instrument);
};
meterListener.SetMeasurementEventCallback<long>((instrument, value, tags, _) =>
{
    total += value;
    if (tags[0].Value is "ok") good += value;
});
meterListener.SetMeasurementEventCallback<double>((instrument, value, tags, _) => durations.Add(value));
meterListener.Start();

// 2. Listen to the spans.
var spans = new List<Activity>();
using var activityListener = new ActivityListener
{
    ShouldListenTo = source => source.Name == "Shop.Checkout",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
    ActivityStopped = spans.Add,
};
ActivitySource.AddActivityListener(activityListener);

// 200 requests: 198 succeed quickly, 2 fail.
for (int i = 0; i < 200; i++)
{
    bool ok = i % 70 != 69;
    service.Place(ok, ok ? 0.05 + (i % 10) * 0.01 : 0.9);
}
Console.WriteLine($"orders: {total}, ok: {good}, SLI = {(double)good / total:P1}");
Console.WriteLine($"spans: {spans.Count}, with error status: {spans.Count(s => s.Status == ActivityStatusCode.Error)}");
Console.WriteLine($"span name: {spans[0].OperationName}, trace id length: {spans[0].TraceId.ToString().Length}");
```

```text
activity without a listener: True
orders: 200, ok: 198, SLI = 99.0%
spans: 200, with error status: 2
span name: PlaceOrder, trace id length: 32
```

Разбор. Первая строка показывает: пока слушателя нет, `StartActivity` возвращает `null` (`True`), и ни один спан не создаётся. После подписки слушателей накапливаются данные: счётчик `shop.checkout.orders` увидел 200 заказов, из них 198 с тегом `outcome=ok`. Отношение 198 / 200 — это **SLI** (service level indicator), доля успешных запросов, 99,0%. Если SLO равно 99,9%, цель нарушена: разрешённых ошибок на 200 запросов меньше одной, а их две ([бюджет ошибок, модуль 01](../01-design-process/basics.ru.md#sli-slo-и-sla)). Спанов 200, два из них помечены ошибкой, а `trace_id` — 32 шестнадцатеричных символа, по которым спаны связываются в трассировку.

## Перцентили и гистограммы

Среднее время ответа скрывает редкие медленные запросы: 99 ответов по 50 мс и один по 5 секунд дают среднее около 100 мс, хотя один пользователь из ста ждал пять секунд. Поэтому задержку описывают **перцентилями**: p99 — значение, которое не превышают 99% запросов. Хранить каждое измерение дорого, и метрика-гистограмма хранит лишь число значений в **корзинах** (диапазонах: до 0,1 с, до 0,25 с, …). Перцентиль вычисляется по корзинам, и результат известен лишь с точностью до границы корзины.

Вторая причина использовать гистограммы: корзины разных экземпляров сервиса можно сложить, а готовые перцентили, посчитанные по каждому экземпляру, складывать и усреднять нельзя. Файл `Ex02_Histogram.cs` показывает обе идеи:

```csharp
// Example: percentiles from histogram buckets are estimates, but buckets can be merged.
// Module: system-design/14-observability-and-slo (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Histogram"
namespace Observability.Examples;

public sealed class Histogram(params double[] upperBounds)
{
    private readonly long[] _counts = new long[upperBounds.Length + 1]; // the last bucket is "larger than all"

    public void Record(double value)
    {
        int i = 0;
        while (i < upperBounds.Length && value > upperBounds[i]) i++;
        _counts[i]++;
    }

    public void Merge(Histogram other)
    {
        for (int i = 0; i < _counts.Length; i++) _counts[i] += other._counts[i];
    }

    // The upper bound of the bucket that holds the requested rank.
    public double QuantileUpperBound(double q)
    {
        long rank = (long)Math.Ceiling(q * _counts.Sum()), seen = 0;
        for (int i = 0; i < upperBounds.Length; i++)
        {
            seen += _counts[i];
            if (seen >= rank) return upperBounds[i];
        }
        return double.PositiveInfinity;
    }
}
```

`Record` относит значение к первой корзине, верхняя граница которой не меньше значения; последняя корзина собирает всё, что больше всех границ. `QuantileUpperBound` возвращает верхнюю границу корзины, в которой находится нужный по порядку запрос. Конец `Program.cs`:

```csharp
// 3. Percentiles from histogram buckets.
var histogram = new Histogram(0.1, 0.25, 0.5, 1, 2.5);
foreach (double d in durations) histogram.Record(d);
Console.WriteLine($"p50 <= {histogram.QuantileUpperBound(0.50)} s, p95 <= {histogram.QuantileUpperBound(0.95)} s, p99 <= {histogram.QuantileUpperBound(0.99)} s");

// buckets of two instances merge; percentiles do not
var second = new Histogram(0.1, 0.25, 0.5, 1, 2.5);
for (int i = 0; i < 100; i++) second.Record(2.0);
histogram.Merge(second);
Console.WriteLine($"after merging a slow instance: p50 <= {histogram.QuantileUpperBound(0.50)} s, p99 <= {histogram.QuantileUpperBound(0.99)} s");
```

```text
p50 <= 0.1 s, p95 <= 0.25 s, p99 <= 0.25 s
after merging a slow instance: p50 <= 0.25 s, p99 <= 2.5 s
```

Разбор. Первая строка читается так: половина запросов уложилась в 0,1 с, 95% и 99% — в 0,25 с. Точное значение не известно: p95 может быть и 0,14, и 0,25, потому что гистограмма знает только корзину. Два запроса по 0,9 с (1%) не попали в p99: для 200 измерений это 198-й по порядку, и он ещё в быстрой корзине. Медленные запросы видны только на более высоких перцентилях или по доле ошибок. Вторая строка: после добавления корзин другого экземпляра с 100 медленными ответами p99 стал 2,5 с, а p50 сдвинулся к 0,25 с. Корзины сложились точно, а среднее двух готовых p99 дало бы бессмысленное число. Границы корзин стоит расставлять вокруг порога SLO ([продвинутая теория](advanced.ru.md#гистограммы)), иначе доля «быстрых» запросов определится грубо.

## Когда использовать

| Ситуация | Что взять |
|---|---|
| Следить за здоровьем сервиса, строить алерты и SLO | метрики: частота, ошибки, длительность |
| Понять, на каком участке цепочки вызовов теряется время | трассировка |
| Разобрать конкретный сбой, узнать детали | логи, связанные с трассировкой по `trace_id` |
| Расследовать неожиданную проблему без заранее заготовленных графиков | все три сигнала вместе |
| Нужна точная стоимость каждого запроса | спаны или логи, а не метрики с высокой кардинальностью |
| Мало трафика, один сервис | достаточно логов и пары метрик, не нужна полная трассировка |

| Критерий | Метрики | Трассировки | Логи |
|---|---|---|---|
| Объём данных | малый, не зависит от трафика | велик, часто выборка | велик |
| Детальность | агрегат | один запрос | одно событие |
| Алерты | основной инструмент | редко | возможно, но дорого |
| Поиск причины | указывает на проблему | показывает участок | объясняет |
| Влияние тегов | рост числа рядов | рост размера спанов | рост размера записи |

Мониторинг без наблюдаемости отвечает только на заранее заданные вопросы («занят ли процессор»), наблюдаемость позволяет задавать новые. Подробно про Prometheus, Grafana, OpenTelemetry — [трек «Наблюдаемость»](../../../observability/overview.ru.md), про инструментирование в .NET — [Наблюдаемость в C#](../../../csharp/modules/22-observability/overview.ru.md); о SLO в практике — [модуль SLO](../../../observability/modules/10-slo/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что изменится, если убрать подписку <code>ActivitySource.AddActivityListener</code>?</summary>

Список `spans` останется пустым, а `StartActivity` внутри `Place` будет возвращать `null`; метрики при этом продолжат собираться через `MeterListener`. Спаны и метрики подписываются независимо, а проверка `activity?.` в `Place` защищает от `null`.

</details>

<details>
<summary>2. Что будет с рядами метрики, если добавить тег <code>orderId</code>?</summary>

Каждое значение даст отдельный временной ряд: при миллионе заказов в сутки получится миллион рядов, хранилище метрик быстро перегрузится. Идентификатор заказа кладут в спан или лог, а в метрике оставляют теги с небольшим числом значений (`outcome`, `region`).

</details>

<details>
<summary>3. Почему нельзя усреднить p99 двух экземпляров сервиса?</summary>

Перцентиль не складывается. Если один экземпляр обслужил 10 запросов, а второй 10 000, их p99 имеют разный вес и среднее ничего не значит. Складывают корзины гистограммы, а перцентиль считают по сумме.

</details>

## Типичные ошибки новичков

- ❌ Писать всё в логи и считать их метриками → ✅ метрики собирать отдельно: они дёшевы и годятся для алертов.
- ❌ `activity.SetTag` без проверки на `null` → ✅ `activity?.SetTag`: без слушателя спана нет.
- ❌ Следить только за CPU и памятью → ✅ частота, ошибки и задержка с точки зрения пользователя.
- ❌ Среднее время ответа вместо перцентилей → ✅ p95 и p99 по гистограмме.
- ❌ Идентификатор пользователя или заказа в теге метрики → ✅ идентификатор в спан или лог.
- ❌ Секреты и персональные данные в тегах и логах → ✅ скрывать до записи.

## Итоги

- Три сигнала дополняют друг друга: метрики показывают, что плохо, трассировка — где, лог — что именно произошло; общий `trace_id` связывает их.
- В .NET метрики создают через `Meter` и инструменты, спаны — через `ActivitySource`; данные собираются, только когда есть слушатель.
- SLI вычисляется из метрик (доля успешных запросов) и сравнивается с SLO из [модуля 01](../01-design-process/basics.ru.md#sli-slo-и-sla).
- Теги метрики должны принимать мало значений: иначе взрывается кардинальность.
- Задержку описывают перцентилями по гистограмме; корзины складываются, готовые перцентили нет, а точность ограничена границами корзин.

**Дальше:** сервис, который можно измерять, нужно ещё и защитить. [Безопасность архитектуры](../15-security-architecture/basics.ru.md) рассматривает границы доверия, аутентификацию между сервисами и защиту данных.

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — контекст трассировки, гистограммы, кардинальность, алерты по SLO
- До этого: [13 · Event sourcing и CQRS](../13-event-sourcing-and-cqrs/basics.ru.md)
- Следующий модуль: [15 · Безопасность архитектуры](../15-security-architecture/basics.ru.md)
- Аналог: [Наблюдаемость в C#](../../../csharp/modules/22-observability/overview.ru.md)
- Аналог: [Наблюдаемость (трек)](../../../observability/overview.ru.md)

## Источники

- [.NET: инструментирование метрик](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation)
- [.NET: инструментирование трассировки](https://learn.microsoft.com/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)

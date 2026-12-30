---
title: "Наблюдаемость: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 22-observability
part: 3
tags: [observability, activity-listener, meter-listener, sampling, cardinality, slo, tail-sampling, interview-questions]
versions: ".NET 11, C# 15; OpenTelemetry 1.22.0"
status: verified
updated: 2026-12-30
---

# Наблюдаемость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5–6. Код и тесты](code/)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория. **Время:** ~1 ч.

## Модель «источник — слушатель»

Платформа .NET отделяет **излучение** сигналов от их **сбора**. Код создаёт `ActivitySource` и `Meter` и пишет в них всегда; есть ли кто-то, кому эти данные нужны, решают **слушатели**: `ActivityListener` (трассы), `MeterListener` (метрики), провайдеры `ILogger`. SDK OpenTelemetry — просто сложный слушатель.

- **Нулевая стоимость без слушателя.** Пока слушателя нет, `StartActivity` возвращает `null` (проверено), а `Counter.Add` — почти пустая операция. Поэтому в библиотеках без раздумий добавляют инструментацию.
- **Подписка по имени.** Слушатель выбирает источники по имени (`ShouldListenTo`, `AddSource("Demo.Shop")`, `AddMeter`). Забытый `AddSource` — частая причина «спанов нет».
- **Решение о записи** принимает `Sample` слушателя. Проверено: `None` → `null`; `PropagationData` → активность создана, но данные не собираются (`IsAllDataRequested = False`); `AllData` → `IsAllDataRequested = True`; `AllDataAndRecorded` → ещё и `Recorded = True` (флаг sampled `01` во флагах `traceparent`). Проверено на .NET 11: `Activity.Id` записанной активности заканчивается на `-03`, иначе на `-02`: бит `02` — флаг «случайный trace-id» из W3C Trace Context Level 2, его ставит .NET, потому что генерирует случайные идентификаторы.
- **`Activity.Current`** хранится в `AsyncLocal`, поэтому течёт через `await` и `Task.Run` ([10 · Async/await](../10-async-await/expert.ru.md#контекст-выполнения-executioncontext-и-asynclocalt)); дочерние спаны получают родителя неявно. После `await` в «чужом» потоке (например, через собственный пул) контекст может потеряться.
- **`MeterListener`** получает измерения синхронно в потоке записавшего (проверено: `shop.orders=1 [region:eu]` прилетело внутри `Add`); `ObservableGauge` опрашивается при `RecordObservableInstruments()`. Поэтому обратные вызовы должны быть быстрыми и потокобезопасными.

## Тонкости данных

- **`Tags` и `TagObjects`.** `SetTag("order.id", 42)` кладёт значение типа `Int32` в `TagObjects`, а `Tags` содержит только строковые теги (проверено). Экспортёры используют `TagObjects`.
- **Кардинальность метрик.** Каждая уникальная комбинация значений тегов — отдельный временной ряд; `user_id` порождает миллионы рядов, и бэкенд падает. Большие идентификаторы кладут в **трассы и логи**, а не в теги метрик.
- **Агрегация.** Счётчики и гистограммы на стороне SDK агрегируются за интервал (кумулятивно или дельтой); сырые измерения не хранятся. Для гистограмм важны границы корзин (buckets): подберите под ожидаемые задержки.
- **Exemplars.** Образцы связывают точку метрики с конкретной трассой — переход «выброс на графике → трасса».
- **Baggage** — пары «ключ-значение», путешествующие вместе с контекстом (заголовок `baggage`); расходует трафик и может утечь — не кладите секреты.

## Выборка (sampling)

| Вид | Как работает | Плюсы | Минусы |
|---|---|---|---|
| Head (в начале) | решение при создании корневого спана, наследуется (`ParentBased`) | дёшево, просто | можно пропустить интересные ошибки |
| Tail (в конце) | коллектор видит всю трассу и сохраняет ошибочные/медленные | сохраняет важное | нужен буфер и состояние на коллекторе |
| По доле (`TraceIdRatioBased`) | детерминированно по `TraceId` | одинаково на всех сервисах | не учитывает «важность» |

Решение должно приниматься **согласованно** на всех сервисах — иначе трассы окажутся рваными: родительское решение передаётся флагами в `traceparent`.

## SLI, SLO и алерты

- **SLI** — измеримый показатель качества (доля успешных запросов, p95 задержки); **SLO** — цель по SLI («99,9% успешных за 30 дней»); **бюджет ошибок** — допустимая доля сбоев, которой управляют темпом изменений.
- Алертят по **симптомам, которые видит пользователь** (ошибки, задержка, насыщение), а не по каждой внутренней причине: меньше шума. Методики: RED (rate, errors, duration — для сервисов), USE (utilization, saturation, errors — для ресурсов), «четыре золотых сигнала».
- Алерт должен быть **действенным**: человек знает, что делать; иначе его отключают.

## Диагностика процесса

Помимо OpenTelemetry, в .NET есть низкоуровневые средства: **EventPipe/EventSource** (счётчики и события runtime: GC, пул потоков, аллокации) читаются через `dotnet-counters`/`dotnet-trace`; дампы (`dotnet-dump`) и профилировщики дают картину «внутри процесса» ([19 · Производительность](../19-performance/overview.ru.md)). Метрики OpenTelemetry показывают симптом на уровне сервиса, а профилировщик — причину в коде.

| Команда | Что даёт |
|---|---|
| `dotnet-counters ps` | список .NET-процессов |
| `dotnet-counters collect -p <pid> --counters System.Runtime,Demo.Shop --format csv -o c.csv --duration 00:00:00:04` | метрики runtime и собственный `Meter` в файл |
| `dotnet-counters monitor -p <pid>` | то же в реальном времени (нужна интерактивная консоль) |
| `dotnet-trace collect -p <pid> --duration 00:00:00:03 -o t.nettrace` | события EventPipe и выборки CPU |
| `dotnet-dump collect -p <pid> -o d.dmp` | полный дамп процесса |
| `dotnet-dump analyze d.dmp -c "clrthreads" -c "dumpheap -stat"` | команды SOS по дампу: потоки, статистика кучи |

Проверено инструментами 10.0.750501 на процессе, который в цикле добавляет `shop.orders`: `collect` записал `Demo.Shop,shop.orders ({order} / 1 sec)[region=eu],Rate,65` рядом с примерно тридцатью метриками `System.Runtime` (`dotnet.gc.collections`, `dotnet.thread_pool.queue.length`, `dotnet.process.cpu.time`…) — собственный `Meter` виден без OpenTelemetry; `dotnet-trace` записал `.nettrace` на 866 КБ; `dotnet-dump analyze` показал `ThreadCount: 6` и в `dumpheap -stat -min 1000` лидера `System.Byte[]` (2 416 объектов, 2,49 МБ) — буферы, которые держит цикл. Подробнее об инструментах: [19 · Производительность](../19-performance/advanced.ru.md).

## Новые API

```csharp
// links and exceptions on a span
using (var a = src.StartActivity("Consume", ActivityKind.Consumer, parentContext: default, links: [new ActivityLink(linkCtx)]))
{
    try { throw new InvalidOperationException("boom"); }
    catch (Exception e) { a!.AddException(e); a.SetStatus(ActivityStatusCode.Error, e.Message); }
}

// histogram buckets: advice from the library or a view in the application
var h2 = meter.CreateHistogram<double>("shop.order.duration.advised", "s", null, null,
    new InstrumentAdvice<double> { HistogramBucketBoundaries = [0.01, 0.05, 0.1, 0.5, 1] });
Sdk.CreateMeterProviderBuilder().AddMeter("Demo.Shop")
    .AddView("shop.order.duration", new ExplicitBucketHistogramConfiguration { Boundaries = [10, 50, 100] });

// metrics in DI and in tests
public sealed class Shop(IMeterFactory f)
{
    private readonly Counter<long> _orders = f.Create("Demo.Shop").CreateCounter<long>("shop.orders");
    public void Place(string region) => _orders.Add(1, new KeyValuePair<string, object?>("region", region));
}
var collector = new MetricCollector<long>(sp.GetRequiredService<IMeterFactory>(), "Demo.Shop", "shop.orders");
```

Проверено (OpenTelemetry 1.22.0, `Microsoft.Extensions.Diagnostics.Testing` 10.11.1):

- `AddException` (.NET 9) добавил событие `exception` с тегами `exception.message=boom`, `exception.stacktrace`, `exception.type=System.InvalidOperationException` — по семантическим соглашениям; статус по-прежнему задаётся отдельно;
- `ActivityLink` связывает span с другой трассой, не делая его дочерним (`links 1`, родителя нет), — так связывают потребителя сообщений с производителем при пакетной обработке;
- `InstrumentAdvice` (.NET 9) дал корзины `0.01,0.05,0.1,0.5,1,+inf`, а `AddView` приложения переопределил границы другой гистограммы на `10,50,100,+inf`;
- `IMeterFactory` (.NET 8, `AddMetrics()`) возвращает для одного имени один и тот же `Meter` в пределах контейнера, а `MetricCollector<T>` собрал оба измерения с тегами (`1 region=eu, 1 region=us`) — модульный тест метрик без SDK.

## Справочник

| Что | API / инструмент |
|---|---|
| Спаны | `ActivitySource`, `Activity`, `ActivityKind`, `SetTag`, `AddEvent`, `SetStatus` |
| Метрики | `Meter`, `Counter<T>`, `UpDownCounter<T>`, `Histogram<T>`, `ObservableGauge<T>` |
| Слушатели | `ActivityListener`, `MeterListener` |
| Контекст | W3C `traceparent`, `tracestate`, `baggage` |
| SDK | `OpenTelemetry.*`: `AddSource`, `AddMeter`, экспортёры (OTLP, консоль, in-memory) |
| Здоровье | `AddHealthChecks`, `MapHealthChecks`, `HealthCheckResult` |
| Диагностика | `dotnet-counters`, `dotnet-trace`, `dotnet-dump` |
| Новые API | `Activity.AddException` (.NET 9), `ActivityLink`, `InstrumentAdvice<T>` (.NET 9), `IMeterFactory` (.NET 8), `MetricCollector<T>` |
| Настройка OTLP | `UseOtlpExporter()`, `OTEL_EXPORTER_OTLP_ENDPOINT`, `OTEL_EXPORTER_OTLP_PROTOCOL` (`grpc` / `http/protobuf`), `OTEL_SERVICE_NAME`, `OTEL_RESOURCE_ATTRIBUTES` |

## Подвохи

**1. `StartActivity` возвращает `null`.** Без слушателя или при `None`: пишите `a?.SetTag(...)` (проверено).

**2. Забыли `AddSource`/`AddMeter`.** Данные излучаются, но SDK их не слушает.

**3. `Tags` не показывает нестроковые теги** (проверено) — смотрите `TagObjects`.

**4. Высокая кардинальность тегов** разоряет бэкенд метрик.

**5. Liveness с зависимостями.** Падение БД перезапускает все экземпляры приложения; liveness должен проверять только процесс.

**6. `Degraded` — это 200 по умолчанию** (проверено): оркестратор не убирает экземпляр из балансировки; для 503 меняют `ResultStatusCodes`.

**7. Потеря контекста.** Свой поток/пул без `Activity.Current` рвёт трассу; инструментируйте брокеры и фоновые задачи вручную.

**8. Секреты и PII в тегах/логах** попадают во внешние системы.

**9. Тяжёлые обработчики `MeterListener`/`ObservableGauge`** тормозят приложение, так как выполняются синхронно (проверено: измерение пришло в обработчик в том же потоке, до возврата из `Add`; gauge читается только на `RecordObservableInstruments()`).

**10. Переменные `OTEL_*` действуют на любой процесс.** Когда `OTEL_EXPORTER_OTLP_ENDPOINT` была задана в оболочке, сборщик получил и span'ы самого CLI `dotnet` (`dotnet run`, `parse`, `first-time-use`): задавайте переменные процессу приложения, а не глобально.

**11. In-memory-экспортёр собирает метрики не один раз.** После `ForceFlush` и `Dispose` провайдера в списке оказалось `shop.orders,shop.queue.length,shop.orders,shop.queue.length` (проверено): в тестах берите последнюю точку или считайте уникальные имена.

**12. Записанный `traceparent` заканчивается на `03`, а не `01`** (проверено): парсеры, сравнивающие флаги с `01` точно, ломаются; проверяйте бит `& 1`.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| OpenTelemetry + OTLP | стандарт, любой бэкенд | нужно настроить коллектор и бэкенд |
| Vendor SDK (Application Insights, Datadog) | богатые интеграции «из коробки» | привязка к поставщику |
| Только логи | просто | нет метрик и сквозных трасс |
| Prometheus + Grafana, Jaeger/Tempo, Loki | открытый стек | эксплуатировать самим |
| Профилировщик по требованию | причина в коде | не заменяет мониторинг |

## Чек-лист code review

- Создаются ли `ActivitySource`/`Meter` один раз (статически или через `IMeterFactory`) и названы ли по компоненту; есть ли подписка (`AddSource`/`AddMeter`)?
- Используется ли `StartActivity` с `?.` и `using`, отмечена ли ошибка `SetStatus(Error)` и `AddException`?
- Низкая ли кардинальность у тегов метрик; уходят ли идентификаторы в трассы и логи?
- Используются ли для задержек гистограммы, с единицами в имени/`unit` и подходящими корзинами?
- Пишут ли логи шаблонами (`{OrderId}`), а не интерполяцией, и без секретов и персональных данных?
- Не зависит ли liveness от внешних систем, отображается ли `Degraded` в нужный HTTP-код?
- Передаётся ли контекст через очереди и фоновые задачи вручную там, где этого не делает инструментирование?

## Вопросы с собеседований

<details><summary>1. Что такое наблюдаемость и чем она отличается от мониторинга?</summary>

Мониторинг отвечает на заранее известные вопросы (графики и алерты по известным метрикам); наблюдаемость — способность по логам, метрикам и трассам разобраться в **незапланированных** проблемах.

</details>

<details><summary>2. Три сигнала наблюдаемости и когда какой использовать?</summary>

Метрики — «что-то не так, насколько» (алерты и тренды), трассы — «где потеряно время/где ошибка в цепочке сервисов», логи — «что именно произошло» (детали). Их связывают общими идентификаторами.

</details>

<details><summary>3. Что такое OpenTelemetry?</summary>

Независимый от поставщика стандарт API, SDK и протокола OTLP для логов, метрик и трасс. В .NET источники — часть платформы (`ActivitySource`, `Meter`), SDK подписывается на них и экспортирует.

</details>

<details><summary>4. Как связаны `Activity` и спан OpenTelemetry?</summary>

Это одно и то же: `Activity` — реализация спана в .NET; `ActivitySource` — источник, `ActivityKind` — вид (Server, Client, Internal...).

</details>

<details><summary>5. Как трасса переходит из сервиса в сервис?</summary>

Через заголовок W3C `traceparent` (`00-<trace-id>-<span-id>-<flags>`): клиентская инструментация добавляет его, серверная — читает и создаёт дочерний спан. Проверено: пять спанов в одной трассе при вызове `/outer` → `/inner`.

</details>

<details><summary>6. Что такое кардинальность метрики и почему она важна?</summary>

Число уникальных комбинаций значений тегов; каждая — отдельный ряд. `user_id` как тег даёт миллионы рядов и ломает бэкенд.

</details>

<details><summary>7. Чем отличаются Counter, UpDownCounter, Histogram и ObservableGauge?</summary>

Counter — монотонный счётчик; UpDownCounter растёт и убывает; Histogram — распределение значений (перцентили); ObservableGauge — текущее значение, читаемое по запросу.

</details>

<details><summary>8. Чем liveness отличается от readiness?</summary>

Liveness — процесс жив (без внешних зависимостей; при провале перезапуск), readiness — готов принимать трафик (проверяет зависимости; при провале убирают из балансировки). Проверено: при падении БД `/health/live` — 200, `/health/ready` — 503.

</details>

<details><summary>9. Что такое сэмплирование трасс и какие бывают виды?</summary>

Выбор, какие трассы сохранять: head (решение в начале, `ParentBased`/по доле) и tail (на коллекторе по итогам, сохраняя ошибки и медленные). Решение должно быть согласованным по сервисам.

</details>

<details><summary>10. Что такое SLI, SLO и бюджет ошибок?</summary>

SLI — измеримый показатель, SLO — цель по нему, бюджет ошибок — допустимая доля сбоев; им управляют темпом релизов.

</details>

<details><summary>11. Вопрос с подвохом: `activity.Tags` пуст, хотя вы вызвали `SetTag("order.id", 42)`. Почему?</summary>

`Tags` содержит только строковые теги; число лежит в `TagObjects` (проверено).

</details>

<details><summary>12. Вопрос с подвохом: спаны есть в коде, но экспортёр ничего не получает. Почему?</summary>

Не подписались на источник (`AddSource("Demo.Shop")`) или сэмплер вернул `None` — тогда `StartActivity` даёт `null` (проверено).

</details>

<details><summary>13. Вопрос с подвохом: проверка здоровья вернула `Degraded`, а балансировщик продолжает слать трафик. Почему?</summary>

По умолчанию `Degraded` отвечает HTTP 200 (проверено); для 503 нужно настроить `ResultStatusCodes`.

</details>

<details><summary>14. Как логи связываются с трассами?</summary>

Запись лога внутри активности несёт её `TraceId` и `SpanId`; при экспорте логов через OpenTelemetry (`WithLogging()`) бэкенд связывает их со span'ом. Проверено на сборщике: у записи `Order {OrderId} placed` тот же Trace ID, что у span'а `Checkout`.

</details>

<details><summary>15. Как проверить тестом, что код пишет метрику?</summary>

Создавать счётчики через `IMeterFactory`, а в тесте подписаться `MetricCollector<T>` (или `MeterListener`): он отдаёт измерения с тегами без SDK и экспортёра (проверено: `1 region=eu, 1 region=us`).

</details>

<details><summary>16. Вопрос с подвохом: зачем ссылка (link) span'а, если есть родитель?</summary>

Родитель один, а ссылок может быть много, и они могут вести в другую трассу: потребитель, обрабатывающий пакет сообщений от разных производителей, ссылается на все, оставаясь корнем своей трассы (проверено: `links 1`, родителя нет).

</details>

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Проверка: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [19 · Производительность](../19-performance/overview.ru.md) — профилирование и счётчики runtime.
- [21 · Архитектура приложений](../21-architecture/overview.ru.md) — трассировка между сервисами и Outbox.
- [10 · Async/await](../10-async-await/overview.ru.md) — контекст выполнения.
- [Kubernetes](../../../kubernetes/overview.ru.md) — пробы и мониторинг кластера.

## Источники

- [`ActivityListener`](https://learn.microsoft.com/dotnet/api/system.diagnostics.activitylistener)
- [`MeterListener`](https://learn.microsoft.com/dotnet/api/system.diagnostics.metrics.meterlistener)
- [Семплирование в OpenTelemetry](https://opentelemetry.io/docs/concepts/sampling/)
- [Google SRE Book: SLO](https://sre.google/sre-book/service-level-objectives/)
- [Экспортёр OTLP для .NET: настройка](https://github.com/open-telemetry/opentelemetry-dotnet/blob/main/src/OpenTelemetry.Exporter.OpenTelemetryProtocol/README.md)
- [`dotnet-counters`](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-counters) и [`dotnet-dump`](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-dump)
- [Модульное тестирование метрик (`MetricCollector`)](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation#test-custom-metrics)
- [W3C Trace Context Level 2: флаги](https://www.w3.org/TR/trace-context-2/#trace-flags)

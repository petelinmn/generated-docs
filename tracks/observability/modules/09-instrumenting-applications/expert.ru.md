---
title: "Инструментирование приложений: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-16
---

# Инструментирование приложений: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Стоимость инструментирования

`Counter.Add` без слушателя почти бесплатен. Дорогими становятся вычисление атрибутов и строк — проверяйте `Enabled` у инструмента или `activity?.IsAllDataRequested`.

## Подключение экспорта в ASP.NET Core

```csharp
builder.Services.AddOpenTelemetry()
    .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddMeter("Shop").AddOtlpExporter())
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddSource("Shop").AddOtlpExporter());
```

Нужны пакеты `OpenTelemetry.Extensions.Hosting`, `OpenTelemetry.Instrumentation.AspNetCore` и экспортёр OTLP. Фрагмент не запускался.

## Тестирование телеметрии

В тестах собирайте измерения слушателем или `MetricCollector<T>` из `Microsoft.Extensions.Diagnostics.Testing`.

## Справочник

| .NET | OpenTelemetry |
|---|---|
| `Activity` | span |
| `ActivitySource` | tracer |
| `Meter` | meter |
| `ILogger` | логи |

| Python Prometheus | Поведение |
|---|---|
| `Counter` | растёт, суффикс `_total` |
| `Gauge` | любое значение |
| `Histogram` | `_bucket`, `_sum`, `_count` |

## Подвохи

### Подвох 1. Обращение к `activity` без `?.`

Без слушателя будет `NullReferenceException`.

### Подвох 2. Забыли `AddMeter` или `AddSource`

Метрики создаются, но никуда не уходят.

### Подвох 3. Метка `user_id`

Взрыв числа рядов.

## Чек-лист code review

- [ ] Есть RED для каждого сервиса
- [ ] Бизнес-события измеряются
- [ ] Единицы и имена по правилам
- [ ] Метки ограничены
- [ ] Ошибки отражаются в статусе span
- [ ] Источники подключены в настройке экспорта

## Пример code review 1: Метрики в обработчике

Плохо:

```csharp
public async Task Checkout(Order order)
{
    var meter = new Meter("Shop");
    var counter = meter.CreateCounter<int>("checkout_" + order.Id);
    counter.Add(1, new KeyValuePair<string, object?>("email", order.Email));
    logger.LogInformation($"order {order.Id} by {order.Email}");
}
```

Замечания ревьюера: `Meter` создаётся на каждый вызов; имя метрики содержит идентификатор; email — персональные данные и неограниченная метка; интерполяция ломает структурированный лог.

Лучше (инструменты созданы один раз):

```csharp
_orders.Add(1, new KeyValuePair<string, object?>("status", "paid"));
logger.LogInformation("order {OrderId} paid", order.Id);
```

## Вопросы с собеседований

**1. Чем в .NET представлен span?**

<details><summary>Ответ</summary>

`Activity`.

</details>

**2. Почему `StartActivity` может вернуть `null`?**

<details><summary>Ответ</summary>

Никто не слушает или трасса не выбрана.

</details>

**3. Что такое RED?**

<details><summary>Ответ</summary>

Rate, errors, duration.

</details>

**4. А USE?**

<details><summary>Ответ</summary>

Utilization, saturation, errors.

</details>

**5. Подвох: бакеты гистограммы накопительные?**

<details><summary>Ответ</summary>

Да.

</details>

**6. Где создавать `Meter`?**

<details><summary>Ответ</summary>

Один раз, лучше через `IMeterFactory`.

</details>

**7. Как подключить свои источники к OpenTelemetry?**

<details><summary>Ответ</summary>

`AddMeter` и `AddSource` по имени.

</details>

**8. Какие метки опасны?**

<details><summary>Ответ</summary>

С неограниченным числом значений.

</details>

**9. Что даёт автоинструментирование?**

<details><summary>Ответ</summary>

Транспортные span и метрики без кода.

</details>

**10. Чего оно не даёт?**

<details><summary>Ответ</summary>

Бизнес-смысла.

</details>

## Шпаргалка

```text
.NET: ActivitySource/Activity, Meter; activity?. always
export: AddSource("Name"), AddMeter("Name")
RED for services, USE for resources
units in names; bounded labels
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [.NET: distributed tracing instrumentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
- [.NET: creating metrics](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics-instrumentation)
- [.NET observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
- [Prometheus Python client](https://prometheus.github.io/client_python/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)

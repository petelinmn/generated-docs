---
title: "Упражнения: инструментирование приложений"
lang: ru
track: observability
kind: module
doc: exercises
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
status: draft
updated: 2026-12-16
---

# Упражнения: инструментирование приложений

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Ошибки

Отметьте неудачный span.

<details><summary>Подсказка</summary>

`SetStatus`.

</details>

<details><summary>Решение</summary>

```csharp
activity?.SetStatus(ActivityStatusCode.Error, "card declined");
```

</details>

## 2. Gauge

Отдайте длину очереди в Prometheus.

<details><summary>Подсказка</summary>

`Gauge`.

</details>

<details><summary>Решение</summary>

```python
depth = Gauge("shop_queue_depth", "Jobs waiting", registry=registry)
depth.set(len(queue))
```

</details>

## 3. Фабрика

Создайте `Meter` через DI.

<details><summary>Подсказка</summary>

`IMeterFactory`.

</details>

<details><summary>Решение</summary>

```csharp
public ShopMetrics(IMeterFactory factory)
{
    var meter = factory.Create("Shop");
    Orders = meter.CreateCounter<int>("shop.orders");
}
```

</details>

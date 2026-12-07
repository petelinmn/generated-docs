---
title: "Упражнения: 12 · Наблюдаемость"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 12-observability
part: 2
tags: [observability, azure-monitor, application-insights, kql, opentelemetry]
versions: "Azure Monitor; Application Insights; Azure.Monitor.OpenTelemetry.Exporter 1.10.0; OpenTelemetry 1.21.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 12 · Наблюдаемость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Перцентиль

**Задача:** напишите перцентиль методом ближайшего ранга и посчитайте p90 для 1…20.

**Ожидаемый результат:** `18`.

<details><summary>Подсказка</summary>

Ранг = округление вверх `p·n/100`.

</details>

<details><summary>Решение</summary>

```csharp
var data = Enumerable.Range(1, 20).ToArray();
Console.WriteLine(Percentile(data, 90));

static int Percentile(int[] values, int p)
{
    var sorted = values.Order().ToArray();
    return sorted[(int)Math.Ceiling(p * sorted.Length / 100.0) - 1];
}
```

```text
18
```

</details>

## 2. Кардинальность

**Задача:** сколько временных рядов даст метрика с измерениями: 5 маршрутов, 4 кода, 3 региона — и что будет, если добавить 10 000 пользователей?

**Ожидаемый результат:** `60` и `600000`.

<details><summary>Подсказка</summary>

Значения измерений перемножаются.

</details>

<details><summary>Решение</summary>

```csharp
long Series(params long[] sizes) => sizes.Aggregate(1L, (total, size) => total * size);

Console.WriteLine(Series(5, 4, 3));
Console.WriteLine(Series(5, 4, 3, 10_000));
```

```text
60
600000
```

</details>

## 3. Расход бюджета ошибок

**Задача:** SLO 99,9%, сейчас ошибок 1,44%. Во сколько раз быстрее нормы расходуется бюджет?

**Ожидаемый результат:** `14.4`.

<details><summary>Подсказка</summary>

Делите долю ошибок на допустимую.

</details>

<details><summary>Решение</summary>

```csharp
var allowed = 1m - 0.999m;
Console.WriteLine((0.0144m / allowed).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
```

```text
14.4
```

</details>

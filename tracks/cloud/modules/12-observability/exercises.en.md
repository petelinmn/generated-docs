---
title: "Exercises: 12 · Observability"
lang: en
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

# Exercises: 12 · Observability

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Percentile

**Task:** write a nearest-rank percentile and compute p90 of 1…20.

**Expected result:** `18`.

<details><summary>Hint</summary>

Rank = `p·n/100` rounded up.

</details>

<details><summary>Solution</summary>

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

## 2. Cardinality

**Task:** how many time series does a metric with 5 routes, 4 status codes and 3 regions produce, and what if 10,000 users are added?

**Expected result:** `60` and `600000`.

<details><summary>Hint</summary>

Dimension values multiply.

</details>

<details><summary>Solution</summary>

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

## 3. Error-budget burn

**Task:** the SLO is 99.9% and the current error rate is 1.44%. How many times faster than allowed is the budget burning?

**Expected result:** `14.4`.

<details><summary>Hint</summary>

Divide the error rate by the allowed one.

</details>

<details><summary>Solution</summary>

```csharp
var allowed = 1m - 0.999m;
Console.WriteLine((0.0144m / allowed).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
```

```text
14.4
```

</details>

---
title: "Упражнения: 08 · Serverless"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 08-serverless
part: 2
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-07
---

# Упражнения: 08 · Serverless

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Идемпотентный обработчик

**Задача:** обработайте поток `a b a c b` так, чтобы каждое сообщение сработало один раз.

**Ожидаемый результат:** `a b c`.

<details><summary>Подсказка</summary>

`HashSet.Add`.

</details>

<details><summary>Решение</summary>

```csharp
var seen = new HashSet<string>();
var done = new[] { "a", "b", "a", "c", "b" }.Where(seen.Add);
Console.WriteLine(string.Join(" ", done));
```

```text
a b c
```

</details>

## 2. Fan-out/fan-in

**Задача:** запустите три «activity» параллельно и сложите результаты.

**Ожидаемый результат:** `60`.

<details><summary>Подсказка</summary>

`Task.WhenAll`.

</details>

<details><summary>Решение</summary>

```csharp
static async Task<int> Activity(int value) { await Task.Delay(10); return value * 10; }
var results = await Task.WhenAll(Activity(1), Activity(2), Activity(3));
Console.WriteLine(results.Sum());
```

```text
60
```

</details>

## 3. Асинхронный статус

**Задача:** по номеру операции верните `202` пока она идёт и `200` после завершения.

**Ожидаемый результат:** `202 200 404`.

<details><summary>Подсказка</summary>

Словарь состояний.

</details>

<details><summary>Решение</summary>

```csharp
var operations = new Dictionary<string, bool> { ["op-1"] = false };
var codes = new List<int> { Status("op-1") };
operations["op-1"] = true;
codes.Add(Status("op-1"));
codes.Add(Status("op-2"));
Console.WriteLine(string.Join(" ", codes));

int Status(string id) => operations.TryGetValue(id, out var done) ? (done ? 200 : 202) : 404;
```

```text
202 200 404
```

</details>

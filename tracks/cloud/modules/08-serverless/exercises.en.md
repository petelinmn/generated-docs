---
title: "Exercises: 08 · Serverless"
lang: en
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

# Exercises: 08 · Serverless

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. An idempotent handler

**Task:** process the stream `a b a c b` so each message acts once.

**Expected result:** `a b c`.

<details><summary>Hint</summary>

`HashSet.Add`.

</details>

<details><summary>Solution</summary>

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

**Task:** run three "activities" in parallel and sum the results.

**Expected result:** `60`.

<details><summary>Hint</summary>

`Task.WhenAll`.

</details>

<details><summary>Solution</summary>

```csharp
static async Task<int> Activity(int value) { await Task.Delay(10); return value * 10; }
var results = await Task.WhenAll(Activity(1), Activity(2), Activity(3));
Console.WriteLine(results.Sum());
```

```text
60
```

</details>

## 3. An asynchronous status

**Task:** for an operation id return `202` while running and `200` when done.

**Expected result:** `202 200 404`.

<details><summary>Hint</summary>

A dictionary of states.

</details>

<details><summary>Solution</summary>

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

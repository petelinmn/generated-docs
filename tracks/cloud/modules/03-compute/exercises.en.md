---
title: "Exercises: 03 · Compute"
lang: en
track: cloud
kind: module
doc: exercises
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 03 · Compute

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Replica calculation

**Task:** target 50 requests per replica, 2 to 8 replicas; compute for 10, 260 and 900.

**Expected result:** `2 6 8`.

<details><summary>Hint</summary>

`Math.Clamp`.

</details>

<details><summary>Solution</summary>

```csharp
var replicas = new[] { 10, 260, 900 }.Select(load => Math.Clamp((int)Math.Ceiling(load / 50.0), 2, 8));
Console.WriteLine(string.Join(" ", replicas));
```

```text
2 6 8
```

</details>

## 2. Idle hours

**Task:** a test VM is needed 10 hours on 22 working days. Which share of a 730-hour month need not be billed?

**Expected result:** `69%` (whole percent).

<details><summary>Hint</summary>

Deallocate outside those hours.

</details>

<details><summary>Solution</summary>

```csharp
var used = 10 * 22;
Console.WriteLine($"{(730 - used) * 100 / 730}%");
```

```text
69%
```

</details>

## 3. An interruptible job

**Task:** process 5 items with a checkpoint; resume after an "eviction" at the third.

**Expected result:** `1 2 | 3 4 5`.

<details><summary>Hint</summary>

Save the number after processing.

</details>

<details><summary>Solution</summary>

```csharp
var checkpoint = 0;
var log = new List<string>();
Run(evictAt: 3);
log.Add("|");
Run(evictAt: null);
Console.WriteLine(string.Join(" ", log));

void Run(int? evictAt)
{
    for (var item = checkpoint + 1; item <= 5; item++)
    {
        if (item == evictAt) return;
        log.Add(item.ToString());
        checkpoint = item;
    }
}
```

```text
1 2 | 3 4 5
```

</details>

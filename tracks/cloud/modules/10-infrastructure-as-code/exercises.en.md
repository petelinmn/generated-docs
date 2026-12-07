---
title: "Exercises: 10 · Infrastructure as code"
lang: en
track: cloud
kind: module
doc: exercises
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 10 · Infrastructure as code

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Deletion order

**Task:** obtain the deletion order, reverse of creation, for `plan → app → alert`.

**Expected result:** `alert app plan`.

<details><summary>Hint</summary>

`Reverse`.

</details>

<details><summary>Solution</summary>

```csharp
var creation = new[] { "plan", "app", "alert" };
Console.WriteLine(string.Join(" ", creation.AsEnumerable().Reverse()));
```

```text
alert app plan
```

</details>

## 2. A dependency cycle

**Task:** detect that `a → b → a` cannot be deployed.

**Expected result:** `circular`.

<details><summary>Hint</summary>

No resource is ready.

</details>

<details><summary>Solution</summary>

```csharp
var graph = new Dictionary<string, string[]> { ["a"] = ["b"], ["b"] = ["a"] };
var done = new HashSet<string>();
while (done.Count < graph.Count)
{
    var ready = graph.Keys.Where(k => !done.Contains(k) && graph[k].All(done.Contains)).ToList();
    if (ready.Count == 0) { Console.WriteLine("circular"); return; }
    done.UnionWith(ready);
}
Console.WriteLine("ok");
```

```text
circular
```

</details>

## 3. A stable name

**Task:** build a name from a prefix and a hash of the group id, the same on every run.

**Expected result:** `True 12`.

<details><summary>Hint</summary>

Not `GetHashCode`: it varies between runs.

</details>

<details><summary>Solution</summary>

```csharp
static string Name(string prefix, string groupId) =>
    prefix + Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(
        System.Text.Encoding.UTF8.GetBytes(groupId)))[..8];
var first = Name("shop", "/subscriptions/s1/resourceGroups/prod");
Console.WriteLine($"{first == Name("shop", "/subscriptions/s1/resourceGroups/prod")} {first.Length}");
```

```text
True 12
```

</details>

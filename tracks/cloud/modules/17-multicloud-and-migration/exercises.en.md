---
title: "Exercises: 17 · Multicloud and migration"
lang: en
track: cloud
kind: module
doc: exercises
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 17 · Multicloud and migration

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Choosing a strategy

**Task:** a function that returns retire, replace, replatform or rehost from "in use", "SaaS exists", "code can change".

**Expected result:** `retire replace replatform rehost`.

<details><summary>Hint</summary>

The order of checks matters.

</details>

<details><summary>Solution</summary>

```csharp
string Decide(bool used, bool saas, bool canChange) =>
    !used ? "retire" : saas ? "replace" : canChange ? "replatform" : "rehost";

Console.WriteLine(string.Join(" ",
    Decide(false, true, true), Decide(true, true, false), Decide(true, false, true), Decide(true, false, false)));
```

```text
retire replace replatform rehost
```

</details>

## 2. Finding deletions

**Task:** find objects left in the target after being deleted in the source.

**Expected result:** `stale: b`.

<details><summary>Hint</summary>

The set difference the other way round.

</details>

<details><summary>Solution</summary>

```csharp
string[] source = ["a", "c"];
string[] target = ["a", "b", "c"];
Console.WriteLine($"stale: {string.Join(", ", target.Except(source))}");
```

```text
stale: b
```

</details>

## 3. Migration waves

**Task:** split applications into waves so that no app moves before its dependencies.

**Expected result:** `db | api | web`.

<details><summary>Hint</summary>

Take those whose dependencies have already moved.

</details>

<details><summary>Solution</summary>

```csharp
var depends = new Dictionary<string, string[]> { ["web"] = ["api"], ["api"] = ["db"], ["db"] = [] };
var moved = new HashSet<string>();
var waves = new List<string>();
while (moved.Count < depends.Count)
{
    var wave = depends.Where(p => !moved.Contains(p.Key) && p.Value.All(moved.Contains)).Select(p => p.Key).ToArray();
    if (wave.Length == 0) throw new InvalidOperationException("cycle: move these together");
    moved.UnionWith(wave);
    waves.Add(string.Join(", ", wave));
}
Console.WriteLine(string.Join(" | ", waves));
```

```text
db | api | web
```

</details>

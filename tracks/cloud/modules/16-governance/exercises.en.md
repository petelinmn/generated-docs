---
title: "Exercises: 16 · Governance"
lang: en
track: cloud
kind: module
doc: exercises
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 16 · Governance

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Mandatory tags

**Task:** find which of `owner`, `env` are missing, comparing names case-insensitively.

**Expected result:** `missing: env`.

<details><summary>Hint</summary>

A dictionary with `OrdinalIgnoreCase`.

</details>

<details><summary>Solution</summary>

```csharp
var tags = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["Owner"] = "shop" };
var missing = new[] { "owner", "env" }.Where(t => !tags.ContainsKey(t));
Console.WriteLine($"missing: {string.Join(", ", missing)}");
```

```text
missing: env
```

</details>

## 2. Inherited assignments

**Task:** collect all policies in effect for a node along the path from the root.

**Expected result:** `allowed-regions, require-https`.

<details><summary>Hint</summary>

Walk up the parents.

</details>

<details><summary>Solution</summary>

```csharp
var parent = new Dictionary<string, string?> { ["root"] = null, ["online"] = "root", ["shop-sub"] = "online" };
var assigned = new Dictionary<string, string[]> { ["root"] = ["allowed-regions"], ["online"] = ["require-https"] };

var effective = new List<string>();
for (var node = "shop-sub"; node is not null; node = parent[node])
    if (assigned.TryGetValue(node, out var policies)) effective.InsertRange(0, policies);
Console.WriteLine(string.Join(", ", effective));
```

```text
allowed-regions, require-https
```

</details>

## 3. Effect order

**Task:** model: `modify` adds the `env` tag, then `deny` rejects a request without it. Show the result with and without `modify`.

**Expected result:** `with modify: accepted`, `without: denied`.

<details><summary>Hint</summary>

Modify first, check second.

</details>

<details><summary>Solution</summary>

```csharp
string Evaluate(bool modify)
{
    var request = new Dictionary<string, string>();
    if (modify) request.TryAdd("env", "dev");
    return request.ContainsKey("env") ? "accepted" : "denied";
}

Console.WriteLine($"with modify: {Evaluate(true)}");
Console.WriteLine($"without: {Evaluate(false)}");
```

```text
with modify: accepted
without: denied
```

</details>

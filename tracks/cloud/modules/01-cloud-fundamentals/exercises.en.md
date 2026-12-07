---
title: "Exercises: 01 · Cloud and Azure fundamentals"
lang: en
track: cloud
kind: module
doc: exercises
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 01 · Cloud and Azure fundamentals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Parsing an identifier

**Task:** from a subnet identifier obtain the virtual network name.

**Expected result:** `main`.

<details><summary>Hint</summary>

`ResourceIdentifier.Parent`.

</details>

<details><summary>Solution</summary>

```csharp
var subnet = new ResourceIdentifier(
    "/subscriptions/11111111-1111-1111-1111-111111111111/resourceGroups/net" +
    "/providers/Microsoft.Network/virtualNetworks/main/subnets/web");
Console.WriteLine(subnet.Parent!.Name);
```

```text
main
```

</details>

## 2. The effective lock

**Task:** given locks on a subscription, group and resource, find the effective one.

**Expected result:** `ReadOnly`, `CanNotDelete`, `none`.

<details><summary>Hint</summary>

The strictest in the chain.

</details>

<details><summary>Solution</summary>

```csharp
Console.WriteLine(Effective("CanNotDelete", null, "ReadOnly"));
Console.WriteLine(Effective(null, "CanNotDelete", null));
Console.WriteLine(Effective(null, null, null));

static string Effective(params string?[] chain) =>
    chain.Contains("ReadOnly") ? "ReadOnly" : chain.Contains("CanNotDelete") ? "CanNotDelete" : "none";
```

```text
ReadOnly
CanNotDelete
none
```

</details>

## 3. Checking tags

**Task:** find resources lacking the required `owner` and `env` tags (case-insensitive names).

**Expected result:** `queue: owner`.

<details><summary>Hint</summary>

`StringComparer.OrdinalIgnoreCase`.

</details>

<details><summary>Solution</summary>

```csharp
var resources = new Dictionary<string, string[]>
{
    ["storage"] = ["Owner", "Env"],
    ["queue"] = ["env"],
};
string[] required = ["owner", "env"];
foreach (var (name, tags) in resources)
{
    var missing = required.Except(tags, StringComparer.OrdinalIgnoreCase).ToArray();
    if (missing.Length > 0) Console.WriteLine($"{name}: {string.Join(", ", missing)}");
}
```

```text
queue: owner
```

</details>

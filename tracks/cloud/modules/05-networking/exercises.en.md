---
title: "Exercises: 05 · Networking"
lang: en
track: cloud
kind: module
doc: exercises
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 05 · Networking

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Subnet sizing

**Task:** find the smallest prefix holding 50 machines in Azure.

**Expected result:** `/26`.

<details><summary>Hint</summary>

Remember the five reserved addresses.

</details>

<details><summary>Solution</summary>

```csharp
var prefix = Enumerable.Range(16, 14).Last(p => (1 << (32 - p)) - 5 >= 50);
Console.WriteLine($"/{prefix}");
```

```text
/26
```

</details>

## 2. Overlapping networks

**Task:** check whether `10.0.0.0/16` can be peered with `10.0.128.0/24` and with `10.1.0.0/16`.

**Expected result:** `no yes`.

<details><summary>Hint</summary>

Networks overlap if one contains the other's start.

</details>

<details><summary>Solution</summary>

```csharp
var main = IPNetwork.Parse("10.0.0.0/16");
var answers = new[] { "10.0.128.0/24", "10.1.0.0/16" }.Select(IPNetwork.Parse)
    .Select(other => main.Contains(other.BaseAddress) || other.Contains(main.BaseAddress) ? "no" : "yes");
Console.WriteLine(string.Join(" ", answers));
```

```text
no yes
```

</details>

## 3. Rule order

**Task:** add a rule so that `203.0.113.0/24` is really blocked on 443.

**Expected result:** `deny`.

<details><summary>Hint</summary>

A number lower than the allow rule's.

</details>

<details><summary>Solution</summary>

```csharp
var rules = new List<(int Priority, string Source, bool Allow)> { (100, "0.0.0.0/0", true), (200, "203.0.113.0/24", false) };
rules.Add((90, "203.0.113.0/24", false));
var address = IPAddress.Parse("203.0.113.9");
var match = rules.OrderBy(r => r.Priority).First(r => IPNetwork.Parse(r.Source).Contains(address));
Console.WriteLine(match.Allow ? "allow" : "deny");
```

```text
deny
```

</details>

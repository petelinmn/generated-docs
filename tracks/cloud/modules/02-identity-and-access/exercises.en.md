---
title: "Exercises: 02 · Identity and access"
lang: en
track: cloud
kind: module
doc: exercises
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 02 · Identity and access

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. What `Reader` may do

**Task:** describe `Reader` (`*/read`) and check reading and writing a VM.

**Expected result:** `True False`.

<details><summary>Hint</summary>

A single pattern in `Actions`.

</details>

<details><summary>Solution</summary>

```csharp
string[] reader = ["*/read"];
bool Allowed(string action) => reader.Any(p =>
    Regex.IsMatch(action, "^" + Regex.Escape(p).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase));
Console.WriteLine($"{Allowed("Microsoft.Compute/virtualMachines/read")} {Allowed("Microsoft.Compute/virtualMachines/write")}");
```

```text
True False
```

</details>

## 2. Scope inheritance

**Task:** given a resource path, decide whether an assignment at a scope applies.

**Expected result:** `True True False`.

<details><summary>Hint</summary>

A scope is a prefix on whole segments.

</details>

<details><summary>Solution</summary>

```csharp
const string resource = "/subscriptions/s1/resourceGroups/shop/providers/Microsoft.Storage/storageAccounts/files";
bool Applies(string scope) =>
    resource.Equals(scope, StringComparison.OrdinalIgnoreCase) ||
    resource.StartsWith(scope + "/", StringComparison.OrdinalIgnoreCase);
Console.WriteLine($"{Applies("/subscriptions/s1")} {Applies("/subscriptions/s1/resourceGroups/shop")} {Applies("/subscriptions/s1/resourceGroups/sho")}");
```

```text
True True False
```

</details>

## 3. A federation condition

**Task:** check that a token subject is allowed only for the `main` branch of your repository.

**Expected result:** `True False False`.

<details><summary>Hint</summary>

Exact equality, not `StartsWith`.

</details>

<details><summary>Solution</summary>

```csharp
const string allowed = "repo:contoso/shop:ref:refs/heads/main";
string[] subjects =
[
    "repo:contoso/shop:ref:refs/heads/main",
    "repo:contoso/shop:ref:refs/heads/main-test",
    "repo:attacker/shop:ref:refs/heads/main",
];
Console.WriteLine(string.Join(" ", subjects.Select(s => s == allowed)));
```

```text
True False False
```

</details>

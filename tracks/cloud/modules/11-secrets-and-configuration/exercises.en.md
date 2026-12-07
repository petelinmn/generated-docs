---
title: "Exercises: 11 · Secrets and configuration"
lang: en
track: cloud
kind: module
doc: exercises
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 11 · Secrets and configuration

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Name mapping

**Task:** turn secret names like `A--B--0--Name` into configuration keys.

**Expected result:** `A:B:0:Name`.

<details><summary>Hint</summary>

A single replacement.

</details>

<details><summary>Solution</summary>

```csharp
Console.WriteLine("A--B--0--Name".Replace("--", ConfigurationPath.KeyDelimiter));
```

```text
A:B:0:Name
```

</details>

## 2. A cache with a lifetime

**Task:** cache a secret for 5 minutes with an injectable clock.

**Expected result:** `1 1 2`.

<details><summary>Hint</summary>

Count calls to the store.

</details>

<details><summary>Solution</summary>

```csharp
var now = DateTimeOffset.UnixEpoch;
var calls = 0;
(string Value, DateTimeOffset Expires)? cache = null;
var results = new List<int>();

foreach (var advance in new[] { 0, 4, 2 })
{
    now = now.AddMinutes(advance);
    Get();
    results.Add(calls);
}
Console.WriteLine(string.Join(" ", results));

string Get()
{
    if (cache is { } hit && hit.Expires > now) return hit.Value;
    calls++;
    cache = ("secret", now.AddMinutes(5));
    return cache.Value.Value;
}
```

```text
1 1 2
```

</details>

## 3. Do not print secrets

**Task:** print configuration hiding values of keys containing `Password` and `Key`.

**Expected result:** `Db:Host=db`, `Db:Password=***`.

<details><summary>Hint</summary>

Check the key name case-insensitively.

</details>

<details><summary>Solution</summary>

```csharp
var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Db:Host"] = "db", ["Db:Password"] = "secret" })
    .Build();
foreach (var (key, value) in configuration.AsEnumerable().Where(p => p.Value is not null).OrderBy(p => p.Key))
{
    var hide = key.Contains("Password", StringComparison.OrdinalIgnoreCase) || key.Contains("Key", StringComparison.OrdinalIgnoreCase);
    Console.WriteLine($"{key}={(hide ? "***" : value)}");
}
```

```text
Db:Host=db
Db:Password=***
```

</details>

---
title: "Exercises: 14 · Security"
lang: en
track: cloud
kind: module
doc: exercises
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 14 · Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Least privilege?

**Task:** pick out assignments granting Owner or Contributor at subscription scope.

**Expected result:** `ci: Owner`.

<details><summary>Hint</summary>

A subscription scope has no `/resourceGroups/`.

</details>

<details><summary>Solution</summary>

```csharp
(string Who, string Role, string Scope)[] assignments =
[
    ("ci", "Owner", "/subscriptions/1"),
    ("api", "Storage Blob Data Reader", "/subscriptions/1/resourceGroups/shop"),
    ("dev", "Contributor", "/subscriptions/1/resourceGroups/dev"),
];
foreach (var a in assignments.Where(a => a.Role is "Owner" or "Contributor" && !a.Scope.Contains("/resourceGroups/")))
    Console.WriteLine($"{a.Who}: {a.Role}");
```

```text
ci: Owner
```

</details>

## 2. Guarding against SSRF

**Task:** before requesting a user-supplied URL allow only HTTPS and listed hosts.

**Expected result:** `True False False`.

<details><summary>Hint</summary>

Parse a `Uri`, not a string.

</details>

<details><summary>Solution</summary>

```csharp
var allowed = new HashSet<string> { "images.example.com" };
bool Safe(string url) => Uri.TryCreate(url, UriKind.Absolute, out var u) && u.Scheme == "https" && allowed.Contains(u.Host);

Console.WriteLine(string.Join(" ",
    Safe("https://images.example.com/a.png"),
    Safe("http://169.254.169.254/metadata"),
    Safe("https://images.example.com.evil.test/a.png")));
```

```text
True False False
```

</details>

## 3. Reading a SAS

**Task:** extract permissions and expiry from a SAS query string and flag links that can write.

**Expected result:** `rw until 2027-01-01: writable`.

<details><summary>Hint</summary>

The `sp` and `se` parameters.

</details>

<details><summary>Solution</summary>

```csharp
var query = "?sv=2025-01-05&sp=rw&se=2027-01-01&sr=b&sig=redacted";
var parts = query.TrimStart('?').Split('&').Select(p => p.Split('=')).ToDictionary(p => p[0], p => p[1]);
var writable = parts["sp"].Any(ch => "acwd".Contains(ch));
Console.WriteLine($"{parts["sp"]} until {parts["se"]}: {(writable ? "writable" : "read-only")}");
```

```text
rw until 2027-01-01: writable
```

</details>

---
title: "Упражнения: 14 · Безопасность"
lang: ru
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

# Упражнения: 14 · Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Права минимальны?

**Задача:** отберите назначения с ролью Owner или Contributor на область подписки.

**Ожидаемый результат:** `ci: Owner`.

<details><summary>Подсказка</summary>

Подписочная область не содержит `/resourceGroups/`.

</details>

<details><summary>Решение</summary>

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

## 2. Защита от SSRF

**Задача:** перед запросом по адресу от пользователя разрешайте только HTTPS и хосты из списка.

**Ожидаемый результат:** `True False False`.

<details><summary>Подсказка</summary>

Разбирайте `Uri`, а не строку.

</details>

<details><summary>Решение</summary>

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

## 3. Разбор SAS

**Задача:** из строки запроса SAS достаньте права и срок и отметьте ссылки с правами записи.

**Ожидаемый результат:** `rw until 2027-01-01: writable`.

<details><summary>Подсказка</summary>

Параметры `sp` и `se`.

</details>

<details><summary>Решение</summary>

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

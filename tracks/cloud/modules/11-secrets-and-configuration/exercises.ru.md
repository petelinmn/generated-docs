---
title: "Упражнения: 11 · Секреты и конфигурация"
lang: ru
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

# Упражнения: 11 · Секреты и конфигурация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Отображение имён

**Задача:** преобразуйте имена секретов `A--B--0--Name` в ключи конфигурации.

**Ожидаемый результат:** `A:B:0:Name`.

<details><summary>Подсказка</summary>

Одна замена.

</details>

<details><summary>Решение</summary>

```csharp
Console.WriteLine("A--B--0--Name".Replace("--", ConfigurationPath.KeyDelimiter));
```

```text
A:B:0:Name
```

</details>

## 2. Кэш с временем жизни

**Задача:** кэшируйте секрет на 5 минут с подменяемыми часами.

**Ожидаемый результат:** `1 1 2`.

<details><summary>Подсказка</summary>

Счётчик обращений к хранилищу.

</details>

<details><summary>Решение</summary>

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

## 3. Не печатать секреты

**Задача:** выведите конфигурацию, скрывая значения ключей со словами `Password` и `Key`.

**Ожидаемый результат:** `Db:Host=db`, `Db:Password=***`.

<details><summary>Подсказка</summary>

Проверяйте имя ключа без учёта регистра.

</details>

<details><summary>Решение</summary>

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

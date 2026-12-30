---
title: "Упражнения: Глобализация и локализация"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Упражнения: Глобализация и локализация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Они же запускаются из [code/Solutions/](code/Solutions/), тесты — в [code/Tests/](code/Tests/).

## 1. 🟢 Строка CSV

**Задача:** строка «название;цена;дата», одинаковая на любой машине.

**Ожидаемый результат:** `Tea;12.5;2026-03-01`.

<details><summary>Подсказка</summary>

`string.Create` с культурой.

</details>

<details><summary>Решение</summary>

[code/Solutions/Solutions.cs](code/Solutions/Solutions.cs):

```csharp
public static string Line(string name, decimal price, DateOnly date) =>
    string.Create(CultureInfo.InvariantCulture, $"{name};{price};{date:yyyy-MM-dd}");
```

</details>

## 2. 🟡 Ближайшая поддерживаемая культура

**Задача:** для запрошенной культуры выбрать поддерживаемую или запасную.

**Ожидаемый результат:** `ru-RU` → `ru`, `fr-FR` → `en`.

<details><summary>Подсказка</summary>

`CultureInfo.Parent`.

</details>

<details><summary>Решение</summary>

```csharp
public static CultureInfo Resolve(string requested, IReadOnlyCollection<string> supported, string fallback)
{
    for (var c = CultureInfo.GetCultureInfo(requested); c.Name.Length > 0; c = c.Parent)
    {
        if (supported.Contains(c.Name, StringComparer.OrdinalIgnoreCase)) return c;
    }

    return CultureInfo.GetCultureInfo(fallback);
}
```

</details>

## 3. 🔴 Естественная сортировка

**Задача:** `item2` раньше `item10`.

**Ожидаемый результат:** `item2 item10`.

<details><summary>Подсказка</summary>

`CompareOptions.NumericOrdering` (.NET 10+).

</details>

<details><summary>Решение</summary>

```csharp
public static string[] Sort(IEnumerable<string> items) =>
    items.Order(StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering)).ToArray();
```

</details>

---
title: "Exercises: Globalization and localization"
lang: en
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

# Exercises: Globalization and localization

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. They are also runnable in [code/Solutions/](code/Solutions/), with tests in [code/Tests/](code/Tests/).

## 1. 🟢 A CSV line

**Task:** a "name;price;date" line that is the same on any machine.

**Expected result:** `Tea;12.5;2026-03-01`.

<details><summary>Hint</summary>

`string.Create` with a culture.

</details>

<details><summary>Solution</summary>

[code/Solutions/Solutions.cs](code/Solutions/Solutions.cs):

```csharp
public static string Line(string name, decimal price, DateOnly date) =>
    string.Create(CultureInfo.InvariantCulture, $"{name};{price};{date:yyyy-MM-dd}");
```

</details>

## 2. 🟡 The closest supported culture

**Task:** for a requested culture choose a supported one or a fallback.

**Expected result:** `ru-RU` → `ru`, `fr-FR` → `en`.

<details><summary>Hint</summary>

`CultureInfo.Parent`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Natural sorting

**Task:** `item2` before `item10`.

**Expected result:** `item2 item10`.

<details><summary>Hint</summary>

`CompareOptions.NumericOrdering` (.NET 10+).

</details>

<details><summary>Solution</summary>

```csharp
public static string[] Sort(IEnumerable<string> items) =>
    items.Order(StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering)).ToArray();
```

</details>

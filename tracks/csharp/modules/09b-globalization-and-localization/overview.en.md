---
title: "Globalization and localization"
lang: en
track: csharp
kind: module
doc: overview
slug: 09b-globalization-and-localization
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Globalization and localization

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The same program prints `1,234.50` for one user and `1 234,50` for another. Globalization is code that works correctly with any culture; localization is translating texts and resources for particular languages.

## Key ideas

- For people use the user's culture, for machines `CultureInfo.InvariantCulture`.
- `CurrentCulture` governs formats, `CurrentUICulture` the language of resources.
- Identifiers are compared as `Ordinal`, texts for people by the rules of a culture.
- Translations live in `.resx` and are looked up along `ru-RU` → `ru` → neutral.
- .NET has no plural rules.

## Minimal example

```csharp
var price = 1234.5m;
var shown = price.ToString("N2", CultureInfo.GetCultureInfo("de-DE"));  // 1.234,50
var stored = price.ToString(CultureInfo.InvariantCulture);              // 1234.5
```

## When to use and when not

- ✅ Any output of numbers and dates and any parsing of text.
- ✅ An interface in more than one language.
- ❌ Resources for internal logs and developer-only messages.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | cultures, formatting, resources |
| [2. Advanced](advanced.en.md) | comparing and sorting strings, plurals, invariant mode |
| [3. Expert](expert.en.md) | ICU, culture flow, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples/](code/Examples/): runnable examples |
| 6. Tests | [code/Tests/](code/Tests/): `dotnet test` inside `code/` |

## Related materials

- Prerequisites: [02a · Strings and text](../02a-strings-and-text/overview.en.md), [09a · Date and time](../09a-date-and-time/overview.en.md)
- Next: [14 · Minimal API](../14-aspnet-core-minimal-api/overview.en.md)

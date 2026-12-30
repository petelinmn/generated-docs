---
title: "Globalization and localization: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Globalization and localization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [strings](../02a-strings-and-text/basics.en.md) · **Time:** ~2 h

## What this module is about

A store shows prices to Germans and Russians and saves them to a file. On the developer's laptop all works; on a server with other settings `1234.5` turns into `12345`. By the end you choose a culture deliberately and translate an interface.

## Preparation

.NET SDK 11. The code is in [code/Examples](code/Examples/), tests: `dotnet test` in the `code/` folder.

## The model: two different audiences

```mermaid
flowchart LR
  V["decimal 1234.5"] -->|culture of the reader| H["1.234,50 for people"]
  V -->|InvariantCulture| M["1234.5 for files and APIs"]
```

One value, two representations. Bugs appear when they are confused.

## Formatting and parsing

[code/Examples/Ex01_Formatting.cs](code/Examples/Ex01_Formatting.cs):

```csharp
public static class Prices
{
    // For people: the caller says whose culture to use.
    public static string ForDisplay(decimal price, CultureInfo culture) => price.ToString("N2", culture);

    // For files, APIs and databases: always the invariant culture.
    public static string ForStorage(decimal price) => price.ToString(CultureInfo.InvariantCulture);

    public static decimal FromStorage(string text) =>
        decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
}
```

The price 1234.5 and the date 9 March 2026 with formats `N2`, `C`, `d`, `D`:

```text
en-US: 1,234.50 | $1,234.50 | 3/9/2026 | Monday, March 9, 2026
de-DE: 1.234,50 | 1.234,50 € | 09.03.2026 | Montag, 9. März 2026
ru-RU: 1 234,50 | 1 234,50 ₽ | 09.03.2026 | понедельник, 9 марта 2026 г.
```

The thousands separator in `ru-RU` is a non-breaking space (U+00A0), not an ordinary one: comparing with the literal `"1 234,50"` fails. Culture data comes from the ICU library and may change between OS versions, so do not assert whole foreign formats in tests without need.

The parsing trap: `decimal.Parse("1234.5", de)` returns `12345` — in `de-DE` a dot separates digit groups, and there is no exception.

## Resources

Texts live in `Messages.resx` (neutral, English) and `Messages.ru.resx`. The build produces the main DLL and a satellite `ru/Examples.resources.dll`.

[code/Examples/Ex03_Resources.cs](code/Examples/Ex03_Resources.cs):

```csharp
public static class Messages
{
    private static readonly ResourceManager Resources = new("Examples.Messages", typeof(Messages).Assembly);

    // Text language comes from uiCulture, number formatting from formatCulture.
    public static string OrderTotal(decimal total, CultureInfo uiCulture, CultureInfo formatCulture) =>
        string.Format(formatCulture, Resources.GetString("OrderTotal", uiCulture)!, total);

    public static string Greeting(CultureInfo uiCulture) => Resources.GetString("Greeting", uiCulture)!;
}
```

```text
Сумма заказа: 1 234,50 ₽      // ru-RU
Order total: 1.234,50 €       // de-DE: no German file, neutral text, German numbers
```

Lookup goes from the exact culture to the parent: `ru-RU` → `ru` → neutral resources. A phrase is stored whole with a placeholder: word order differs between languages.

## When to use what

| Task | Take |
|---|---|
| show to a user | `CurrentCulture` or the explicit culture of the request |
| save, send, log for machines | `InvariantCulture`, dates in ISO 8601 |
| choose the language of text | `CurrentUICulture` and resources |
| ASP.NET Core | the `UseRequestLocalization` middleware and `IStringLocalizer` |

## Try it yourself

<details>
<summary>Remove the culture from <code>decimal.Parse</code> in <code>FromStorage</code> and set <code>CurrentCulture</code> = <code>de-DE</code>.</summary>

The test reading `1234.5` fails: you get 12345.

</details>

<details>
<summary>Delete a key from <code>Messages.ru.resx</code>.</summary>

For the Russian culture the English text of the neutral file is returned.

</details>

## Beginner mistakes

- ❌ `Parse`/`ToString` of data without a culture.
- ❌ Gluing a phrase from translated pieces.
- ❌ Confusing `CurrentCulture` and `CurrentUICulture`.

## Summary

- It is always clear whom a string is for: a person or a machine.
- Resources are found along the chain of parent cultures.
- A culture bug is often silent.

**Next:** comparing and sorting strings — in [advanced theory](advanced.en.md).

## Related materials

- [Date and time](../09a-date-and-time/basics.en.md)

## Sources

- [Globalization and localization](https://learn.microsoft.com/dotnet/core/extensions/globalization-and-localization)
- [Create satellite assemblies](https://learn.microsoft.com/dotnet/core/extensions/create-satellite-assemblies)

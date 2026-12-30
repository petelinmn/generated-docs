---
title: "Globalization and localization: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-29
---

# Globalization and localization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Since .NET 5 culture operations on all platforms go through ICU (Windows used NLS before). `Ordinal` does not use ICU: it compares UTF-16 code units and is much faster.

`CultureInfo.CurrentCulture` is kept in the execution context and flows across `await` and into `Task.Run`:

```csharp
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
await Task.Delay(10);
await Task.Run(() => Console.WriteLine($"{CultureInfo.CurrentCulture.Name} {1.5}"));  // de-DE 1,5
```

For the whole process there is `CultureInfo.DefaultThreadCurrentCulture`.

## Reference

| Need | API |
|---|---|
| invariant interpolation | `string.Create(CultureInfo.InvariantCulture, $"...")`, `FormattableString.Invariant` |
| search and comparison with options | `CompareInfo`, `CompareOptions` |
| "item2 < item10" | `CompareOptions.NumericOrdering` |
| title case | `TextInfo.ToTitleCase` |
| a country: currency, metric | `RegionInfo` |
| custom format settings | `Clone()` and change `NumberFormat` |
| writing direction | `TextInfo.IsRightToLeft` |

```text
new RegionInfo("de-DE"): DE EUR € True
ToTitleCase("red teapot USB"): Red Teapot USB
```

## Gotchas

- `$"{1.5}"` depends on the current culture; interpolation is not invariant.
- `decimal.TryParse("12,5", CultureInfo.InvariantCulture, ...)` returns `True` and `125`: a comma is a group separator. With `NumberStyles.AllowDecimalPoint` it is `False`.
- `string.Equals("straße", "strasse", StringComparison.InvariantCulture)` is `False` under ICU.
- `ToTitleCase` leaves all-capital words alone.
- A region and a language are different things: `ru` does not say which country the user is in.

## Trade-offs and alternatives

`.resx` is type-safe and built in, but a translation needs a build. Translations in a database or JSON change without a release, but validating and caching them is your job.

## Code review

Bad:

```csharp
var line = name + ";" + price + ";" + DateTime.Now.ToShortDateString();
if (ext.ToUpper() == ".JPG") { /* ... */ }
```

Comments: the format depends on the machine, a decimal comma breaks the CSV consumer; `ToUpper` is culture-dependent and allocates.

Better:

```csharp
var line = string.Create(CultureInfo.InvariantCulture, $"{name};{price};{date:yyyy-MM-dd}");
if (ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase)) { /* ... */ }
```

## Code review checklist

- Does every `Parse` and `ToString` of data have a culture?
- Is `StringComparison` specified?
- Are translatable phrases not glued together?
- Are plurals handled?
- Is there a test under an "inconvenient" culture?

## Interview questions

**1. `CurrentCulture` and `CurrentUICulture`?**

<details><summary>Answer</summary>

Formats and resource language respectively.

</details>

**2. When `InvariantCulture`?**

<details><summary>Answer</summary>

For data read by a program.

</details>

**3. `Ordinal` or `InvariantCulture` for keys?**

<details><summary>Answer</summary>

`Ordinal`: predictable and fast.

</details>

**4. What is the Turkish I problem?**

<details><summary>Answer</summary>

The capital of `i` is `İ`, so case comparisons diverge.

</details>

**5. How are resources looked up?**

<details><summary>Answer</summary>

Culture, parent, neutral.

</details>

**6. What is a satellite assembly?**

<details><summary>Answer</summary>

A DLL with only the resources of one culture.

</details>

**7. What does invariant mode break?**

<details><summary>Answer</summary>

Creating cultures and culture rules.

</details>

**8. Does the culture flow across `await`?**

<details><summary>Answer</summary>

Yes.

</details>

**9. Why not glue phrases?**

<details><summary>Answer</summary>

Word order and forms depend on the language.

</details>

**10. Where to get the user's time zone?**

<details><summary>Answer</summary>

Not from the culture: it is a separate setting.

</details>

## Cheat sheet

- Data — invariant.
- Keys — ordinal.
- People — the user's culture.

## Related materials

- [ASP.NET Core](../14-aspnet-core-minimal-api/expert.en.md)

## Sources

- [.NET globalization and ICU](https://learn.microsoft.com/dotnet/core/extensions/globalization-icu)
- [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)

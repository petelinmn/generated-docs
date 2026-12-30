---
title: "Globalization and localization: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Globalization and localization: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Comparing strings

[code/Examples/Ex02_Comparison.cs](code/Examples/Ex02_Comparison.cs):

```csharp
public static class Names
{
    // Header names, keys, file extensions: compare code points.
    public static bool SameKey(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    // A list shown to a user: sort by the rules of the user's language.
    public static string[] SortFor(IEnumerable<string> names, CultureInfo culture) =>
        names.Order(StringComparer.Create(culture, ignoreCase: false)).ToArray();

    // Search that ignores case and diacritics: "creme" finds "Crème".
    public static bool Contains(string text, string part, CultureInfo culture) =>
        culture.CompareInfo.IndexOf(text, part, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}
```

Ordering `["b","B","a","C"]`:

```text
Ordinal:          B C a b
InvariantCulture: a b B C
```

Swedish puts `ö` after `z`, German next to `o`. Turkish distinguishes `i`/`İ` and `ı`/`I`: `"id".ToUpper(tr)` gives `İD`, and a case-insensitive comparison of `file` and `FILE` in `tr-TR` is false. Hence keys are compared `Ordinal`.

## Unicode normalization

`"café"` can be written with 4 or 5 characters (`é` or `e` + a combining accent). `==` gives `False`, `InvariantCulture` gives `True`, and after `Normalize()` the strings are ordinally equal too. Normalize data on input if it is searched.

## Plurals

[code/Examples/Ex04_Plurals.cs](code/Examples/Ex04_Plurals.cs):

```csharp
public static string Russian(int n, string one, string few, string many)
{
    var mod100 = Math.Abs(n % 100);
    var mod10 = mod100 % 10;
    if (mod100 is >= 11 and <= 14) return many;
    return mod10 switch
    {
        1 => one,
        >= 2 and <= 4 => few,
        _ => many,
    };
}
```

```text
1 товар; 3 товара; 11 товаров; 25 товаров
```

Every language has its own rules (CLDR). For many languages take an ICU MessageFormat library rather than hand-written functions.

## Invariant mode

`<InvariantGlobalization>true</InvariantGlobalization>` or the variable `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` turns ICU off: the image is smaller, but `CultureInfo.GetCultureInfo("en-US")` throws `CultureNotFoundException`. Check this in minimal containers.

## Best practices

- Enable analyzers CA1304, CA1305, CA1307, CA1310.
- Set the request culture in one place.
- Test with `de-DE`, `tr-TR` and long pseudo-translations.

## Common mistakes

- ❌ `ToUpper()` for comparison.
- ❌ A dictionary key with a culture comparer.
- ❌ Sorting by one set of rules in the database and another in memory.

## Comparison with other tracks

In the browser `Intl` does the same ([JavaScript](../../../javascript/overview.en.md)): it also has `Intl.PluralRules`, which .NET lacks.

## Related materials

- [Strings](../02a-strings-and-text/advanced.en.md)

## Sources

- [Best practices for comparing strings](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)
- [Globalization invariant mode](https://learn.microsoft.com/dotnet/core/runtime-config/globalization)

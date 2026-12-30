---
title: "Глобализация и локализация: продвинутая теория"
lang: ru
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

# Глобализация и локализация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сравнение строк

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

Порядок `["b","B","a","C"]`:

```text
Ordinal:          B C a b
InvariantCulture: a b B C
```

Шведский ставит `ö` после `z`, немецкий — рядом с `o`. Турецкий различает `i`/`İ` и `ı`/`I`: `"id".ToUpper(tr)` даёт `İD`, а сравнение `file` и `FILE` без учёта регистра в `tr-TR` ложно. Поэтому ключи сравнивают `Ordinal`.

## Нормализация Unicode

`"café"` можно записать 4 или 5 символами (`é` или `e` + знак ударения). `==` даёт `False`, `InvariantCulture` — `True`, а после `Normalize()` обе строки равны и ординально. Нормализуйте данные на входе, если по ним ищут.

## Множественное число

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

У каждого языка свои правила (CLDR). Для многих языков берут библиотеку формата ICU MessageFormat, а не пишут функции вручную.

## Invariant-режим

`<InvariantGlobalization>true</InvariantGlobalization>` или переменная `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` отключает ICU: образ меньше, но `CultureInfo.GetCultureInfo("en-US")` бросает `CultureNotFoundException`. Это стоит проверить в минимальных контейнерах.

## Лучшие практики

- Включить анализаторы CA1304, CA1305, CA1307, CA1310.
- Культуру запроса устанавливать в одном месте.
- Тестировать с `de-DE`, `tr-TR` и длинными псевдопереводами.

## Частые ошибки

- ❌ `ToUpper()` для сравнения.
- ❌ Ключ словаря по культурному компаратору.
- ❌ Сортировать в БД одними правилами, а в памяти другими.

## Сравнение с другими треками

В браузере то же делает `Intl` ([JavaScript](../../../javascript/overview.ru.md)): там есть и `Intl.PluralRules`, которого нет в .NET.

## Связанные материалы

- [Строки](../02a-strings-and-text/advanced.ru.md)

## Источники

- [Best practices for comparing strings](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)
- [Globalization invariant mode](https://learn.microsoft.com/dotnet/core/runtime-config/globalization)

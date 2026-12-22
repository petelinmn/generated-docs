---
title: "Упражнения: строки и текст в .NET"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, unicode, rune, utf-8, span, regex]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Упражнения: строки и текст в .NET

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`.

## 1. 🟢 Слаг для URL

**Задача:** `Slug.Make(string title)` превращает заголовок в часть URL: латинские буквы без диакритики в нижнем регистре и цифры, всё остальное — одиночные дефисы, без дефисов по краям. `"Crème Brûlée — 2024!"` → `"creme-brulee-2024"`. Результат не должен зависеть от текущей культуры.

<details><summary>Подсказка</summary>

`Normalize(NormalizationForm.FormD)` раскладывает `é` на `e` и комбинируемый знак U+0301. Знаки категории `NonSpacingMark` пропустите, буквы и цифры проверьте через `char.IsAsciiLetterOrDigit`, регистр меняйте через `char.ToLowerInvariant`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 1: URL slug — strip diacritics, lowercase, non-alphanumerics become single dashes.
public static class Slug
{
    public static string Make(string title)
    {
        string decomposed = title.Normalize(NormalizationForm.FormD); // é -> e + U+0301
        var sb = new StringBuilder(decomposed.Length);
        bool dash = false;
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsAsciiLetterOrDigit(c))
            {
                if (dash && sb.Length > 0) sb.Append('-');
                sb.Append(char.ToLowerInvariant(c));
                dash = false;
            }
            else dash = true;
        }
        return sb.ToString();
    }
}
```

Дефис дописывается только перед следующей буквой или цифрой, поэтому по краям его не бывает. Тест с культурой tr-TR проверяет, что `"FILE ID"` даёт `"file-id"`, а не `"fıle-ıd"`.

</details>

## 2. 🟢 Перевернуть и обрезать по графемам

**Задача:** `TextElements.Reverse(string s)` переворачивает строку по видимым символам, а `TextElements.Truncate(string s, int maxElements)` оставляет первые `maxElements` из них. `"ae\u0301👍🏽"` переворачивается в `"👍🏽e\u0301a"`, а обрезка до 2 даёт `"ae\u0301"`.

<details><summary>Подсказка</summary>

`StringInfo.GetNextTextElementLength(span)` возвращает длину первой графемы в `char`. Для обрезки идите вперёд и суммируйте длины.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 2: reverse and truncate by user-perceived characters.
public static class TextElements
{
    public static string Reverse(string s)
    {
        var sb = new StringBuilder(s.Length);
        for (int end = s.Length; end > 0;)
        {
            // Walk forward to find the start of the last element before end.
            int start = 0;
            while (true)
            {
                int len = StringInfo.GetNextTextElementLength(s.AsSpan(start, end - start));
                if (start + len >= end) break;
                start += len;
            }
            sb.Append(s, start, end - start);
            end = start;
        }
        return sb.ToString();
    }

    public static string Truncate(string s, int maxElements)
    {
        int pos = 0;
        for (int i = 0; i < maxElements && pos < s.Length; i++)
            pos += StringInfo.GetNextTextElementLength(s.AsSpan(pos));
        return s[..pos];
    }
}
```

Переворот перебирает графемы по одной, начиная с конца. Чтобы найти начало последней графемы, приходится идти от начала строки, потому что границы графем определяются только при чтении слева направо. Это O(n²) по числу графем, для коротких строк приемлемо. Быстрее — один проход вперёд со списком границ.

</details>

## 3. 🟡 Обрезать до N байт UTF-8

**Задача:** `Utf8Text.TruncateToBytes(string s, int maxBytes)` возвращает самый длинный префикс, который в UTF-8 занимает не больше `maxBytes` байт и не разрезает кодовую точку. `("héllo", 2)` → `"h"`, `("héllo", 3)` → `"hé"`, `("a😀", 4)` → `"a"`.

<details><summary>Подсказка</summary>

`EnumerateRunes()`: у каждой `Rune` есть `Utf8SequenceLength` (байт в UTF-8) и `Utf16SequenceLength` (`char` в строке).

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 3: the longest prefix whose UTF-8 form fits in maxBytes, never splitting a code point.
public static class Utf8Text
{
    public static string TruncateToBytes(string s, int maxBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxBytes);
        int bytes = 0, chars = 0;
        foreach (Rune r in s.EnumerateRunes())
        {
            if (bytes + r.Utf8SequenceLength > maxBytes) break;
            bytes += r.Utf8SequenceLength;
            chars += r.Utf16SequenceLength;
        }
        return s[..chars];
    }
}
```

Счётчики байт и `char` идут параллельно, и префикс берётся по числу `char`. Строка выделяется один раз. Такая обрезка нужна для полей базы данных с лимитом в байтах и заголовков протоколов.

</details>

## 4. 🟡 Разбор без выделений

**Задача:** `KeyValue.TryGetInt(ReadOnlySpan<char> line, ReadOnlySpan<char> key, out int value)` находит в строке вида `"a=1; B = 22 ;c=3"` значение по ключу без учёта регистра и без выделения памяти. Пробелы вокруг ключа и значения игнорируются. Если ключа нет или значение не число — `false`.

<details><summary>Подсказка</summary>

`line.Split(';')` на span даёт диапазоны. Внутри пары — `IndexOf('=')`, `Trim()`, `Equals(key, StringComparison.OrdinalIgnoreCase)` и `int.TryParse(span, …)`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 4: read an int from "a=1;b=22;c=3" without allocating.
public static class KeyValue
{
    public static bool TryGetInt(ReadOnlySpan<char> line, ReadOnlySpan<char> key, out int value)
    {
        foreach (Range r in line.Split(';'))
        {
            ReadOnlySpan<char> pair = line[r];
            int eq = pair.IndexOf('=');
            if (eq < 0) continue;
            if (pair[..eq].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                return int.TryParse(pair[(eq + 1)..].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
        value = 0;
        return false;
    }
}
```

Тест измеряет `GC.GetAllocatedBytesForCurrentThread()` до и после вызова и ждёт 0.

</details>

## 5. 🔴 Самые частые слова

**Задача:** `WordStats.Top(string text, int n)` возвращает `n` самых частых слов без учёта регистра: пары `(слово, число)`, при равенстве — по алфавиту. Слово — непрерывная последовательность букв. Строка выделяется только для каждого нового слова. `Top("the cat, The CAT; the... a dog", 3)` → `[("the", 3), ("cat", 2), ("a", 1)]`.

<details><summary>Подсказка</summary>

`Dictionary<string, int>` с `StringComparer.OrdinalIgnoreCase` и `GetAlternateLookup<ReadOnlySpan<char>>()`: запись через альтернативный поиск создаёт строку только для нового ключа.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 5: most frequent words, case-insensitive, one string allocated per distinct word.
public static class WordStats
{
    public static (string Word, int Count)[] Top(string text, int n)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var lookup = counts.GetAlternateLookup<ReadOnlySpan<char>>();
        ReadOnlySpan<char> rest = text;
        while (!rest.IsEmpty)
        {
            int start = IndexOfLetter(rest, wantLetter: true);
            if (start < 0) break;
            rest = rest[start..];
            int end = IndexOfLetter(rest, wantLetter: false);
            ReadOnlySpan<char> word = end < 0 ? rest : rest[..end];
            lookup[word] = lookup.TryGetValue(word, out int c) ? c + 1 : 1; // first spelling becomes the key
            rest = end < 0 ? [] : rest[end..];
        }
        return counts
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Take(n)
            .Select(kv => (kv.Key, kv.Value))
            .ToArray();
    }

    private static int IndexOfLetter(ReadOnlySpan<char> s, bool wantLetter)
    {
        for (int i = 0; i < s.Length; i++)
            if (char.IsLetter(s[i]) == wantLetter) return i;
        return -1;
    }
}
```

Ключом остаётся первое встреченное написание. Сортировка выполняется по всему словарю. Для большого словаря и маленького `n` выгоднее `PriorityQueue` размера `n` ([справочник коллекций](../06a-collections-catalog/basics.ru.md)).

</details>

## 6. 🔴 Мини-шаблонизатор

**Задача:** `MiniTemplate.Render(string template, IReadOnlyDictionary<string, object?> values, IFormatProvider? provider = null)` подставляет `{имя}` и `{имя:формат}`, а `{{` и `}}` выводит как скобки. Неизвестный ключ — `KeyNotFoundException`, одиночная `}` или незакрытая `{` — `FormatException`. По умолчанию — инвариантная культура. `"{name} pays {price:F2} {{literal}}"` → `"Ann pays 3.50 {literal}"`.

<details><summary>Подсказка</summary>

Один проход по символам со `StringBuilder`. На `{` проверьте следующий символ, найдите `}` через `IndexOf`, разделите имя и формат по `:`. Значения `IFormattable` форматируйте через `ToString(format, provider)`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 6: "{name}", "{price:F2}", "{{" and "}}" escapes; unknown key and stray brace are errors.
public static class MiniTemplate
{
    public static string Render(string template, IReadOnlyDictionary<string, object?> values, IFormatProvider? provider = null)
    {
        provider ??= CultureInfo.InvariantCulture;
        var sb = new StringBuilder(template.Length);
        ReadOnlySpan<char> t = template;
        for (int i = 0; i < t.Length; i++)
        {
            char c = t[i];
            if (c == '}')
            {
                if (i + 1 < t.Length && t[i + 1] == '}') { sb.Append('}'); i++; continue; }
                throw new FormatException($"Unexpected '}}' at {i}.");
            }
            if (c != '{') { sb.Append(c); continue; }
            if (i + 1 < t.Length && t[i + 1] == '{') { sb.Append('{'); i++; continue; }

            int close = t[i..].IndexOf('}');
            if (close < 0) throw new FormatException($"Unclosed '{{' at {i}.");
            ReadOnlySpan<char> hole = t.Slice(i + 1, close - 1);
            int colon = hole.IndexOf(':');
            string key = (colon < 0 ? hole : hole[..colon]).ToString();
            string? format = colon < 0 ? null : hole[(colon + 1)..].ToString();
            if (!values.TryGetValue(key, out object? value))
                throw new KeyNotFoundException($"No value for '{key}'.");
            sb.Append(value is IFormattable f ? f.ToString(format, provider) : value?.ToString());
            i += close;
        }
        return sb.ToString();
    }
}
```

`null` выводится как пустая строка, как в `string.Format`. Если тот же шаблон рендерится много раз, его стоит разобрать заранее в список частей — так же устроен `CompositeFormat`.

</details>

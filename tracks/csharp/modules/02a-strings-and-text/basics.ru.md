---
title: "Строки и текст в .NET: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Строки и текст в .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Типы и переменные](../02-types-and-variables/basics.ru.md) — значимые и ссылочные типы, `string` · **Время:** ~2 ч

[Модуль 02](../02-types-and-variables/basics.ru.md) знакомит со `string` как с типом. Здесь собраны **все** инструменты .NET 11 для работы с текстом: создание и сборка строк, сравнение, поиск, Unicode, кодировки, форматирование, разбор и регулярные выражения. Для каждого инструмента — что это, когда брать и минимальный пример. Сценарии без лишних выделений памяти — в [продвинутой теории](advanced.ru.md), внутреннее устройство и замеры — в [экспертной](expert.ru.md). Примеры лежат в [code/Examples](code/Examples/Ex01_Basics.cs) и проверены тестами (`dotnet test` в `code/`).

## Карта возможностей

| Задача | Инструменты |
|---|---|
| Создать строку | литералы `"…"`, `@"…"`, `"""…"""`, интерполяция `$"…"`, `"…"u8` для UTF-8 |
| Собрать из частей | `StringBuilder`, `string.Join`, `string.Concat`, `string.Create` |
| Сравнить | `string.Equals` и `StringComparison`, `StringComparer`, `CompareInfo` |
| Найти, разбить | `IndexOf`, `Contains`, `StartsWith`, `Split`, `SearchValues<T>`, `EnumerateLines` |
| Работать с Unicode | `char`, `Rune`, `StringInfo`, `Normalize` |
| Перевести в байты и обратно | `Encoding.UTF8`, `Encoding.Unicode`, `Encoding.Latin1`, `Ascii`, `Convert.ToBase64String`, `Convert.ToHexString` |
| Форматировать и разбирать | `ToString(format, provider)`, `string.Format`, `CompositeFormat`, `int.Parse`, `TryParse`, `CultureInfo` |
| Искать по шаблону | `Regex`, `[GeneratedRegex]` |
| Экранировать | `Uri.EscapeDataString`, `WebUtility`, `HtmlEncoder`, `JavaScriptEncoder` |

## Строка: неизменяемая последовательность UTF-16

`string` — ссылочный тип: последовательность 16-битных `char` в кодировке UTF-16. Строка **неизменяема** (immutable): любой метод, который «меняет» строку, возвращает новую, а исходная остаётся прежней.

```csharp
public static (string Original, string Upper) Immutability()
{
    string s = "hello";
    string upper = s.ToUpperInvariant(); // a new string; s is unchanged
    return (s, upper);
}
```

Результат — `("hello", "HELLO")`. Поэтому строки безопасно передавать между потоками и использовать ключами словаря, но каждое «изменение» стоит выделения памяти.

### Виды литералов

```csharp
public static string[] Literals()
{
    string path = @"C:\temp\new";             // verbatim: \ is not an escape
    string json = """
        {"name": "Ann", "tags": ["a", "b"]}
        """;                                  // raw: no escaping, indentation trimmed
    int id = 7;
    string interp = $$"""{"id": {{id}}}""";    // $$: holes are {{ }}, single { is text
    return [path, json, interp];
}
```

| Литерал | Пример | Когда брать |
|---|---|---|
| обычный | `"a\tb\n"` | короткий текст; `\` начинает escape-последовательность |
| verbatim | `@"C:\temp"` | пути Windows; кавычка внутри пишется как `""` |
| raw (C# 11) | `"""…"""` | JSON, SQL, XML: кавычки и `\` не нужно экранировать, общий отступ закрывающих `"""` убирается |
| интерполированный | `$"x={x}"` | подстановка значений |
| raw интерполированный | `$$"""{"id": {{id}}}"""` | шаблоны с фигурными скобками: число `$` задаёт, сколько скобок открывает подстановку |
| UTF-8 (C# 11) | `"Привет"u8` | готовые байты UTF-8 типа `ReadOnlySpan<byte>` без перекодирования |

```csharp
public static int Utf8Literal()
{
    ReadOnlySpan<byte> bytes = "Привет"u8; // UTF-8 bytes baked into the assembly
    return bytes.Length;                     // 12: a Cyrillic letter is 2 bytes
}
```

### Пустая строка и `null`

```csharp
public static bool[] EmptyChecks(string? s) =>
    [string.IsNullOrEmpty(s), string.IsNullOrWhiteSpace(s)];
```

| `s` | `IsNullOrEmpty` | `IsNullOrWhiteSpace` |
|---|---|---|
| `null` | True | True |
| `""` | True | True |
| `"  "` | False | True |
| `"a"` | False | False |

Для пустой строки есть `string.Empty`, это то же самое, что `""`.

## Сборка строк

Склеивать строки в цикле через `+=` нельзя: каждая итерация копирует всё, что накоплено, и n итераций копируют порядка n² символов.

```csharp
// Each += copies the whole accumulated string: O(n^2) characters copied.
public static string ConcatLoop(int n)
{
    string s = "";
    for (int i = 0; i < n; i++) s += 'x';
    return s;
}
```

На 50 000 символов такой цикл выделил 2,5 ГБ памяти и работал 234 мс, а `StringBuilder` — 0,2 МБ и 0,14 мс ([замеры](expert.ru.md#стоимость)).

**`StringBuilder`** — изменяемый буфер символов. Методы `Append` дописывают в него без промежуточных строк, `ToString()` создаёт строку один раз в конце.

```csharp
public static string Csv(IEnumerable<(string Name, int Qty)> rows)
{
    var sb = new StringBuilder(capacity: 256);
    sb.Append("name,qty\n");
    foreach (var (name, qty) in rows)
        sb.Append(name).Append(',').Append(qty).Append('\n'); // no temporary strings
    return sb.ToString();
}
```

Для коллекции с разделителем есть готовый `string.Join`:

```csharp
public static string JoinTags(IEnumerable<string> tags) => string.Join(", ", tags);
```

Когда частей мало и их число известно, `+` и интерполяция `$"…"` вполне подходят: компилятор превращает их в один вызов `string.Concat` или в обработчик интерполяции и создаёт одну строку.

## Сравнение строк

Сравнение бывает двух видов:

- **порядковое** (ordinal) — по числовым кодам `char`. Быстрое и предсказуемое. Нужно для идентификаторов, ключей, путей, протоколов;
- **лингвистическое** (linguistic) — по правилам языка: культура определяет порядок букв и что считать равным. Нужно для текста, который сортируют для человека.

Вид сравнения задаёт перечисление `StringComparison`:

| Значение | Что делает |
|---|---|
| `Ordinal` | коды `char` один в один |
| `OrdinalIgnoreCase` | коды без учёта регистра (простое сопоставление регистра, без культуры) |
| `CurrentCulture`, `CurrentCultureIgnoreCase` | правила текущей культуры потока |
| `InvariantCulture`, `InvariantCultureIgnoreCase` | правила инвариантной культуры (не зависит от настроек машины) |

```csharp
public static bool[] Equality()
{
    string a = "Straße", b = "STRASSE";
    return [
        a == b,                                                           // ordinal
        string.Equals(a, b, StringComparison.OrdinalIgnoreCase),          // ß is not SS
        string.Equals(a, b, StringComparison.InvariantCultureIgnoreCase)  // linguistic
    ];
}
```

Все три сравнения дают `False`: `==` и `string.Equals` без параметра — порядковые и чувствительные к регистру, а `ß` в .NET не равна `SS` ни в порядковом, ни в лингвистическом сравнении (подробнее — в [экспертной теории](expert.ru.md#ß-не-равна-ss)).

**Правило:** всегда передавайте `StringComparison` явно. Часть методов по умолчанию сравнивает по текущей культуре, и результат зависит от настроек машины. Какие именно — в [продвинутой теории](advanced.ru.md#правила-сравнения-по-умолчанию).

Для словарей и множеств передайте компаратор `StringComparer`:

```csharp
public static int CountDistinctIgnoreCase(IEnumerable<string> words) =>
    new HashSet<string>(words, StringComparer.OrdinalIgnoreCase).Count;
```

Из `["a", "A", "b", "ß", "SS", "ss"]` получается 4 разных слова: `a`, `b`, `ß`, `SS`.

## Поиск и разбиение

```csharp
public static object[] Search(string line) => [
    line.Contains("error", StringComparison.OrdinalIgnoreCase),
    line.IndexOf(':'),
    line.StartsWith("WARN", StringComparison.Ordinal),
    line.LastIndexOf(' ')];
```

Для строки `"WARN disk: error on sda"` результат — `[True, 9, True, 19]`. `IndexOf` возвращает позицию первого вхождения или `-1`.

`Split` разбивает строку по разделителю. Флаги `StringSplitOptions` убирают пустые части и обрезают пробелы:

```csharp
public static string[] SplitClean(string csv) =>
    csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
```

`" a, ,b ,, c "` превращается в `["a", "b", "c"]`. Без флагов `"a,,b".Split(',')` даёт три части, средняя пустая: `["a", "", "b"]`.

Для частого поиска одного из нескольких символов или слов есть **`SearchValues<T>`**: набор создаётся один раз, и поиск по нему векторизован ([продвинутая теория](advanced.ru.md#searchvalues-быстрый-поиск-набора)).

## Unicode: `char`, `Rune` и графема

`char` — это **кодовая единица** UTF-16 (code unit), а не «символ». Один видимый символ может занимать несколько `char`:

| Единица | Что это | Как посчитать |
|---|---|---|
| `char` | 16-битная кодовая единица UTF-16 | `s.Length` |
| `Rune` | скалярное значение Unicode (code point без суррогатов), 1 или 2 `char` | `s.EnumerateRunes().Count()` |
| графема | то, что человек видит как один символ: буква с диакритикой, эмодзи с оттенком кожи | `new StringInfo(s).LengthInTextElements` |
| байт UTF-8 | 1–4 байта на `Rune` | `Encoding.UTF8.GetByteCount(s)` |

```csharp
public static (int Chars, int Runes, int Graphemes, int Utf8Bytes) Lengths(string s) => (
    s.Length,                                // UTF-16 code units
    s.EnumerateRunes().Count(),              // Unicode scalar values
    new StringInfo(s).LengthInTextElements,  // what a user sees as characters
    Encoding.UTF8.GetByteCount(s));
```

Для строки `"e\u0301👍🏽"` (буква «e» с отдельным знаком ударения и эмодзи с оттенком кожи) результат — `(6, 4, 2, 11)`: 6 `char`, 4 кодовые точки, 2 видимых символа, 11 байт UTF-8. Эмодзи вне базовой плоскости Unicode занимает два `char` — **суррогатную пару** (surrogate pair).

## Кодировки

Строка в памяти — UTF-16. В файл, сеть или базу уходят байты, и способ превращения символов в байты задаёт **кодировка** (`Encoding`):

```csharp
public static (int Utf8, int Utf16, int Latin1, string Ascii) Encode(string s) => (
    Encoding.UTF8.GetByteCount(s),
    Encoding.Unicode.GetByteCount(s),                    // UTF-16 LE
    Encoding.Latin1.GetByteCount(s),
    Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(s))); // non-ASCII becomes ?
```

Для `"naïve"` результат — `(6, 10, 5, "na?ve")`: в UTF-8 буква `ï` занимает 2 байта, в UTF-16 каждый символ — 2 байта, в Latin-1 — 1 байт. ASCII не умеет `ï` и молча заменяет её на `?`.

По умолчанию берите **UTF-8**: `File.WriteAllText`, `StreamWriter` и `File.ReadAllText` без параметра кодировки уже работают в UTF-8 без метки порядка байтов (BOM). Подвох со свойством `Encoding.UTF8`, которое метку пишет, — в [продвинутой теории](advanced.ru.md#bom-недопустимые-байты-двоичные-данные).

## Форматирование и разбор

`ToString(format, provider)` превращает число или дату в текст. Строка формата задаёт вид, а `IFormatProvider` (обычно `CultureInfo`) — правила культуры: разделители, валюту, названия месяцев.

```csharp
public static string[] Formats(decimal price, int id)
{
    var inv = CultureInfo.InvariantCulture;
    var ru = CultureInfo.GetCultureInfo("ru-RU");
    return [
        price.ToString("N2", inv),                           // group separators
        price.ToString("N2", ru),
        price.ToString("C", ru),                             // currency
        id.ToString("D5", inv),                              // zero padding
        id.ToString("X4", inv),                              // hex
        string.Format(inv, "|{0,-6}|{1,6}|", "ab", id),      // alignment
        string.Create(inv, $"{price:F1};{0.256:P1}")];       // fixed point, percent
}
```

Для `1234.5m` и `42`:

| Формат | Результат |
|---|---|
| `N2`, инвариантная культура | `1,234.50` |
| `N2`, ru-RU | `1 234,50` (разделитель групп — неразрывный пробел U+00A0) |
| `C`, ru-RU | `1 234,50 ₽` |
| `D5` | `00042` |
| `X4` | `002A` |
| `{0,-6}` и `{1,6}` | `\|ab    \|    42\|` |
| `F1` и `P1` | `1234.5;25.6 %` |

Разбор — обратная операция. `Parse` бросает `FormatException` на неверном вводе, `TryParse` возвращает `false`:

```csharp
public static (double Invariant, double Russian, bool BadInt, bool Hex) Parse()
{
    double a = double.Parse("1.5", CultureInfo.InvariantCulture);
    double b = double.Parse("1,5", CultureInfo.GetCultureInfo("ru-RU"));
    bool bad = int.TryParse("12a", out _);
    bool hex = int.TryParse("ff", NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int h) && h == 255;
    return (a, b, bad, hex);
}
```

Результат — `(1.5, 1.5, False, True)`. **Правило:** данные для машин (файлы, протоколы, логи, JSON) форматируйте и разбирайте с `CultureInfo.InvariantCulture`, текст для человека — с его культурой. Без провайдера берётся текущая культура потока, и на машине с ru-RU `double.Parse("1.5")` бросает исключение.

## Регулярные выражения

`Regex` ищет по шаблону. В современном коде шаблон объявляют через **генератор кода** `[GeneratedRegex]`: компилятор создаёт сопоставитель заранее, и шаблон проверяется при сборке.

```csharp
// [0-9], not \d: \d also matches Arabic-Indic and other Unicode digits.
[GeneratedRegex(@"^(?<year>[0-9]{4})-(?<month>[0-9]{2})-(?<day>[0-9]{2})$",
    RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
private static partial Regex IsoDate { get; }

public static (int Year, int Month, int Day)? ParseDate(string s)
{
    Match m = IsoDate.Match(s);
    if (!m.Success) return null;
    return (int.Parse(m.Groups["year"].ValueSpan, CultureInfo.InvariantCulture),
            int.Parse(m.Groups["month"].ValueSpan, CultureInfo.InvariantCulture),
            int.Parse(m.Groups["day"].ValueSpan, CultureInfo.InvariantCulture));
}
```

`ParseDate("2026-03-07")` возвращает `(2026, 3, 7)`, а `ParseDate("2026-3-7")` — `null`. Класс с таким свойством объявляется `partial`.

Замена — `Replace`; вместо строки замены можно передать функцию:

```csharp
[GeneratedRegex(@"\s+")]
private static partial Regex Spaces { get; }

[GeneratedRegex(@"\{(?<key>\w+)\}")]
private static partial Regex Placeholder { get; }

public static string Collapse(string s) => Spaces.Replace(s.Trim(), " ");

public static string Fill(string template, IReadOnlyDictionary<string, string> values) =>
    Placeholder.Replace(template, m => values.GetValueOrDefault(m.Groups["key"].Value, m.Value));
```

`Collapse("  a   b \t c  ")` даёт `"a b c"`, а `Fill("Hi {name}, {missing}!", { name: "Ann" })` — `"Hi Ann, {missing}!"`.

Регулярное выражение не нужно, если хватает `IndexOf`, `Split` или `StartsWith`: эти методы быстрее и понятнее.

## Какой инструмент выбрать

| Нужно | Берите | Не берите |
|---|---|---|
| собрать строку в цикле | `StringBuilder` | `+=` |
| соединить коллекцию | `string.Join` | цикл с `+` |
| сравнить идентификаторы, ключи, пути | `StringComparison.Ordinal` или `OrdinalIgnoreCase` | `ToLower()` с `==` |
| отсортировать текст для человека | `StringComparer.Create(culture, …)` | порядковое сравнение |
| словарь без учёта регистра | `new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase)` | ключи через `ToLower()` |
| число или дата в файле или протоколе | `CultureInfo.InvariantCulture`, формат `O` для дат | формат без провайдера |
| байты текста | `Encoding.UTF8`, файлы без указания кодировки | `Encoding.ASCII` для произвольного текста |
| длина «как видит человек» | `StringInfo.LengthInTextElements` | `Length` |
| шаблон, известный при сборке | `[GeneratedRegex]` | `new Regex(…)` при каждом вызове |
| простая подстрока | `Contains`, `IndexOf` с `StringComparison` | `Regex` |

## Ошибки новичка

- **`+=` в цикле.** Квадратичное копирование. Берите `StringBuilder` или `string.Join`.
- **Сравнение через `ToLower()`.** Создаёт две лишние строки и зависит от культуры: в турецкой культуре `"I".ToLower()` даёт `"ı"`. Берите `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)`.
- **Форматирование и разбор без культуры.** `double.Parse("1.5")` на машине с ru-RU бросает `FormatException`. Передавайте `CultureInfo.InvariantCulture`.
- **`Length` как число символов.** Эмодзи и буквы с диакритикой занимают несколько `char`. Обрезка `s[..n]` может разрезать суррогатную пару.
- **`Encoding.ASCII` для любого текста.** Все символы вне ASCII молча превращаются в `?`.
- **`Split` без флагов.** Пустые части остаются в результате.

## Связанные материалы

- Пререквизиты: [02 · Типы и переменные](../02-types-and-variables/basics.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md), [12a · Span и Memory](../12a-span-and-memory/basics.ru.md)
- Рядом: [09a · Дата и время](../09a-date-and-time/basics.ru.md) — форматы дат, [12b · Файлы и потоки](../12b-files-and-streams/basics.ru.md) — кодировки при чтении и записи
- Аналоги: [JavaScript: строки и регулярные выражения](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md), [Go: строки](../../../golang/modules/02-slices-maps-strings/overview.ru.md), [Rust: строки](../../../rust/modules/04-collections-and-strings/overview.ru.md)

## Источники

- [Best practices for comparing strings in .NET](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)
- [Character encoding in .NET](https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction)
- [Standard numeric format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-numeric-format-strings)
- [Raw string literals](https://learn.microsoft.com/dotnet/csharp/language-reference/tokens/raw-string)
- [.NET regular expression source generators](https://learn.microsoft.com/dotnet/standard/base-types/regular-expression-source-generators)
- [StringBuilder class](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder)

---
title: "Строки и текст в .NET: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Строки и текст в .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [12a · Span и Memory](../12a-span-and-memory/basics.ru.md) · **Время:** ~3 ч

Здесь — то, на чём ошибаются в рабочем коде: какие методы по умолчанию зависят от культуры, как собирать и разбирать текст без лишних выделений памяти, как устроены `SearchValues`, нормализация Unicode, кодировки с BOM и недопустимыми байтами, движки регулярных выражений и защита от катастрофического перебора. Примеры — в [code/Examples](code/Examples/Ex03_Comparison.cs).

## Правила сравнения по умолчанию

Методы `string` без параметра `StringComparison` сравнивают по-разному. Таблица проверена на строке `"a\u00ADb"` с мягким переносом: лингвистическое сравнение его игнорирует, порядковое — нет.

| Метод без `StringComparison` | Сравнение | `"a\u00ADb"` и `"ab"` |
|---|---|---|
| `==`, `Equals(string)`, `GetHashCode()` | порядковое | не равны |
| `Contains(string)`, `Replace(string, string)`, `Split(string)` | порядковое | не найдено |
| `IndexOf(char)`, `LastIndexOf(char)`, `IndexOfAny`, `StartsWith(char)` | порядковое | — |
| `IndexOf(string)`, `LastIndexOf(string)` | **текущая культура** | найдено в позиции 0 |
| `StartsWith(string)`, `EndsWith(string)` | **текущая культура** | `True` |
| `string.Compare(a, b)`, `CompareTo` | **текущая культура** | `0` (равны) |
| `ToUpper()`, `ToLower()` | **текущая культура** | — |
| методы `ReadOnlySpan<char>`: `IndexOf`, `StartsWith`, `SequenceEqual` | порядковое | не найдено |
| `Order()`, `Array.Sort`, `List<string>.Sort`, `SortedSet<string>` | **текущая культура** (`Comparer<string>.Default`) | `a, A, b, B` |
| `Dictionary<string, T>`, `HashSet<string>`, `Distinct` | порядковое (`EqualityComparer<string>.Default`) | разные ключи |

Отсюда два вывода. Первый: `s.IndexOf("x")` и `s.Contains("x")` могут дать противоречивый ответ. Второй: `StartsWith("http")` медленнее порядкового в десятки раз (замеры — в [экспертной теории](expert.ru.md#стоимость)) и зависит от машины. Анализаторы CA1307, CA1309 и CA1310 подсвечивают такие вызовы; включите их в проекте.

### Турецкая «I»

В турецком алфавите две буквы «i»: с точкой (`i` ↔ `İ`) и без (`ı` ↔ `I`). Сравнение по культуре это учитывает:

```csharp
public static (string Upper, bool CultureMatch, bool OrdinalMatch) Turkish()
{
    var tr = CultureInfo.GetCultureInfo("tr-TR");
    string upper = "file".ToUpper(tr); // FİLE: dotted capital I
    bool culture = "FILE.TXT".StartsWith("file", ignoreCase: true, tr);
    bool ordinal = "FILE.TXT".StartsWith("file", StringComparison.OrdinalIgnoreCase);
    return (upper, culture, ordinal);
}
```

Результат — `("FİLE", False, True)`: в tr-TR `"FILE.TXT"` не начинается с `"file"` без учёта регистра. Код, который нормализует ключи через `ToUpper()` или `ToLower()` без культуры, ломается на машине с турецкой локалью. Для ключей и идентификаторов — только `Ordinal` и `OrdinalIgnoreCase`, а для смены регистра — `ToUpperInvariant()`.

## Сортировка и компараторы

Порядковый порядок — это порядок кодов UTF-16: цифры, затем заглавные, `_`, строчные. Лингвистический ставит знаки препинания первыми, а заглавную букву — рядом со строчной:

```csharp
public static (string[] Ordinal, string[] Culture) Sort(string[] words) => (
    words.Order(StringComparer.Ordinal).ToArray(),
    words.Order(StringComparer.InvariantCulture).ToArray());
```

Для `["b", "B", "a", "A", "_x", "10", "9"]`:

| Компаратор | Порядок |
|---|---|
| `StringComparer.Ordinal` | `10, 9, A, B, _x, a, b` |
| `StringComparer.InvariantCulture` | `_x, 10, 9, a, A, b, B` |

Начиная с .NET 10 флаг `CompareOptions.NumericOrdering` сравнивает группы цифр как числа — «естественная» сортировка имён файлов:

```csharp
// CompareOptions.NumericOrdering (.NET 10): "file10" after "file9".
public static string[] NaturalSort(string[] names)
{
    var cmp = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);
    return names.Order(cmp).ToArray();
}
```

`["file10", "file9", "file1", "File2"]` сортируется как `file1, File2, file9, file10`. С этим флагом `"02"` и `"2"` равны. Для поиска (`IndexOf`, `IsPrefix`) флаг не поддерживается.

Как выбрать компаратор:

| Где | Компаратор |
|---|---|
| ключи словаря, идентификаторы, пути, заголовки HTTP | `StringComparer.Ordinal` или `OrdinalIgnoreCase` |
| список для показа человеку | `StringComparer.Create(culture, ignoreCase)` с культурой пользователя |
| стабильный порядок, не зависящий от машины, для текста | `StringComparer.InvariantCulture` |
| имена файлов с номерами | `StringComparer.Create(culture, CompareOptions.NumericOrdering)` |

## Сборка строки без лишних выделений

**`string.Create`** выделяет строку нужной длины и даёт заполнить её через `Span<char>`. Это ровно одно выделение памяти:

```csharp
// Exactly one allocation: the string is filled in place.
public static string Mask(string card) =>
    string.Create(card.Length, card, static (span, src) =>
    {
        span.Fill('*');
        src.AsSpan(^4).CopyTo(span[^4..]);
    });
```

`Mask("1234567812345678")` даёт `"************5678"`. Делегат объявлен `static`, а исходные данные переданы параметром состояния: так лямбда не захватывает переменные и не создаёт замыкание.

**Обработчики интерполяции** (interpolated string handlers, C# 10). Компилятор не создаёт промежуточную строку для `$"…"`, если принимающий метод умеет писать подстановки сам. `StringBuilder.Append($"…")` пишет каждую часть сразу в буфер:

```csharp
public static string Report(string user, int count)
{
    var sb = new StringBuilder();
    sb.Append($"{user}: {count} items"); // the handler writes straight into sb
    return sb.ToString();
}
```

`string.Create(provider, $"…")` форматирует подстановки с заданной культурой. Обычная интерполяция `$"{1.5}"` берёт текущую культуру и в ru-RU даёт `"1,5"`:

```csharp
public static string Invariant(double value) =>
    string.Create(CultureInfo.InvariantCulture, $"value={value:F2}");
```

**`CompositeFormat`** (.NET 8) разбирает шаблон `string.Format` один раз. Это нужно, когда шаблон известен только во время выполнения (ресурсы, локализация), а форматировать по нему надо часто:

```csharp
// Parsed once; each Format call skips re-parsing the template.
private static readonly CompositeFormat Greeting =
    CompositeFormat.Parse("Hello, {0}! You have {1} new messages.");

public static string Greet(string name, int n) =>
    string.Format(CultureInfo.InvariantCulture, Greeting, name, n);
```

**`TryWrite`** пишет интерполяцию в готовый буфер, например на стеке, и возвращает `false`, если места не хватило:

```csharp
// Formats into a stack buffer: no heap allocation until new string(...).
public static string Pack(int id, double ratio)
{
    Span<char> buf = stackalloc char[64];
    bool ok = buf.TryWrite(CultureInfo.InvariantCulture, $"{id:D6}|{ratio:P1}", out int written);
    return ok ? new string(buf[..written]) : throw new InvalidOperationException("buffer too small");
}
```

`Pack(42, 0.256)` даёт `"000042|25.6 %"`. Числа реализуют ещё и `IUtf8SpanFormattable` (.NET 8): форматирование сразу в байты UTF-8, без промежуточного UTF-16. Так пишут сериализаторы и серверы:

```csharp
// IUtf8SpanFormattable: numbers straight to UTF-8 bytes, no UTF-16 in between.
public static byte[] Utf8Number(int value)
{
    Span<byte> buf = stackalloc byte[16];
    value.TryFormat(buf, out int written, "D", CultureInfo.InvariantCulture);
    return buf[..written].ToArray();
}
```

| Способ | Стоимость (`"{0}: {1} items at {2}"`) | Когда |
|---|---|---|
| `string.Format` | 415 нс, 112 Б | редко, шаблон из ресурсов |
| `CompositeFormat` | 139 нс, 64 Б | шаблон из ресурсов, часто |
| интерполяция `$"…"` | 136 нс, 64 Б | шаблон известен при компиляции |
| `a + ": " + b.ToString() + …` | 151 нс, 160 Б | 2–3 части |
| `TryWrite` в `stackalloc` | без выделений до `new string` | горячий путь, запись в буфер |

## Обработка текста на span

`ReadOnlySpan<char>` — окно в строку без копирования. Срез span ничего не выделяет, а `Substring` создаёт новую строку. Почти все методы разбора принимают span: `int.Parse`, `double.TryParse`, `Guid.Parse`, `Regex.IsMatch`. Подробно span разобран в [модуле 12a](../12a-span-and-memory/basics.ru.md).

```csharp
// Substring allocates; slicing a span does not.
public static int ParsePort(string endpoint)
{
    ReadOnlySpan<char> s = endpoint;
    int colon = s.LastIndexOf(':');
    return int.Parse(s[(colon + 1)..], CultureInfo.InvariantCulture);
}
```

Разбиение span (.NET 9) возвращает не строки, а диапазоны `Range` внутри исходного текста:

```csharp
// No string per field: Range points into the original span.
public static int SumCsv(ReadOnlySpan<char> line)
{
    int sum = 0;
    foreach (Range r in line.Split(','))
        sum += int.Parse(line[r], CultureInfo.InvariantCulture);
    return sum;
}
```

Тест проверяет, что `SumCsv("1,22,333")` выделяет 0 байт. По времени `string.Split` и span-вариант почти равны (250 и 258 нс на 8 полей), но первый выделяет 344 байта на строку — массив и 8 строк. На миллионе строк это 344 МБ мусора.

`EnumerateLines` перебирает строки текста без выделений и понимает все переводы строки Unicode: `\n`, `\r\n`, `\r`, U+2028 и другие:

```csharp
public static int CountNonEmptyLines(string text)
{
    int n = 0;
    foreach (ReadOnlySpan<char> line in text.AsSpan().EnumerateLines())
        if (!line.IsWhiteSpace()) n++;
    return n; // \n, \r\n, \r and other Unicode newlines all count
}
```

**Поиск по словарю span-ключом** (.NET 9). `GetAlternateLookup<ReadOnlySpan<char>>()` даёт доступ к `Dictionary<string, T>` по span: строка выделяется только для нового ключа. Компаратор должен поддерживать альтернативный ключ — встроенные `StringComparer.Ordinal`, `OrdinalIgnoreCase` и компаратор по умолчанию поддерживают:

```csharp
// .NET 9: look up string keys by ReadOnlySpan<char>; a string is allocated only for a new word.
public static Dictionary<string, int> WordFrequency(ReadOnlySpan<char> text)
{
    var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    var lookup = counts.GetAlternateLookup<ReadOnlySpan<char>>();
    foreach (Range r in text.SplitAny(" ,.!?\n"))
    {
        ReadOnlySpan<char> word = text[r];
        if (word.IsEmpty) continue;
        lookup[word] = lookup.TryGetValue(word, out int c) ? c + 1 : 1;
    }
    return counts;
}
```

Для `"The cat. the dog! THE end"` получаются 4 ключа, `the` встречается 3 раза, а сохранённый ключ — `"The"`, первое написание. Подробнее об альтернативном поиске — в [справочнике коллекций](../06a-collections-catalog/advanced.ru.md).

**`stackalloc`** даёт буфер на стеке для коротких строк. Для длинных нужен запасной путь в куче, иначе большой ввод переполнит стек:

```csharp
public static bool IsPalindrome(string s)
{
    // Small inputs on the stack, large ones on the heap.
    Span<char> buf = s.Length <= 256 ? stackalloc char[s.Length] : new char[s.Length];
    int n = 0;
    foreach (char c in s)
        if (char.IsLetterOrDigit(c)) buf[n++] = char.ToLowerInvariant(c);
    Span<char> letters = buf[..n];
    for (int i = 0, j = n - 1; i < j; i++, j--)
        if (letters[i] != letters[j]) return false;
    return true;
}
```

## `SearchValues`: быстрый поиск набора

`SearchValues<T>` (.NET 8, для строк — .NET 9) — заранее подготовленный набор значений для поиска. При создании он выбирает алгоритм под конкретный набор: битовую карту, векторный поиск, алгоритм Ахо — Корасик для множества слов. Создавайте его один раз, в `static readonly` поле:

```csharp
// Built once: picks a vectorized strategy for this exact set.
private static readonly SearchValues<char> Vowels = SearchValues.Create("aeiouAEIOU");
private static readonly SearchValues<string> Banned =
    SearchValues.Create(["spam", "scam"], StringComparison.OrdinalIgnoreCase);

public static int FirstVowel(string s) => s.AsSpan().IndexOfAny(Vowels);
public static bool HasBanned(string s) => s.AsSpan().ContainsAny(Banned);
```

`FirstVowel("rhythm and")` даёт `7`, `HasBanned("This is SPAM!")` — `True`.

| Поиск | Время на тексте из 1 100 символов |
|---|---|
| `IndexOfAny(['x','y','z','q'])` | 138 нс и 85 Б: массив создаётся при каждом вызове |
| `IndexOfAny(SearchValues<char>)` | 59 нс, 0 Б |
| три вызова `IndexOf(word, Ordinal)` | 285 нс |
| `IndexOfAny(SearchValues<string>)` с тремя словами | 178 нс |

Методы `ContainsAny`, `IndexOfAnyExcept`, `ContainsAnyExcept` и `LastIndexOfAny` тоже принимают `SearchValues`. Например, `IndexOfAnyExcept(validChars)` находит первый недопустимый символ.

## Unicode глубже

### Суррогатные пары

Символы вне базовой плоскости (эмодзи, редкие иероглифы) занимают два `char`: старший (high) и младший (low) суррогат. Код, который работает с `char` по отдельности, разрезает пары:

```csharp
public static string ReverseNaive(string s)
{
    char[] a = s.ToCharArray();
    Array.Reverse(a); // swaps the two halves of every surrogate pair
    return new string(a);
}
```

Для `"a👍"` результат начинается с младшего суррогата — это недопустимая строка UTF-16. При записи в UTF-8 непарный суррогат превратится в `U+FFFD` (3 байта). То же делает `s[..n]` или `Substring`, если граница попала внутрь пары.

### `Rune`

`Rune` — скалярное значение Unicode: кодовая точка без суррогатов. `EnumerateRunes()` перебирает строку по ним:

```csharp
public static string[] Describe(string s) =>
    s.EnumerateRunes()
     .Select(r => $"U+{r.Value:X4} {Rune.GetUnicodeCategory(r)} utf16={r.Utf16SequenceLength} utf8={r.Utf8SequenceLength}")
     .ToArray();
```

| Символ | `Rune` | Категория | UTF-16 | UTF-8 |
|---|---|---|---|---|
| `a` | U+0061 | `LowercaseLetter` | 1 | 1 |
| `€` | U+20AC | `CurrencySymbol` | 1 | 3 |
| `😀` | U+1F600 | `OtherSymbol` | 2 | 4 |

У `Rune` есть свои `IsLetter`, `IsDigit`, `ToUpperInvariant` — они правильно работают и для символов вне базовой плоскости, в отличие от методов `char`.

### Графемы

Графема (grapheme cluster, в API .NET — text element) — то, что пользователь видит как один символ: `e` с комбинируемым ударением, флаг из двух региональных символов, эмодзи с оттенком кожи. С .NET 5 `StringInfo` следует правилам расширенных графем Unicode. Обрезать текст для показа и переворачивать строку нужно по графемам — это [упражнение 2](exercises.ru.md).

### Нормализация

Один и тот же видимый текст можно записать разными кодовыми точками: `é` — это U+00E9 или `e` + U+0301. Порядковое сравнение считает их разными:

```csharp
public static bool[] Normalization()
{
    string composed = "\u00E9";     // é as one code point
    string decomposed = "e\u0301";  // e + combining acute accent
    return [
        composed == decomposed,                                          // ordinal: different
        composed.Normalize() == decomposed.Normalize(),                  // NFC by default
        string.Equals(composed, decomposed, StringComparison.InvariantCulture)];
}
```

Результат — `[False, True, True]`. `Normalize()` по умолчанию приводит к форме NFC (составные символы), `NormalizationForm.FormD` — к NFD (разложенные). Формы совместимости NFKC и NFKD ещё и упрощают символы: лигатура `ﬁ` становится `fi`. Нормализуйте текст на входе в систему (имена пользователей, ключи поиска), а не при каждом сравнении.

### Категории символов

```csharp
public static (bool Letter, bool Digit, bool AsciiDigit) Categories(char c) =>
    (char.IsLetter(c), char.IsDigit(c), char.IsAsciiDigit(c));
```

Для `'٣'` (арабско-индийская тройка) результат — `(False, True, False)`: `char.IsDigit` принимает любые десятичные цифры Unicode. Для проверки формата (номер телефона, код) берите `char.IsAsciiDigit`, `IsAsciiLetter`, `IsAsciiLetterOrDigit` (.NET 7).

## BOM, недопустимые байты, двоичные данные

### Метка порядка байтов

**BOM** (byte order mark) — байты `EF BB BF` в начале файла UTF-8. Методы `File` без параметра кодировки пишут UTF-8 без BOM, а свойство `Encoding.UTF8` настроено писать BOM:

```csharp
public static (int Default, int Utf8Property, int NoBom) Bom(string path)
{
    File.WriteAllText(path, "hi");                      // UTF-8 without BOM
    int a = File.ReadAllBytes(path).Length;
    File.WriteAllText(path, "hi", Encoding.UTF8);       // Encoding.UTF8 emits a BOM
    int b = File.ReadAllBytes(path).Length;
    File.WriteAllText(path, "hi", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    int c = File.ReadAllBytes(path).Length;
    return (a, b, c);
}
```

Результат — `(2, 5, 2)`: с `Encoding.UTF8` файл из двух букв занимает 5 байт. Многие инструменты Unix, парсеры CSV и `#!`-скрипты на лишних байтах ломаются. Если кодировку нужно указать явно, берите `new UTF8Encoding(false)`. При чтении `StreamReader` по умолчанию распознаёт BOM и убирает его.

### Недопустимые байты

```csharp
public static (string Lenient, string Strict) Decode(byte[] bytes)
{
    string lenient = Encoding.UTF8.GetString(bytes); // bad bytes become U+FFFD
    try
    {
        var strict = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        return (lenient, strict.GetString(bytes));
    }
    catch (DecoderFallbackException e)
    {
        return (lenient, e.GetType().Name);
    }
}
```

Для байтов `68 FF 69` нестрогий декодер возвращает `"h\uFFFDi"`: недопустимый байт заменён символом замены U+FFFD, и данные потеряны молча. Строгий (`throwOnInvalidBytes: true`) бросает `DecoderFallbackException`. На границе системы, где ввод может быть повреждён, лучше строгий декодер.

| Кодировка | Свойство | Особенность |
|---|---|---|
| UTF-8 | `Encoding.UTF8` | 1–4 байта на символ; свойство пишет BOM |
| UTF-16 LE | `Encoding.Unicode` | 2 или 4 байта; внутреннее представление `string` |
| UTF-16 BE | `Encoding.BigEndianUnicode` | порядок байтов обратный |
| UTF-32 | `Encoding.UTF32` | 4 байта на символ |
| Latin-1 | `Encoding.Latin1` (.NET 5) | 1 байт, только U+0000–U+00FF |
| ASCII | `Encoding.ASCII` | 7 бит, всё остальное — `?` |
| Windows-1251 и другие кодовые страницы | `CodePagesEncodingProvider.Instance` | нужно зарегистрировать через `Encoding.RegisterProvider` |

### Только ASCII

Класс `Ascii` (.NET 8) работает с текстом, который заведомо ASCII (заголовки, протоколы), быстрее общих методов:

```csharp
public static (bool IsAscii, string Lower, bool EqualsIgnoreCase) AsciiHelpers(string s)
{
    Span<char> lower = stackalloc char[s.Length];
    Ascii.ToLower(s, lower, out int written);
    return (Ascii.IsValid(s), new string(lower[..written]), Ascii.EqualsIgnoreCase(s, "HELLO"));
}
```

### Двоичные данные как текст

```csharp
public static string[] BinaryAsText(byte[] data) => [
    Convert.ToBase64String(data),
    Base64Url.EncodeToString(data),   // URL-safe: - and _, no padding
    Convert.ToHexString(data),
    Convert.ToHexStringLower(data)];
```

Для байтов `FB FF 01` результат — `["+/8B", "-_8B", "FBFF01", "fbff01"]`. Обычный Base64 содержит `+` и `/`, которые в URL нужно экранировать. `Base64Url` (.NET 9) заменяет их на `-` и `_` и не пишет `=` в конце. `Convert.ToHexStringLower` появился в .NET 9.

## Форматирование: даты и культура

```csharp
public static string[] Dates(DateTime at) => [
    at.ToString("O", CultureInfo.InvariantCulture),                  // round-trip ISO 8601
    at.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
    at.ToString("d", CultureInfo.GetCultureInfo("en-US")),
    at.ToString("d", CultureInfo.GetCultureInfo("ru-RU"))];
```

Для 7 марта 2026, 14:05:09 UTC:

| Формат | Результат |
|---|---|
| `O`, инвариантная культура | `2026-03-07T14:05:09.0000000Z` |
| `yyyy-MM-dd HH:mm` | `2026-03-07 14:05` |
| `d`, en-US | `3/7/2026` |
| `d`, ru-RU | `07.03.2026` |

Формат `O` (round-trip) сохраняет всё и однозначно разбирается обратно — его берут для логов и обмена. Подробно даты — в [модуле 09a](../09a-date-and-time/basics.ru.md).

**Культура ломает разбор.** В tr-TR точка — разделитель групп разрядов, поэтому `double.TryParse("1.5", out d)` без провайдера возвращает `true` и `d = 15`. Это хуже исключения: ошибка не видна. Такой случай проверяет тест `Turkish_culture_breaks_dot_parsing`.

## Регулярные выражения: движки и безопасность

### Четыре движка

| Движок | Как включить | Создание | `IsMatch` (поиск даты) | Когда |
|---|---|---|---|---|
| интерпретатор | `new Regex(p)` | 8 мкс | 152 нс | шаблон известен только во время выполнения, вызывается редко |
| компилированный | `RegexOptions.Compiled` | 2,3 мс | 65 нс | шаблон из конфигурации, вызывается очень часто |
| генератор кода | `[GeneratedRegex]` | при сборке | 115 нс | шаблон известен при компиляции: выбор по умолчанию |
| без возврата | `RegexOptions.NonBacktracking` (.NET 7) | 187 мкс | 267 нс | недоверенные шаблоны и ввод, нужна гарантия линейного времени |

Генератор кода выдаёт читаемый C#, который можно открыть в IDE и отладить. Он не требует JIT и работает в Native AOT. `Compiled` в этом замере быстрее генератора, но на создание тратит в 300 раз больше времени, чем интерпретатор. Статические методы `Regex.IsMatch(input, pattern)` кешируют 15 последних шаблонов (`Regex.CacheSize`), поэтому повторный вызов стоит как у интерпретатора.

### Перебор без выделений

`EnumerateMatches` (.NET 7) возвращает структуры `ValueMatch` с позицией и длиной — объекты `Match` не создаются:

```csharp
[GeneratedRegex(@"\b\w+\b")]
private static partial Regex Word { get; }

// ValueMatch is a struct with Index and Length: no Match objects allocated.
public static (int Count, int Longest) Words(ReadOnlySpan<char> text)
{
    int count = 0, longest = 0;
    foreach (ValueMatch m in Word.EnumerateMatches(text))
    {
        count++;
        longest = Math.Max(longest, m.Length);
    }
    return (count, longest);
}
```

`Words("Hello, wonderful world!")` даёт `(3, 9)`. На строке из 60 символов `Matches().Count` выделил 3 088 байт, а `EnumerateMatches` — 0. Если нужно только число совпадений, есть `Regex.Count` (.NET 7).

### `\d` — это не только 0–9

```csharp
public static (bool Unicode, bool Ascii) Digits(string s) =>
    (Regex.IsMatch(s, @"^\d+$"), Regex.IsMatch(s, @"^[0-9]+$"));
```

Для `"١٢٣"` (арабско-индийские цифры) результат — `(True, False)`. Шаблон с `\d` пропустит такие цифры, а затем `int.Parse` с инвариантной культурой упадёт на них. Для форматов берите `[0-9]` или `RegexOptions.ECMAScript`. То же с `\w`: он принимает буквы любого алфавита.

### Катастрофический перебор

Движки с возвратом (интерпретатор, `Compiled`, генератор кода) на некоторых шаблонах перебирают экспоненциально много вариантов. Атака с таким вводом называется ReDoS. Классический признак — вложенные квантификаторы `(x+)*`:

```csharp
private const string Evil = @"^(\w+\s?)*$";

public static string Backtracking(string input)
{
    var regex = new Regex(Evil, RegexOptions.None, TimeSpan.FromMilliseconds(200));
    try { return regex.IsMatch(input).ToString(); }
    catch (RegexMatchTimeoutException) { return "timeout"; }
}

// Same pattern, linear-time engine: no catastrophic backtracking.
public static bool NonBacktracking(string input) =>
    new Regex(Evil, RegexOptions.NonBacktracking).IsMatch(input);
```

На строке из 26 букв `a` и `!` в конце вызов с таймаутом 200 мс бросает `RegexMatchTimeoutException`, а `NonBacktracking` отвечает `False` за 45 мс, включая создание. Защита:

- **таймаут** у каждого регулярного выражения над внешним вводом: параметр конструктора, `matchTimeoutMilliseconds` у `[GeneratedRegex]` или глобально через `AppContext.SetData("REGEX_DEFAULT_MATCH_TIMEOUT", TimeSpan)`. По умолчанию таймаута нет (`Regex.InfiniteMatchTimeout`);
- **`NonBacktracking`**, если шаблон или ввод недоверенные. Ограничения: нет обратных ссылок (`\1`), атомарных групп и просмотра вперёд и назад (lookaround);
- **шаблон без неоднозначности**: `^\w+(\s\w+)*$` вместо `^(\w+\s?)*$`.

### Экранирование пользовательского ввода

```csharp
public static bool ContainsLiteral(string text, string userInput) =>
    Regex.IsMatch(text, Regex.Escape(userInput)); // "1+1" would otherwise mean "1, one or more times, 1"
```

`ContainsLiteral("1+1=2", "1+1")` даёт `True`, а без `Regex.Escape` шаблон `1+1` означает «одна или больше единиц, затем 1» и не находит `1+1`. Если нужен просто поиск подстроки, `Regex` не нужен вовсе: `text.Contains(userInput, StringComparison.Ordinal)`.

### Важные опции

| Опция | Что делает |
|---|---|
| `IgnoreCase` | без учёта регистра; вместе с `CultureInvariant` — не зависит от текущей культуры |
| `CultureInvariant` | игнорировать культуру при `IgnoreCase` |
| `Multiline` | `^` и `$` совпадают с началом и концом каждой строки |
| `Singleline` | `.` совпадает и с `\n` |
| `ExplicitCapture` | группы `(…)` без имени не захватываются: меньше работы |
| `IgnorePatternWhitespace` | пробелы и комментарии `#` в шаблоне игнорируются |
| `RightToLeft` | поиск справа налево |
| `ECMAScript` | семантика JavaScript: `\d` только ASCII |
| `Compiled`, `NonBacktracking` | выбор движка |

## Экранирование для URL, HTML и JavaScript

Строку, которая попадает в другой язык (URL, HTML, JavaScript, SQL), нужно экранировать по правилам этого языка, иначе ввод пользователя меняет смысл документа:

```csharp
public static string[] Escape(string s) => [
    Uri.EscapeDataString(s),               // one URL component: space -> %20
    WebUtility.UrlEncode(s),               // form encoding: space -> +
    WebUtility.HtmlEncode(s),
    HtmlEncoder.Default.Encode(s),         // stricter: encodes non-ASCII too
    JavaScriptEncoder.Default.Encode(s)];
```

Для `a b&<c>"é'`:

| Метод | Результат |
|---|---|
| `Uri.EscapeDataString` | `a%20b%26%3Cc%3E%22%C3%A9%27` |
| `WebUtility.UrlEncode` | `a+b%26%3Cc%3E%22%C3%A9%27` |
| `WebUtility.HtmlEncode` | `a b&amp;&lt;c&gt;&quot;&#233;&#39;` |
| `HtmlEncoder.Default.Encode` | `a b&amp;&lt;c&gt;&quot;&#xE9;&#x27;` |
| `JavaScriptEncoder.Default.Encode` | `a b\u0026\u003Cc\u003E\u0022\u00E9\u0027` |

`Uri.EscapeDataString` — для части URL (параметр, сегмент пути), `WebUtility.UrlEncode` — для форм (`application/x-www-form-urlencoded`, пробел как `+`). В SQL строки не экранируют, а передают параметрами. Защита от XSS подробно — в [треке безопасности приложений](../../../application-security/modules/03-xss/overview.ru.md).

## Лучшие практики

- Передавайте `StringComparison` и `IFormatProvider` в каждый вызов, где они есть. Включите анализаторы CA1305, CA1307, CA1309, CA1310 и CA1311.
- Ключи, идентификаторы, пути, протоколы — порядковое сравнение; текст для человека — культура пользователя.
- Данные для машин — `CultureInfo.InvariantCulture` и формат `O` для дат.
- Шаблоны регулярных выражений — `[GeneratedRegex]` с таймаутом; недоверенные — `NonBacktracking`.
- Горячий путь разбора — span, `SearchValues`, альтернативный поиск в словаре; строку создавайте, только когда её нужно сохранить.
- Нормализуйте Unicode на входе в систему, обрезайте текст для показа по графемам.
- UTF-8 без BOM для всего, что пишете; строгий декодер на границе системы.

## Частые ошибки

| Ошибка | Последствие | Исправление |
|---|---|---|
| `s.IndexOf("x")` без `StringComparison` | лингвистический поиск: медленно, игнорирует `\0` и мягкий перенос | `IndexOf("x", StringComparison.Ordinal)` |
| `a.ToLower() == b.ToLower()` | 2 лишние строки, турецкая «I» | `string.Equals(a, b, OrdinalIgnoreCase)` |
| `double.Parse(s)` | в ru-RU исключение, в tr-TR — неверное число | `double.Parse(s, CultureInfo.InvariantCulture)` |
| `new Regex(p)` в цикле | 8 мкс на создание каждый раз | `[GeneratedRegex]` или поле `static readonly` |
| `\d` для проверки формата | пропускает цифры других алфавитов | `[0-9]` |
| `new StreamWriter(path, false, Encoding.UTF8)` | BOM в начале файла | без параметра или `new UTF8Encoding(false)` |
| `s.Substring(0, n)` для показа | разрезанная суррогатная пара или графема | `StringInfo.GetNextTextElementLength` |
| `string.GetHashCode()` в файле или базе | другое значение в следующем запуске | стабильный хеш (`XxHash64`, SHA-256) |

## Сравнение с другими треками

| Вопрос | C# / .NET | Python | JavaScript | Go | Rust |
|---|---|---|---|---|---|
| Внутреннее представление | UTF-16 | Unicode (PEP 393: 1, 2 или 4 байта на символ) | UTF-16 | байты, обычно UTF-8 | UTF-8, гарантированно корректный |
| `len` / `Length` считает | `char` | кодовые точки | кодовые единицы UTF-16 | байты | байты |
| Изменяемость | неизменяема | неизменяема | неизменяема | неизменяема | `String` изменяема, `&str` нет |
| Сборка | `StringBuilder` | `"".join(list)` | массив и `join` | `strings.Builder` | `String::push_str` |
| Регулярные выражения | с возвратом + `NonBacktracking` | с возвратом (`re`) | с возвратом | RE2, линейные | линейные (`regex`) |

Подробнее: [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md), [Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md), [Rust](../../../rust/modules/04-collections-and-strings/overview.ru.md), [Python](../../../python/modules/02-types-and-data-structures/overview.ru.md).

## Связанные материалы

- Назад: [базовая теория](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Рядом: [12a · Span и Memory](../12a-span-and-memory/advanced.ru.md), [06a · Справочник коллекций](../06a-collections-catalog/advanced.ru.md), [19 · Производительность](../19-performance/overview.ru.md)
- Без привязки к языку: [Строковые алгоритмы](../../../algorithms/modules/13-string-algorithms/overview.ru.md), [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)

## Источники

- [Behavior changes when comparing strings on .NET 5+](https://learn.microsoft.com/dotnet/standard/base-types/string-comparison-net-5-plus)
- [CompareOptions enum](https://learn.microsoft.com/dotnet/api/system.globalization.compareoptions)
- [String interpolation handlers](https://learn.microsoft.com/dotnet/csharp/advanced-topics/performance/interpolated-string-handler)
- [SearchValues class](https://learn.microsoft.com/dotnet/api/system.buffers.searchvalues)
- [Introduction to character encoding: Rune, grapheme clusters](https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction)
- [Backtracking in regular expressions](https://learn.microsoft.com/dotnet/standard/base-types/backtracking-in-regular-expressions)
- [Best practices for regular expressions](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-regex)
- [Regular expression options](https://learn.microsoft.com/dotnet/standard/base-types/regular-expression-options)

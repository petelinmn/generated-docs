---
title: "Строки и текст в .NET: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span, string-interning, icu]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Строки и текст в .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md), [12 · Память и GC](../12-memory-and-gc/basics.ru.md) · **Время:** ~4 ч

Как устроены `string`, `StringBuilder`, обработчики интерполяции, хеш-коды, глобализация и движки регулярных выражений; сколько стоит каждая операция; полный справочник API и форматов; подвохи с проверенным выводом; вопросы с собеседований. Все числа получены на .NET 11.0.1, x64, Windows 11, сборка Release.

## Под капотом

### Устройство `string`

`string` — один из двух типов CLR переменной длины (второй — массив). У объекта два поля экземпляра:

```csharp
private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

public static string[] Fields(Type t) =>
    t.GetFields(Instance).Select(f => $"{f.FieldType.Name} {f.Name}").ToArray();
```

Для `typeof(string)` метод возвращает `["Int32 _stringLength", "Char _firstChar"]`. Символы лежат сразу за `_firstChar` в том же объекте, а за последним символом всегда стоит `'\0'`. Терминатор нужен для взаимодействия с нативным кодом: `fixed (char* p = s)` даёт строку, которую можно передать в C-функцию.

| Часть объекта (64 бит) | Байт |
|---|---|
| заголовок объекта (object header) | 8 |
| указатель на таблицу методов (MethodTable) | 8 |
| `_stringLength` | 4 |
| символы, `2 × Length` | 2n |
| терминатор `'\0'` | 2 |
| выравнивание до 8 | 0–6 |

```csharp
// Bytes allocated for one string of n chars on 64-bit.
public static long StringSize(int n)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    string s = new('a', n);
    long after = GC.GetAllocatedBytesForCurrentThread();
    GC.KeepAlive(s);
    return after - before;
}
```

| `Length` | Выделено байт |
|---|---|
| 0 | 0 — `new string('a', 0)` возвращает синглтон `string.Empty` |
| 1 | 24 |
| 3 | 32 |
| 10 | 48 |
| 100 | 224 |

Формула: `22 + 2n`, округлённое вверх до 8. Максимальная длина строки — `0x3FFFFFDF` (1 073 741 791) символов: при попытке создать строку длиннее runtime бросает `OutOfMemoryException`.

### Интернирование и замороженная куча

Каждый литерал в сборке при первой загрузке инструкцией `ldstr` попадает в **пул интернирования** (intern pool): одинаковые литералы во всём процессе — один объект. Строки, созданные во время выполнения, в пул не попадают, пока их не передать в `string.Intern`:

```csharp
public static (bool Literal, bool Runtime, bool Interned) Interning(string prefix)
{
    string literal = "hello";
    string runtime = prefix + "lo";
    return (ReferenceEquals(literal, "hel" + "lo"),
            ReferenceEquals(literal, runtime),
            ReferenceEquals(literal, string.Intern(runtime)));
}
```

Результат для `prefix = "hel"` — `(True, False, True)`: константа `"hel" + "lo"` склеена компилятором, конкатенация во время выполнения дала новый объект, `string.Intern` вернул литерал из пула. Пул не очищается до конца процесса, поэтому интернировать пользовательский ввод опасно: это утечка памяти. Базовое объяснение — в [модуле 02](../02-types-and-variables/expert.ru.md#интернирование-строк).

Начиная с .NET 8 литералы размещаются в **замороженной куче** (frozen, non-GC heap): сборщик мусора их не перемещает и не просматривает. `GC.GetGeneration("литерал")` возвращает `int.MaxValue`, а для строки, созданной во время выполнения, — `0`. Поэтому JIT может вставить адрес литерала прямо в машинный код.

### `StringBuilder`: связный список блоков

У `StringBuilder` нет одного большого массива. Это связный список блоков (chunks), и объект ссылается на **последний** блок:

| Поле | Назначение |
|---|---|
| `m_ChunkChars` | символы текущего блока |
| `m_ChunkPrevious` | предыдущий блок |
| `m_ChunkLength` | сколько символов занято в блоке |
| `m_ChunkOffset` | сколько символов во всех предыдущих блоках |
| `m_MaxCapacity` | предельная длина (по умолчанию `int.MaxValue`) |

Когда блок заполнен, создаётся новый, размером с текущую длину, но не больше 8 000 символов. Старые символы **не копируются**: в этом главное отличие от `List<T>`.

```csharp
public static (int Chunks, int Capacity) Chunks(int appends)
{
    var sb = new StringBuilder();
    for (int i = 0; i < appends; i++) sb.Append('x');
    int n = 0;
    foreach (ReadOnlyMemory<char> _ in sb.GetChunks()) n++;
    return (n, sb.Capacity);
}
```

| Добавлено символов | Блоков | `Capacity` |
|---|---|---|
| 16 | 1 | 16 |
| 17 | 2 | 32 |
| 100 | 4 | 128 |
| 10 000 | 11 | 16 192 |
| 100 000 | 22 | 104 192 |

Следствия:

- `Append` — амортизированно O(1) без копирования накопленного;
- `ToString()` копирует все блоки в новую строку — один раз;
- индексатор `sb[i]` и `Insert` идут по списку от последнего блока: в цикле по всем символам получается O(n × число блоков). Для чтения используйте `GetChunks()`;
- начальная ёмкость (`new StringBuilder(capacity)`) задаёт размер первого блока, и при известной длине блок будет ровно один.

### Обработчики интерполяции

C# 10 переписывает интерполяцию в вызовы **обработчика** (handler). Если все подстановки — строки, компилятор генерирует `string.Concat`. Иначе `$"{user}: {count} items"` превращается примерно в такой код:

```csharp
var h = new DefaultInterpolatedStringHandler(literalLength: 8, formattedCount: 2);
h.AppendFormatted(user);
h.AppendLiteral(": ");
h.AppendFormatted(count);
h.AppendLiteral(" items");
string s = h.ToStringAndClear();
```

`DefaultInterpolatedStringHandler` — это `ref struct`. Буфер он берёт из `ArrayPool<char>.Shared`, а `AppendFormatted<T>` вызывает `ISpanFormattable.TryFormat` и пишет прямо в буфер, поэтому значимые типы не упаковываются (boxing). Метод может объявить свой обработчик атрибутом `[InterpolatedStringHandler]`. Так устроены:

| Получатель | Обработчик | Эффект |
|---|---|---|
| `string` | `DefaultInterpolatedStringHandler` | одна строка, без упаковки |
| `StringBuilder.Append($"…")` | `AppendInterpolatedStringHandler` | пишет в блоки, без промежуточной строки |
| `span.TryWrite($"…")` | `TryWriteInterpolatedStringHandler` | пишет в чужой буфер, без выделений |
| `string.Create(provider, $"…")` | `DefaultInterpolatedStringHandler` с провайдером | культура для всех подстановок |
| `Debug.Assert(cond, $"…")` | `AssertInterpolatedStringHandler` | строка не собирается, если условие истинно |
| `ILogger.LogInformation($"…")` | **нет** | строка собирается всегда; для логов — шаблон и `LoggerMessage` |

Обработчик может получить параметр-флаг (`out bool shouldAppend`) и пропустить форматирование вовсе: так работает `Debug.Assert`. Свой обработчик стоит писать для логирования и трассировки, где сообщение часто не нужно.

### Хеш-коды

`string.GetHashCode()` вычисляет хеш Marvin с **ключом, случайным для каждого процесса**: два запуска одной программы дали для `"abc"` значения `-257651758` и `-963738300`. Это защита от атак на хеш-таблицы, когда злоумышленник подбирает ключи с одинаковым хешем (hash flooding). Хеш строки нельзя сохранять в файл или базу и нельзя передавать в другой процесс.

`Dictionary<string, T>` с компаратором по умолчанию начинает с **нерандомизированного** быстрого хеша и переключается на Marvin, если длина цепочки коллизий превысила 100. Для `OrdinalIgnoreCase` хеш вычисляется с приведением регистра без выделений памяти:

```csharp
// Randomized per process: never persist string.GetHashCode().
public static bool HashIgnoresCase() =>
    string.GetHashCode("Key", StringComparison.OrdinalIgnoreCase) ==
    StringComparer.OrdinalIgnoreCase.GetHashCode("KEY");
```

Результат — `True`: `string.GetHashCode(s, comparison)` и `StringComparer.GetHashCode` согласованы. Хеш для культурных компараторов вычисляется через ключ сортировки (sort key) и стоит в 12 раз дороже (549 нс против 45 нс для строки из 43 символов).

### Глобализация: ICU и NLS

Лингвистические операции (`CompareInfo`, `ToUpper` с культурой, `TextInfo`) .NET выполняет не сам, а через библиотеку ОС:

| Платформа | Библиотека |
|---|---|
| Linux, macOS, Android, iOS | ICU (International Components for Unicode) |
| Windows 10 1903+ и Windows 11, .NET 5+ | ICU, встроенная в Windows (`icu.dll`) |
| Windows, ранние версии или переключатель `System.Globalization.UseNls=true` | NLS (National Language Support) |
| режим `InvariantGlobalization=true` | ничего: все культуры ведут себя как инвариантная, сравнения порядковые |

Из-за этого результаты лингвистических операций **зависят от ОС и версии ICU**. Пример: в ICU `"abc".IndexOf("\0")` возвращает `0`, потому что `\0` для ICU — игнорируемый символ. Порядковые операции от платформы не зависят. Режим `InvariantGlobalization` уменьшает размер приложения (ICU не нужна, удобно для контейнеров), но `CultureInfo.GetCultureInfo("ru-RU")` в нём по умолчанию бросает `CultureNotFoundException`. С `PredefinedCulturesOnly=false` вызов возвращает культуру с инвариантными данными: имя `ru-RU`, а десятичный разделитель — точка.

Лингвистические результаты в этом модуле получены с ICU в Windows 11. Запуск того же кода с NLS (переменная окружения `DOTNET_SYSTEM_GLOBALIZATION_USENLS=1`) дал другие ответы: `string.Compare("Straße", "Strasse", de-DE)` вернул `0` вместо `1`, а `"abc".IndexOf("\0")` — `-1` вместо `0`. Мягкий перенос и `IgnoreSymbols` в обоих режимах вели себя одинаково.

### Регулярные выражения: от шаблона к коду

Все движки начинают одинаково: парсер строит дерево `RegexNode`, оптимизатор его упрощает. Оптимизатор, например, делает квантификаторы атомарными, если возврат в них ничего не изменит (`\d+:` — после цифр двоеточие, вернуть цифру нечего), выносит общие префиксы веток и находит строку, с которой обязано начинаться совпадение. Дальше дерево исполняется по-разному:

| Движок | Во что превращается дерево | Поиск начала совпадения |
|---|---|---|
| интерпретатор | массив кодов операций для `RegexInterpreter` | векторизованный `IndexOf` по обязательному префиксу или набору первых символов |
| `Compiled` | IL через `DynamicMethod`, затем JIT | то же, в сгенерированном коде |
| `[GeneratedRegex]` | исходный код C# в `partial`-классе, виден в IDE | то же, часто через `SearchValues` |
| `NonBacktracking` | символьный автомат на производных регулярных выражений, состояния DFA строятся лениво | при слишком большом DFA переходит на NFA, время остаётся линейным |

Движки с возвратом (первые три) поддерживают весь синтаксис, но в худшем случае экспоненциальны. `NonBacktracking` гарантирует время O(длина ввода × размер шаблона), но не поддерживает обратные ссылки, просмотр вперёд и назад, атомарные группы, условные выражения и `RightToLeft`. При таком шаблоне конструктор бросает `NotSupportedException`.

### Векторизация и `SearchValues`

`IndexOf(char)`, порядковый `IndexOf(string)`, `SequenceEqual`, перекодирование ASCII-текста в UTF-8 обрабатывают по 16–64 байта за инструкцию (`Vector128`, `Vector256`, `Vector512`). Поэтому порядковый поиск подстроки в 1 100 символах занимает 104 нс, а лингвистический, который вызывает ICU, — 2 008 нс.

`SearchValues.Create` выбирает реализацию под набор:

- один символ — `Any1CharPackedSearchValues`, непрерывный диапазон (`"abc"`, `a`–`z`) — `RangeCharSearchValues`: векторное сравнение;
- набор ASCII-символов — `AsciiCharSearchValues`, битовая карта на 128 бит с проверкой 16–32 символов за раз;
- не-ASCII символы — `ProbabilisticCharSearchValues` (с быстрым путём для ASCII, если в наборе он есть), вероятностная карта (probabilistic map) с точной проверкой кандидатов;
- одна строка — `SingleStringSearchValuesPackedThreeChars`: векторный поиск по трём символам образца;
- несколько ASCII-строк от трёх символов — векторный алгоритм Teddy (`AsciiStringSearchValuesTeddy…`), в том числе для `OrdinalIgnoreCase`; не-ASCII строки, очень короткие строки или сотни строк — автомат Ахо — Корасик (`StringSearchValuesAhoCorasick`).

Имена типов получены через `GetType().Name` на .NET 11.0.1. Это внутренние типы среды, и выбор может меняться между версиями.

### Стоимость

Замеры: цикл из 300 тысяч – 10 миллионов вызовов после прогрева, время и выделенная память на один вызов.

| Операция | Время | Выделено |
|---|---|---|
| `+=` в цикле, 1 000 / 10 000 / 50 000 символов | 0,53 / 5,9 / 234 мс | 1 МБ / 100 МБ / 2,5 ГБ |
| `StringBuilder`, 1 000 / 10 000 / 50 000 символов | 11 / 17 / 142 мкс | 4,6 / 53 / 214 КБ |
| `string.Format(inv, "{0}: {1} items at {2}", …)` | 415 нс | 112 Б |
| то же через `CompositeFormat` | 139 нс | 64 Б |
| `string.Create(inv, $"…")` | 136 нс | 64 Б |
| `Equals`, 43 символа: `Ordinal` / `OrdinalIgnoreCase` / `InvariantCultureIgnoreCase` | 12 / 16 / 328 нс | 0 |
| `a.ToUpperInvariant() == b.ToUpperInvariant()` | 97 нс | 112 Б |
| `IndexOf("needle")` в 1 100 символах: культура / `Ordinal` / `OrdinalIgnoreCase` | 2 008 / 104 / 117 нс | 0 |
| `string.Split(',')` + `int.Parse`, 8 полей | 250 нс | 344 Б |
| `span.Split(',')` + `int.Parse`, 8 полей | 258 нс | 0 |
| `Substring` + `int.Parse` / срез span + `int.Parse` | 28 / 24 нс | 32 / 0 Б |
| `Regex.IsMatch` (дата в 60 символах): интерпретатор / `Compiled` / генератор / `NonBacktracking` | 152 / 65 / 115 / 267 нс | 0 |
| создание `Regex`: интерпретатор / `Compiled` / `NonBacktracking` | 8 мкс / 2,3 мс / 187 мкс | 3,7 / 13,7 / 198 КБ |
| `Match` с группами | 144 нс | 208 Б |
| `UTF8.GetBytes`: 1 200 символов ASCII / 1 100 кириллицы | 82 / 942 нс | 0 |
| `GetHashCode`, 43 символа: `Ordinal` / `OrdinalIgnoreCase` / `InvariantCultureIgnoreCase` | 39 / 45 / 549 нс | 0 |

Главные выводы: лингвистические операции в 10–20 раз дороже порядковых; создание `Regex` стоит больше тысячи вызовов `IsMatch`; квадратичная конкатенация становится катастрофой уже на десятках тысяч символов.

## Справочник

### Методы `string` по группам

| Группа | Методы | Выделяет новую строку |
|---|---|---|
| создание | `new string(char, n)`, `new string(ReadOnlySpan<char>)`, `string.Create`, `string.Concat`, `string.Join`, `string.Format`, `string.Copy` (устарел) | да |
| проверка | `IsNullOrEmpty`, `IsNullOrWhiteSpace`, `IsNormalized`, `Length` | нет |
| сравнение | `Equals`, `Compare`, `CompareOrdinal`, `CompareTo`, `==` | нет |
| поиск | `Contains`, `IndexOf`, `IndexOfAny`, `LastIndexOf`, `LastIndexOfAny`, `StartsWith`, `EndsWith` | нет |
| извлечение | `Substring`, `Split`, индексатор `s[i]`, диапазон `s[a..b]` | да, кроме индексатора |
| изменение | `Replace`, `Insert`, `Remove`, `Trim`, `TrimStart`, `TrimEnd`, `PadLeft`, `PadRight`, `ToUpper`, `ToLower`, `Normalize`, `ReplaceLineEndings` | да; если менять нечего — возвращают тот же объект |
| перебор | `GetEnumerator` (`char`), `EnumerateRunes`, `AsSpan().EnumerateLines()` | нет |
| копирование | `CopyTo`, `TryCopyTo`, `ToCharArray`, `AsSpan`, `AsMemory` | `ToCharArray` — массив |
| интернирование | `string.Intern`, `string.IsInterned` | нет |

Диапазон `s[1..3]` для строки вызывает `Substring` и выделяет память (кроме диапазона на всю строку: `s[0..]` возвращает тот же объект); для span — это срез без выделения.

### `CompareOptions`

| Флаг | Что игнорирует или меняет |
|---|---|
| `None` | обычное лингвистическое сравнение |
| `IgnoreCase` | регистр |
| `IgnoreNonSpace` | диакритику: `é` = `e` |
| `IgnoreSymbols` | пробелы, знаки препинания, символы: `a-b` = `ab` |
| `IgnoreKanaType` | хирагану и катакану |
| `IgnoreWidth` | полноширинные и обычные символы |
| `NumericOrdering` (.NET 10) | цифры сравниваются как числа |
| `StringSort` | дефис и апостроф сортируются как символы, а не игнорируются |
| `Ordinal`, `OrdinalIgnoreCase` | порядковое сравнение; нельзя сочетать с другими флагами |

`CompareInfo` культуры даёт полный набор лингвистических операций с этими флагами: `Compare`, `IndexOf`, `IsPrefix`, `IsSuffix`, `GetSortKey`, `GetHashCode`.

### Стандартные форматы чисел

| Спецификатор | Пример для `1234.567` или `42`, инвариантная культура | Типы |
|---|---|---|
| `C` | `¤1,234.57` | все числа |
| `D5` | `00042` | целые |
| `E2` | `1.23E+003` | все числа |
| `F2` | `1234.57` | все числа |
| `G` | `1234.567` | все числа |
| `N2` | `1,234.57` | все числа |
| `P1` | `0.256` → `25.6 %` | все числа |
| `R` | точное круговое представление | `double`, `float`, `BigInteger` |
| `X4` | `002A` | целые |
| `B8` (.NET 8) | `00101010` | целые |

Кроме стандартных, есть пользовательские форматы: `0`, `#`, `.`, `,`, `%`, `‰`, `E0`, `;` для разных форматов положительных и отрицательных значений. Форматы дат: `d`, `D`, `f`, `F`, `g`, `G`, `M`, `O`, `R`, `s`, `t`, `T`, `u`, `U`, `Y` и пользовательские (`yyyy-MM-dd`) — подробно в [модуле 09a](../09a-date-and-time/advanced.ru.md).

### Исключения

| Ситуация | Исключение | Сообщение (.NET 11) |
|---|---|---|
| `"abc".Substring(2, 5)` | `ArgumentOutOfRangeException` | Index and length must refer to a location within the string. |
| `string.Format("{1}", "a")` | `FormatException` | Index (zero based) must be greater than or equal to zero and less than the size of the argument list. |
| `string.Format("{", "a")` | `FormatException` | Input string was not in a correct format. Failure to parse near offset 1. Format item ends prematurely. |
| `int.Parse("12a")` | `FormatException` | The input string '12a' was not in a correct format. |
| `int.Parse("99999999999")` | `OverflowException` | Value was either too large or too small for an Int32. |
| `5.ToString("Q")` | `FormatException` | Format specifier was invalid. |
| `new Regex("(")` | `RegexParseException` (наследник `ArgumentException`) | Invalid pattern '(' at offset 1. Not enough )'s. |
| `NonBacktracking` с `\1` или `(?=…)` | `NotSupportedException` | RegexOptions.NonBacktracking is not supported in conjunction with expressions containing: 'backreference (\ number)'. |
| превышен таймаут `Regex` | `RegexMatchTimeoutException` | — |
| строгий UTF-8, недопустимые байты | `DecoderFallbackException` | — |
| строгий UTF-8, непарный суррогат | `EncoderFallbackException` | Unable to translate Unicode character \\uD83D at index 0 to specified code page. |
| `Convert.FromBase64String("abc")` | `FormatException` | The input is not a valid Base-64 string… |
| `CultureInfo.GetCultureInfo("not a culture!")` | `CultureNotFoundException` | Culture is not supported. |
| `new StringBuilder(4, 4).Append("hello")` | `ArgumentOutOfRangeException` | The length cannot be greater than the capacity. |

### Версии

| Возможность | Версия |
|---|---|
| `Rune`, `EnumerateRunes` | .NET Core 3.0 |
| ICU в Windows, `StringInfo` по расширенным графемам, `Encoding.Latin1`, `Convert.ToHexString` | .NET 5 |
| обработчики интерполяции, `string.Create(provider, …)`, `EnumerateLines`, `ReplaceLineEndings`, `TryWrite` | C# 10 / .NET 6 |
| `[GeneratedRegex]`, `NonBacktracking`, `EnumerateMatches`, `Regex.Count`, `char.IsAsciiDigit` | .NET 7 |
| raw-литералы, `u8`-литералы | C# 11 |
| `SearchValues<char>`, `CompositeFormat`, `Ascii`, `IUtf8SpanFormattable`, формат `B` | .NET 8 |
| `SearchValues<string>`, `Split` и `SplitAny` для span, `GetAlternateLookup`, `Base64Url`, `ToHexStringLower`, `[GeneratedRegex]` на свойстве | .NET 9 / C# 13 |
| `CompareOptions.NumericOrdering` | .NET 10 |

## Подвохи

### `IndexOf` находит то, чего `Contains` не видит

```csharp
string s = "a\u00ADb";                // soft hyphen inside
Console.WriteLine(s.IndexOf("ab"));   // 0
Console.WriteLine(s.Contains("ab"));  // False
```

`IndexOf(string)` лингвистический и игнорирует мягкий перенос, `Contains(string)` порядковый. Код вида `if (s.IndexOf(x) >= 0) s.Replace(x, …)` ничего не заменит: `Replace` тоже порядковый.

### Пустой символ находится везде

```csharp
Console.WriteLine("abc".IndexOf("\0"));                            // 0
Console.WriteLine("abc".IndexOf("\0", StringComparison.Ordinal));  // -1
```

Для ICU `\0` — игнорируемый символ, и строка из одного игнорируемого символа совпадает с пустой строкой в позиции 0.

### В tr-TR «1.5» — это 15

```csharp
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
double.TryParse("1.5", out double d);   // true, d = 15
```

В турецкой культуре точка — разделитель групп, и `NumberStyles.Float | AllowThousands` по умолчанию её принимает. В ru-RU тот же вызов вернёт `false`. Обе ошибки исчезают с `CultureInfo.InvariantCulture`.

### `ß` не равна `SS`

```csharp
"ß".ToUpperInvariant();                                              // "ß"
string.Equals("Straße", "STRASSE", StringComparison.OrdinalIgnoreCase);         // False
string.Compare("Straße", "Strasse", CultureInfo.GetCultureInfo("de-DE"),
    CompareOptions.None);                                            // 1
```

.NET использует простое сопоставление регистра: один символ — один символ. `ß` → `SS` удлиняет строку и в него не входит. С ICU и лингвистическое сравнение считает `ß` и `ss` разными; с NLS они равны.

### Конкатенация и интерполяция берут текущую культуру

```csharp
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
Console.WriteLine("x" + 1.5);   // x1,5
Console.WriteLine($"{1.5}");    // 1,5
```

`+` с числом вызывает `ToString()` без провайдера. В JSON, SQL, CSV такой текст ломает разбор. `FormattableString.Invariant($"…")` или `string.Create(CultureInfo.InvariantCulture, $"…")` решают проблему.

### Половина суррогатной пары

```csharp
string half = "😀".Substring(0, 1);
Console.WriteLine(Encoding.UTF8.GetBytes(half).Length); // 3: EF BF BD, U+FFFD
```

Обрезанный эмодзи превращается в символ замены при записи. Строгий кодировщик бросит `EncoderFallbackException`.

### Сравнение строк как `object`

```csharp
object a = "ab";
object b = new string("ab");
Console.WriteLine(a == b);       // False: reference comparison
Console.WriteLine(a.Equals(b));  // True
```

`==` для `string` — перегруженный оператор, он выбирается по статическому типу. У `object` оператор сравнивает ссылки. Так ошибаются в обобщённом коде без ограничений и в `Dictionary<string, object>`. Компилятор предупреждает CS0252/CS0253, только если одна сторона статически `string`.

### `ToTitleCase` не трогает слова целиком из заглавных

```csharp
CultureInfo.GetCultureInfo("en-US").TextInfo.ToTitleCase("hello WORLD von"); // "Hello WORLD Von"
```

Слова из заглавных букв считаются аббревиатурами и не меняются. Сначала `ToLower(culture)`, если это не нужно.

### `Encoding.UTF8` пишет BOM

`File.WriteAllText(path, "hi", Encoding.UTF8)` создаёт файл из 5 байт, а `File.WriteAllText(path, "hi")` — из 2. Свойство `Encoding.UTF8` возвращает `UTF8Encoding(true)`. Его стоит указывать только там, где BOM нужен, например для CSV, который откроют в Excel.

### `\d` принимает арабские цифры

`Regex.IsMatch("١٢٣", @"^\d+$")` — `True`, а `int.Parse("١٢٣", CultureInfo.InvariantCulture)` бросает `FormatException`. Проверка и разбор расходятся. Берите `[0-9]`.

### `null` в конкатенации

`string.Concat(null, "a")` даёт `"a"`, `$"{(string?)null}x"` — `"x"`, а `string.Join(",", (string[])null!)` бросает `ArgumentNullException`. `null` внутри строки молча превращается в пустоту, и ошибка в данных не видна.

## Чек-лист code review

1. У каждого `Equals`, `IndexOf`, `StartsWith`, `EndsWith`, `Compare`, `ToUpper`, `ToLower` есть `StringComparison` или культура; ключи и идентификаторы — порядковые.
2. `Parse`, `TryParse`, `ToString`, интерполяция и `+` с числами и датами для машинных данных — с `CultureInfo.InvariantCulture`.
3. Нет `+=` в цикле; `StringBuilder` получает ёмкость, если длина известна.
4. `Regex` создаётся один раз (`[GeneratedRegex]` или `static readonly`), для внешнего ввода задан таймаут, пользовательский ввод в шаблоне — через `Regex.Escape`.
5. Обрезка и подсчёт символов для показа — по графемам, а не по `Length`.
6. Кодировка указана явно там, где важна; нет случайного BOM; на границе системы строгий декодер.
7. `string.GetHashCode()` не сохраняется и не передаётся между процессами.

### Пример ревью

Задача: разобрать файл настроек `ключ = число`, ключи без учёта регистра, строки `#` — комментарии.

```csharp
public static class ConfigParser
{
    public static Dictionary<string, double> Parse(string text)
    {
        var result = new Dictionary<string, double>();
        foreach (var line in text.Split('\n'))
        {
            if (line.Trim() == "" || line.StartsWith("#")) continue;
            var parts = line.Split('=');
            var key = parts[0].Trim().ToLower();
            var value = double.Parse(parts[1].Trim());
            if (new Regex(@"^\w+$").IsMatch(key))
                result[key] = value;
        }
        return result;
    }

    public static string Dump(Dictionary<string, double> settings)
    {
        string s = "";
        foreach (var kv in settings) s += kv.Key + "=" + kv.Value + "\n";
        return s;
    }
}
```

Замечания ревьюера:

1. **`ToLower()` по текущей культуре.** На машине с tr-TR ключ `ID` превращается в `ıd`, и `settings["id"]` не находится. Нужен словарь с `StringComparer.OrdinalIgnoreCase`, без смены регистра.
2. **`double.Parse` без культуры.** Для `ID = 1.5` в tr-TR получается `15`, в ru-RU — `FormatException`. Нужен `CultureInfo.InvariantCulture`.
3. **`\w` принимает любые буквы**, в том числе `ı`, поэтому испорченный ключ проходит проверку. Нужен `[A-Za-z0-9_]`.
4. **`new Regex` на каждой строке** — около 8 мкс на создание. Нужен `[GeneratedRegex]`.
5. **Строка без `=`** даёт `IndexOutOfRangeException` без указания строки. `Split('=')` к тому же режет значение, если в нём есть `=`. Нужны `IndexOf('=')` и понятный `FormatException`.
6. **`StartsWith("#")` со строкой** — лингвистическое сравнение. Нужен `StartsWith('#')`.
7. **`Dump`**: `+=` в цикле и `kv.Value` по текущей культуре — в tr-TR файл записывается как `ıd=15`.

Запуск на `"# limits\r\nID = 1.5\r\nTimeout=30\r\n"`:

| Культура | Исходный код | Исправленный код |
|---|---|---|
| en-US | ключи `id, timeout`, `Dump`: `id=1.5;timeout=30;` | `ID=1.5;Timeout=30;` |
| tr-TR | ключи `ıd, timeout`, `id` не найден, `Dump`: `ıd=15;timeout=30;` | `ID=1.5;Timeout=30;` |
| ru-RU | `FormatException: The input string '1.5' was not in a correct format.` | `ID=1.5;Timeout=30;` |

Исправленный код:

```csharp
public static partial class ConfigParser
{
    [GeneratedRegex("^[A-Za-z0-9_]+$")]
    private static partial Regex KeyPattern { get; }

    public static Dictionary<string, double> Parse(string text)
    {
        var result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (ReadOnlySpan<char> raw in text.AsSpan().EnumerateLines())
        {
            ReadOnlySpan<char> line = raw.Trim();
            if (line.IsEmpty || line.StartsWith('#')) continue;
            int eq = line.IndexOf('=');
            if (eq < 0) throw new FormatException($"Missing '=' in '{line}'.");
            ReadOnlySpan<char> key = line[..eq].Trim();
            if (!KeyPattern.IsMatch(key)) throw new FormatException($"Bad key '{key}'.");
            result[key.ToString()] = double.Parse(line[(eq + 1)..].Trim(), CultureInfo.InvariantCulture);
        }
        return result;
    }

    public static string Dump(Dictionary<string, double> settings)
    {
        var sb = new StringBuilder();
        foreach (var (key, value) in settings)
            sb.Append(CultureInfo.InvariantCulture, $"{key}={value}\n");
        return sb.ToString();
    }
}
```

Для строки без `=` исправленный код бросает `FormatException: Missing '=' in 'novalue'.`, а исходный — `IndexOutOfRangeException`.

## Компромиссы и альтернативы

| Выбор | За | Против |
|---|---|---|
| `string` против `ReadOnlySpan<char>` | `string` можно хранить, передавать в `async`, класть в коллекции | span без выделений, но только на стеке и не через `await` |
| UTF-16 `string` против байтов UTF-8 | весь API .NET работает со `string` | для сетевых протоколов перекодирование стоит времени; `System.Text.Json`, Kestrel и `Utf8Formatter` работают с байтами напрямую |
| `Regex` против ручного разбора | шаблон короче и читается | ручной разбор на span быстрее и не подвержен ReDoS |
| генератор кода против `Compiled` | без JIT, работает в Native AOT, создаётся мгновенно, код виден | `Compiled` может быть быстрее на некоторых шаблонах, но создаётся миллисекунды |
| `InvariantGlobalization` | меньше образ, одинаковое поведение везде | нет лингвистической сортировки и культурного форматирования |
| интернирование против своего пула | `string.Intern` — одна строка кода | пул процесса не очищается; для дедупликации ввода нужен свой словарь или `HashSet<string>` с `GetAlternateLookup` |

## Вопросы с собеседований

<details>
<summary>1. Почему строки в .NET неизменяемы и что это даёт?</summary>

Неизменяемость позволяет безопасно разделять строку между потоками без блокировок, использовать её ключом хеш-таблицы (хеш не изменится), интернировать литералы и передавать строки в API без защитного копирования. Цена — каждое «изменение» создаёт новую строку, поэтому для сборки нужен `StringBuilder`.

</details>

<details>
<summary>2. Сколько памяти занимает строка из 10 символов на x64?</summary>

48 байт: 8 — заголовок, 8 — таблица методов, 4 — длина, 20 — символы, 2 — терминатор `'\0'`, итого 42, с выравниванием до 8 — 48. Пустая строка — синглтон `string.Empty`, новая память не выделяется.

</details>

<details>
<summary>3. Чем `StringComparison.Ordinal` отличается от `InvariantCulture`?</summary>

`Ordinal` сравнивает числовые коды `char`: быстро и не зависит от ОС. `InvariantCulture` — лингвистическое сравнение по правилам инвариантной культуры через ICU: учитывает игнорируемые символы, порядок «a, A, b, B», нормализацию (`é` = `e` + U+0301). Для ключей и протоколов — `Ordinal`, для текста — культура.

</details>

<details>
<summary>4. Какие методы `string` по умолчанию зависят от культуры? (вопрос с подвохом)</summary>

`IndexOf(string)`, `LastIndexOf(string)`, `StartsWith(string)`, `EndsWith(string)`, `Compare`, `CompareTo`, `ToUpper()`, `ToLower()`, а также сортировка строк по умолчанию (`Order`, `Array.Sort`, `SortedSet<string>`). Подвох: `Contains(string)`, `Replace`, `Equals` и `==` — порядковые. Поэтому `IndexOf` и `Contains` могут дать противоречивые ответы.

</details>

<details>
<summary>5. Что такое турецкая проблема «I»?</summary>

В турецком алфавите `i` в верхнем регистре — `İ`, а `I` в нижнем — `ı`. Код, который приводит ключи к одному регистру через `ToUpper()`/`ToLower()` по текущей культуре, на турецкой машине получает другие ключи: `"file".ToUpper()` = `"FİLE"`. Решение — порядковое сравнение без учёта регистра или `ToUpperInvariant()`.

</details>

<details>
<summary>6. Почему `+=` в цикле медленный, а `a + b + c` — нет?</summary>

`+=` в цикле на каждой итерации копирует всю накопленную строку: O(n²) символов, на 50 000 символов — 2,5 ГБ выделений. `a + b + c` в одном выражении компилятор превращает в один вызов `string.Concat(a, b, c)`, который сразу выделяет строку нужной длины.

</details>

<details>
<summary>7. Как устроен `StringBuilder` и почему `sb[i]` в цикле может быть медленным?</summary>

`StringBuilder` — связный список блоков от последнего к первому, блок до 8 000 символов. При переполнении создаётся новый блок, старые не копируются. Индексатор ищет блок, проходя список с конца, поэтому полный перебор через `sb[i]` — O(n × число блоков). Для чтения — `GetChunks()` или `ToString()`.

</details>

<details>
<summary>8. Что делает компилятор с `$"{name}: {count}"`?</summary>

С C# 10 — создаёт `DefaultInterpolatedStringHandler` (ref struct с буфером из `ArrayPool`), вызывает `AppendLiteral` и `AppendFormatted<T>` для каждой части и `ToStringAndClear()`. Значимые типы форматируются через `ISpanFormattable.TryFormat` без упаковки. Если все подстановки — строки, генерируется `string.Concat`. Метод может принять свой обработчик (`[InterpolatedStringHandler]`), как `StringBuilder.Append` или `Debug.Assert`.

</details>

<details>
<summary>9. Чем `char`, `Rune` и графема отличаются? Сколько «символов» в 👍🏽?</summary>

`char` — кодовая единица UTF-16, `Rune` — скалярное значение Unicode (1–2 `char`), графема — видимый символ (несколько `Rune`). 👍🏽 — это 4 `char`, 2 `Rune` (знак и модификатор оттенка) и 1 графема.

</details>

<details>
<summary>10. Можно ли сохранить `string.GetHashCode()` в базу?</summary>

Нет. Хеш строки рандомизирован ключом процесса (Marvin), и в следующем запуске он другой. Это защита от hash flooding. Для стабильного хеша — `XxHash64`, `XxHash3` из `System.IO.Hashing` или криптографический хеш.

</details>

<details>
<summary>11. Чем `[GeneratedRegex]` лучше `RegexOptions.Compiled`?</summary>

Генератор создаёт код при сборке: нет затрат на создание во время выполнения (у `Compiled` — около 2 мс и JIT), работает в Native AOT и при обрезке (trimming), код виден и отлаживается, ошибки шаблона ловятся при компиляции. По скорости сопоставления они близки: в замере модуля `Compiled` был быстрее (65 нс против 115 нс), так что для горячего шаблона стоит измерить.

</details>

<details>
<summary>12. Что такое ReDoS и как от него защититься в .NET?</summary>

Отказ в обслуживании через регулярное выражение: на шаблоне с вложенными квантификаторами (`^(\w+\s?)*$`) движок с возвратом перебирает экспоненциально много вариантов. Защита: таймаут (параметр, `matchTimeoutMilliseconds` или `REGEX_DEFAULT_MATCH_TIMEOUT`), `RegexOptions.NonBacktracking` с линейным временем, шаблоны без неоднозначности, `Regex.Escape` для ввода пользователя в шаблоне.

</details>

<details>
<summary>13. Почему `Regex.IsMatch("١٢٣", @"^\d+$")` возвращает `true`?</summary>

`\d` в .NET — любая десятичная цифра Unicode (категория Nd), в том числе арабско-индийские. Для форматов нужно `[0-9]` или `RegexOptions.ECMAScript`. Аналогично `char.IsDigit` против `char.IsAsciiDigit`.

</details>

<details>
<summary>14. Зачем нужен `SearchValues` и чем он лучше `IndexOfAny(char[])`?</summary>

`SearchValues.Create` один раз анализирует набор и выбирает алгоритм: битовую карту ASCII с векторным поиском, вероятностную карту, Teddy или Ахо — Корасик для строк. `IndexOfAny(char[])` анализирует массив при каждом вызове. В замере — 59 нс против 138 нс, без выделения массива.

</details>

<details>
<summary>15. Почему результат `string.Compare(a, b, StringComparison.InvariantCulture)` может отличаться на разных машинах? (вопрос с подвохом)</summary>

Лингвистические операции выполняет библиотека ОС: ICU на Linux, macOS и современной Windows, NLS в режиме совместимости. Версии ICU отличаются данными Unicode и правилами сортировки. «Инвариантная» культура не зависит от настроек пользователя, но зависит от библиотеки. Порядковое сравнение одинаково везде.

</details>

<details>
<summary>16. Когда выбирать `ReadOnlySpan<char>` вместо `string`?</summary>

В разборе и поиске на горячем пути: срезы, `Split`, `Parse`, `EnumerateLines`, `Regex.EnumerateMatches` и альтернативный поиск в словаре работают без выделений. `string` нужен, когда значение хранится в поле или коллекции, переживает `await` или уходит в API, который принимает только `string`.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| сравнить ключи | `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` |
| словарь без регистра | `new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase)` |
| число в текст для машины | `x.ToString(CultureInfo.InvariantCulture)`, `string.Create(CultureInfo.InvariantCulture, $"…")` |
| текст в число | `double.Parse(s, CultureInfo.InvariantCulture)` |
| сборка в цикле | `StringBuilder` с ёмкостью |
| строка заданной длины | `string.Create(len, state, static (span, st) => …)` |
| разбор без выделений | `AsSpan()`, `Split`, `EnumerateLines`, `int.Parse(span, …)` |
| набор символов или слов | `static readonly SearchValues<T>` |
| длина для показа | `StringInfo.LengthInTextElements` |
| запись в файл | `File.WriteAllText(path, text)` — UTF-8 без BOM |
| шаблон | `[GeneratedRegex(…, matchTimeoutMilliseconds: …)]` |
| недоверенный шаблон | `RegexOptions.NonBacktracking` |
| байты в URL | `Base64Url.EncodeToString` |

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md)
- Самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- Рядом: [02 · Типы и переменные](../02-types-and-variables/expert.ru.md), [12 · Память и GC](../12-memory-and-gc/expert.ru.md), [12a · Span и Memory](../12a-span-and-memory/expert.ru.md), [19 · Производительность](../19-performance/expert.ru.md), [20 · Рефлексия и генераторы кода](../20-reflection-and-source-generators/overview.ru.md)
- Без привязки к языку: [Строковые алгоритмы](../../../algorithms/modules/13-string-algorithms/overview.ru.md), [XSS и кодирование вывода](../../../application-security/modules/03-xss/overview.ru.md)

## Источники

- [String class: remarks](https://learn.microsoft.com/dotnet/fundamentals/runtime-libraries/system-string)
- [Globalization and ICU](https://learn.microsoft.com/dotnet/core/extensions/globalization-icu)
- [Globalization invariant mode](https://learn.microsoft.com/dotnet/core/runtime-config/globalization)
- [Regular expression behavior: NonBacktracking](https://learn.microsoft.com/dotnet/standard/base-types/regular-expression-options#nonbacktracking-mode)
- [Explore the C# string interpolation handler tutorial](https://learn.microsoft.com/dotnet/csharp/advanced-topics/performance/interpolated-string-handler)
- [Standard numeric format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-numeric-format-strings)
- [StringBuilder source (dotnet/runtime)](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Private.CoreLib/src/System/Text/StringBuilder.cs)
- [Regular expression improvements in .NET 7](https://devblogs.microsoft.com/dotnet/regular-expression-improvements-in-dotnet-7/)

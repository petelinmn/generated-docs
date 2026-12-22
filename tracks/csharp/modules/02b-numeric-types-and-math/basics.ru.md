---
title: "Справочник чисел и математики .NET: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 02b-numeric-types-and-math
part: 1
tags: [numeric-types, integer-overflow, floating-point, decimal, rounding, parsing, random-numbers]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник чисел и математики .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Типы и переменные](../02-types-and-variables/basics.ru.md) — объявление переменных, преобразования · **Время:** ~2 ч

[Модуль 02](../02-types-and-variables/overview.ru.md) знакомит с типами. Здесь — **всё про числа**: какие типы бывают, что происходит при переполнении, почему `0.1 + 0.2 != 0.3`, как округлять деньги, разбирать строки и получать случайные числа. Продвинутые темы (`BigInteger`, обобщённая математика, биты) — в [продвинутой теории](advanced.ru.md), устройство и производительность — в [экспертной](expert.ru.md). Примеры — в [code/Examples](code/Examples/Ex01_Types.cs), тесты запускаются `dotnet test` в `code/`.

## Карта инструментов

| Задача | Инструменты |
|---|---|
| Целые числа | `byte`, `short`, `int`, `long`, `Int128`, `nint`, беззнаковые пары |
| Дробные | `float`, `double`, `Half` (двоичные), `decimal` (десятичный) |
| Огромные и особые | `BigInteger`, `Complex` |
| Контроль переполнения | `checked`, `unchecked`, `CreateChecked`, `CreateSaturating` |
| Функции | `Math`, `MathF`, `BitOperations`, статические методы типов |
| Округление | `Math.Round` с `MidpointRounding`, `Floor`, `Ceiling`, `Truncate` |
| Строка ↔ число | `Parse`, `TryParse`, `ToString`, `TryFormat`, `CultureInfo` |
| Случайные числа | `Random`, `Random.Shared`, `RandomNumberGenerator` |

## Типы и литералы

```csharp
public static (int Decimal, int Hex, int Binary, long Big) Literals()
{
    int million = 1_000_000;          // digit separators
    int hex = 0xFF;                    // hexadecimal
    int binary = 0b1010_1010;          // binary
    long big = 9_000_000_000;          // does not fit in int, so the literal is long
    return (million, hex, binary, big);
}
```

Суффикс выбирает тип литерала:

```csharp
public static string Suffixes() => string.Join(",", new object[] { 1, 1u, 1L, 1UL, 1f, 1d, 1m }.Select(o => o.GetType().Name));
```

Результат: `Int32,UInt32,Int64,UInt64,Single,Double,Decimal`.

| Тип | Размер | Диапазон | Когда брать |
|---|---|---|---|
| `byte` / `sbyte` | 1 Б | 0…255 / −128…127 | двоичные данные |
| `short` / `ushort` | 2 Б | ±32 767 / 0…65 535 | протоколы, экономия памяти в массивах |
| `int` / `uint` | 4 Б | ±2,1 млрд / 0…4,3 млрд | **по умолчанию** |
| `long` / `ulong` | 8 Б | ±9,2·10¹⁸ | идентификаторы, счётчики, время |
| `Int128` / `UInt128` | 16 Б | ±1,7·10³⁸ | криптография, огромные счётчики |
| `nint` / `nuint` | 8 Б в 64-битном процессе | по платформе | вызовы нативного кода |
| `float` / `double` | 4 / 8 Б | 3,4·10³⁸ / 1,8·10³⁰⁸ | физика, графика, статистика |
| `Half` | 2 Б | до 65 504 | машинное обучение, графика |
| `decimal` | 16 Б | 7,9·10²⁸, 28–29 цифр | деньги |

Арифметика над `byte` и `short` даёт `int`:

```csharp
public static (string Type, int Value) ByteSum()
{
    byte x = 200, y = 100;
    var z = x + y;                     // byte + byte is int
    return (z.GetType().Name, z);
}
```

`200 + 100` — это `int` со значением `300`; чтобы записать обратно в `byte`, нужно явное приведение.

## Переполнение

По умолчанию целочисленная арифметика **не проверяется** и переходит через границу:

```csharp
public static (int Wrapped, int Negated) Wrap()
{
    int max = int.MaxValue, min = int.MinValue;
    return (unchecked(max + 1), unchecked(-min));    // both silently stay at int.MinValue
}
```

`int.MaxValue + 1` даёт `int.MinValue`, и это не ошибка. В блоке или выражении `checked` то же самое бросает `OverflowException`:

```csharp
public static string Checked(int a, int b)
{
    try { return checked(a + b).ToString(); }
    catch (OverflowException) { return "overflow"; }
}
```

Отдельные случаи бросают исключение **всегда**, даже без `checked`: `Math.Abs(int.MinValue)`, `int.MinValue / -1` и `int.MinValue % -1`:

```csharp
public static (string Abs, string Divide, string Remainder) MinValue()
{
    static string Run(Func<int> f)
    {
        try { return f().ToString(); }
        catch (OverflowException) { return "overflow"; }
    }
    int min = int.MinValue, minusOne = -1;
    return (Run(() => Math.Abs(min)), Run(() => min / minusOne), Run(() => min % minusOne));
}
```

Ошибка деления на ноль зависит от типа: `int` и `decimal` бросают `DivideByZeroException`, а `double` и `float` дают `Infinity` или `NaN` без исключения.

`Enumerable.Sum` проверяет переполнение, а `Average` копит сумму в `long`:

```csharp
public static string LinqSum()
{
    try { return new[] { int.MaxValue, 1 }.Sum().ToString(); }
    catch (OverflowException) { return "overflow"; }    // Enumerable.Sum is checked
}

public static double Average() => new[] { int.MaxValue, int.MaxValue }.Average();  // accumulates in long
```

## Двоичная арифметика: `float` и `double`

`double` хранит число в двоичной системе, и `0.1` там — бесконечная дробь:

```csharp
public static (double Sum, bool Equal) Tenth()
{
    double sum = 0.1 + 0.2;
    return (sum, sum == 0.3);                       // 0.30000000000000004, False
}

public static (double Double, float Float, decimal Decimal) ThousandTenths()
{
    double d = 0; float f = 0; decimal m = 0;
    for (var i = 0; i < 1000; i++) { d += 0.1; f += 0.1f; m += 0.1m; }
    return (d, f, m);                                // errors accumulate in binary types
}
```

Результат: `0.30000000000000004` и `False`; тысяча сложений по `0.1` даёт `99.9999999999986` в `double`, `99.99905` в `float` и ровно `100.0` в `decimal`. Поэтому **значения `double` не сравнивают через `==`**: сравнивают с допуском.

```csharp
public static bool Close(double a, double b, double relative = 1e-9, double absolute = 1e-12) =>
    a == b || Math.Abs(a - b) <= Math.Max(relative * Math.Max(Math.Abs(a), Math.Abs(b)), absolute);
```

## `decimal`

`decimal` — десятичная арифметика: он точно хранит `0.1` и помнит количество знаков после запятой.

```csharp
public static (string A, string Product, int Scale, bool Equal) Scale()
{
    decimal a = 1.10m, b = 1.1m;
    return (a.ToString(CultureInfo.InvariantCulture),                  // trailing zero is kept
            (a * b).ToString(CultureInfo.InvariantCulture),
            a.Scale,
            a == b);
}
```

`1.10m` выводится как `1.10`, а произведение — как `1.210`, хотя `1.10m == 1.1m`. `decimal` точнее, но не бесконечно:

```csharp
public static (string Third, string Back) Thirds()
{
    decimal third = 1m / 3m;
    return (third.ToString(CultureInfo.InvariantCulture), (third * 3m).ToString(CultureInfo.InvariantCulture));
}
```

`1m / 3m * 3m` даёт `0.9999999999999999999999999999`. Округление при делении денег теряет копейки:

```csharp
public static (decimal PerItem, decimal Total) Money()
{
    decimal perItem = decimal.Round(10m / 3, 2);     // 3.33
    return (perItem, perItem * 3);                    // 9.99: a cent is lost
}
```

`10 / 3` с округлением до `3.33`, умноженное обратно на 3, даёт `9.99`. Деление суммы на части без потерь — упражнение 2.

## Округление и преобразования

`Math.Round` по умолчанию округляет **к чётному** (банковское округление):

```csharp
public static double[] Modes(double value) =>
[
    Math.Round(value),                                        // to even (banker's)
    Math.Round(value, MidpointRounding.AwayFromZero),
    Math.Round(value, MidpointRounding.ToZero),
    Math.Round(value, MidpointRounding.ToPositiveInfinity),
    Math.Round(value, MidpointRounding.ToNegativeInfinity),
];
```

| Значение | ToEven | AwayFromZero | ToZero | ToPositiveInfinity | ToNegativeInfinity |
|---|---|---|---|---|---|
| `2.5` | 2 | 3 | 2 | 3 | 2 |
| `-2.5` | -2 | -3 | -2 | -2 | -3 |

```csharp
public static (int Convert, int Cast, double Floor, double Truncate, double Ceiling) Conversions() =>
    (System.Convert.ToInt32(2.5), (int)-2.9, Math.Floor(-2.9), Math.Truncate(-2.9), Math.Ceiling(-2.9));
```

`Convert.ToInt32` округляет, приведение `(int)` отбрасывает дробную часть. Целое деление округляет к нулю, а остаток берёт знак делимого:

```csharp
public static (int Quotient, int Remainder, int Shift, int UnsignedShift) NegativeDivision()
{
    int x = -7;
    return (x / 2, x % 2, x >> 1, x >>> 1);
}
```

Результат: `(-3, -1, -4, 2147483644)`.

## Разбор и форматирование

Текст зависит от культуры: в `de-DE` разделитель дробной части — запятая, а в инвариантной запятая отделяет группы разрядов.

```csharp
public static (double German, double Invariant, bool Underscore) Cultures()
{
    var de = CultureInfo.GetCultureInfo("de-DE");
    return (double.Parse("1,5", de),
            double.Parse("1,000", CultureInfo.InvariantCulture),  // ',' is a group separator here
            int.TryParse("1_000", out _));                        // literals are not parsable text
}
```

Всегда передавайте культуру: `CultureInfo.InvariantCulture` для файлов и протоколов, культуру пользователя — для интерфейса. `TryParse` не бросает исключение, `Parse` бросает `FormatException` или `OverflowException`.

```csharp
public static (int Grouped, int Hex, int Binary) Styles() =>
    (int.Parse("1,000", NumberStyles.AllowThousands, CultureInfo.InvariantCulture),
     int.Parse("FF", NumberStyles.HexNumber),
     int.Parse("101", NumberStyles.BinaryNumber));
```

```csharp
public static string[] Formats()
{
    var inv = CultureInfo.InvariantCulture;
    return
    [
        255.ToString("X4", inv), 255.ToString("B", inv), 1234567.891.ToString("N2", inv),
        0.1234.ToString("P1", inv), 42.ToString("D5", inv), 1234.5.ToString("E2", inv),
    ];
}
```

В инвариантной культуре получится: `00FF`, `11111111`, `1,234,567.89`, `12.3 %`, `00042`, `1.23E+003`.

## Случайные числа

```csharp
public static int[] Seeded(int seed)
{
    var random = new Random(seed);             // same seed, same sequence
    return [random.Next(100), random.Next(100), random.Next(100)];
}
```

`Random` с одним и тем же `seed` даёт одну и ту же последовательность — удобно для тестов и повторения ошибок. `Random.Shared` — потокобезопасный общий экземпляр.

```csharp
public static (int[] Shuffled, string[] Picked) Helpers(int seed)
{
    var random = new Random(seed);
    int[] deck = [1, 2, 3, 4, 5];
    random.Shuffle(deck);                                        // in place
    return (deck, random.GetItems(new[] { "a", "b" }, 4));       // with repetition
}
```

**Для паролей, токенов и ключей `Random` не годится** — нужен криптографический генератор:

```csharp
public static (int Number, int HexLength, int TextLength) Secure() =>
    (RandomNumberGenerator.GetInt32(10),
     RandomNumberGenerator.GetHexString(8).Length,
     RandomNumberGenerator.GetString("ABCDEFGH23456789", 6).Length);
```

## Что выбрать

| Нужно | Возьмите |
|---|---|
| целые числа в обычном диапазоне | `int`, для идентификаторов `long` |
| деньги и точные десятичные доли | `decimal` |
| физика, графика, статистика | `double` |
| огромные целые | `BigInteger` |
| поймать переполнение | `checked` |
| строка из внешнего мира | `TryParse` с явной культурой |
| токен или пароль | `RandomNumberGenerator` |

## Ошибки новичка

- **`double` для денег.** Используйте `decimal`.
- **`a == b` для `double`.** Сравнивайте с допуском.
- **Молчаливое переполнение** `int` при умножении больших значений.
- **`Parse` без культуры.** Один и тот же файл читается по-разному на разных машинах.
- **`Math.Round` «округляет неправильно».** Он округляет к чётному; задайте `MidpointRounding`.
- **`new Random()` для секретов.**

## Связанные материалы

- Пререквизиты: [02 · Типы и переменные](../02-types-and-variables/basics.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)
- Рядом: [02a · Строки и текст](../02a-strings-and-text/basics.ru.md) — форматирование, [09a · Дата и время](../09a-date-and-time/basics.ru.md)
- Аналог: [computer-architecture 01 · Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)

## Источники

- [Integral numeric types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)
- [Floating-point numeric types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types)
- [checked and unchecked](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/checked-and-unchecked)
- [Math.Round](https://learn.microsoft.com/dotnet/api/system.math.round)
- [Parsing numeric strings](https://learn.microsoft.com/dotnet/standard/base-types/parsing-numeric)
- [RandomNumberGenerator class](https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator)

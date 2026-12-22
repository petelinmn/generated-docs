---
title: "Справочник чисел и математики .NET: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 02b-numeric-types-and-math
part: 1
tags: [floating-point, integer-overflow, decimal, biginteger, generic-math, bit-manipulation, parsing]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник чисел и математики .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [05 · Интерфейсы, структуры, записи](../05-interfaces-structs-records/overview.ru.md) · **Время:** ~3 ч

Здесь: приведения и насыщение, особые значения `double`, точность больших чисел, `BigInteger` и `Complex`, обобщённая математика, собственные числовые типы, биты и байты. Примеры — в [code/Examples](code/Examples/Ex06_BigAndComplex.cs).

## Приведения: что отбрасывается

Приведения ведут себя по-разному в зависимости от типов:

```csharp
public static (int Huge, int NaN, uint Negative, byte Fraction, byte Truncated) Casts()
{
    double huge = 1e20, nan = double.NaN, negative = -5.5, big = 300.7;
    int three = 300;
    return ((int)huge,          // floating to integer saturates
            (int)nan,           // NaN becomes 0
            (uint)negative,     // below the range becomes 0
            (byte)big,          // 255: saturated
            unchecked((byte)three)); // integer to integer drops high bits: 44
}
```

Результат: `(2147483647, 0, 0, 255, 44)`. Вещественное → целое **насыщается** (берётся граница диапазона, `NaN` превращается в `0`), а целое → целое отбрасывает старшие биты: `(byte)300` — это `44`. В `checked` оба случая бросают `OverflowException`. Насыщение гарантировано с .NET 9 (x86/x64, `int`/`long`), для `byte`, `short` и `char` — с .NET 11 ([подробнее](expert.ru.md#вещественное-в-целое)).

В обобщённом коде то же самое называется явно:

```csharp
public static (byte Saturating, byte Truncating, string Checked) Create(int value)
{
    string checkedResult;
    try { checkedResult = byte.CreateChecked(value).ToString(); }
    catch (OverflowException) { checkedResult = "overflow"; }
    return (byte.CreateSaturating(value), byte.CreateTruncating(value), checkedResult);
}
```

Для `300`: `CreateSaturating` — `255`, `CreateTruncating` — `44`, `CreateChecked` — исключение.

## Особые значения `double`

```csharp
public static (bool Operator, bool Method, double MathMax, double LinqMax, double LinqMin) NaN()
{
    double[] values = [1.0, double.NaN];
    double nan = double.NaN;
    return (nan == double.NaN, nan.Equals(double.NaN), Math.Max(nan, 1), values.Max(), values.Min());
}
```

Результат: `(False, True, NaN, 1, NaN)`. `NaN` не равен даже себе через `==`, но `Equals` говорит «равен», чтобы работали словари и `HashSet`. `Math.Max` возвращает `NaN`, а `Enumerable.Max` — `1`: LINQ считает `NaN` меньше любого числа (поэтому `Min` возвращает `NaN`). `Array.Sort` ставит `NaN` в начало.

```csharp
public static (bool Equal, double Reciprocal, string Rounded) NegativeZero()
{
    double negativeZero = -0.0;
    return (negativeZero == 0.0, 1 / negativeZero, Math.Round(-0.4).ToString());
}
```

`-0.0 == 0.0`, но `1 / -0.0` — это `-Infinity`, а `Math.Round(-0.4)` выводится как `-0`.

## Точность больших чисел

```csharp
public static (float FromInt, double FromLong, double Ulp) Precision()
{
    int odd = 16_777_217;                            // 2^24 + 1
    long big = 9_007_199_254_740_993;                // 2^53 + 1
    return (odd, big, Math.BitIncrement(1.0) - 1.0); // gap between 1.0 and the next double
}
```

`float` точно представляет целые только до 2²⁴, `double` — до 2⁵³: `(float)16_777_217` равно `16777216`. Неявное преобразование `long` → `double` законно, но может изменить значение. Расстояние между `1.0` и следующим `double` — 2⁻⁵², и оно растёт вместе с числом.

Поэтому суммирование длинных списков чисел разного порядка накапливает ошибку; компенсированное суммирование — упражнение 5.

## `BigInteger` и `Complex`

```csharp
public static BigInteger Factorial(int n)
{
    BigInteger result = 1;                  // immutable: every operation creates a new value
    for (var i = 2; i <= n; i++) result *= i;
    return result;
}
```

`BigInteger` не переполняется, ограничен только памятью и **неизменяем**: каждая операция создаёт новое значение. Для степени по модулю есть `ModPow`, не строящий огромных промежуточных чисел:

```csharp
public static (string Power, BigInteger Remainder) BigValues() =>
    (BigInteger.Pow(2, 100).ToString(),
     BigInteger.ModPow(3, 200, 1000));        // modular exponent without huge intermediates
```

```csharp
public static (double Imaginary, double Magnitude, bool NearMinusOne) ComplexNumbers()
{
    var i = Complex.Sqrt(-1);
    var euler = Complex.Exp(new Complex(0, Math.PI));          // e^(i*pi) = -1
    return (i.Imaginary, new Complex(3, 4).Magnitude, Complex.Abs(euler - new Complex(-1, 0)) < 1e-12);
}
```

## Обобщённая математика

С C# 11 интерфейсы могут объявлять **статические абстрактные** члены, в том числе операторы. На этом построены `INumber<T>`, `IFloatingPoint<T>` и другие интерфейсы `System.Numerics`: один метод суммирует `int`, `double` и `decimal`.

```csharp
public static T Sum<T>(ReadOnlySpan<T> values) where T : INumber<T>
{
    var sum = T.Zero;
    foreach (var value in values) sum += value;
    return sum;
}

public static double Mean<T>(ReadOnlySpan<T> values) where T : INumber<T> =>
    double.CreateChecked(Sum(values)) / values.Length;
```

`T.Zero` и `+=` берутся из самого `T`; `double.CreateChecked` преобразует результат. Свой тип подключается к тому же коду, реализуя нужные интерфейсы:

```csharp
public readonly record struct Meters(double Value) :
    IAdditionOperators<Meters, Meters, Meters>,
    IAdditiveIdentity<Meters, Meters>
{
    public static Meters AdditiveIdentity => new(0);
    public static Meters operator +(Meters a, Meters b) => new(a.Value + b.Value);
}

public static T Total<T>(ReadOnlySpan<T> values)
    where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
{
    var sum = T.AdditiveIdentity;
    foreach (var value in values) sum += value;
    return sum;
}
```

Свой тип может объявить и `checked`-версию оператора — она вызывается в контексте `checked`:

```csharp
public readonly record struct Cents(int Value)
{
    public static Cents operator +(Cents a, Cents b) => new(a.Value + b.Value);
    public static Cents operator checked +(Cents a, Cents b) => new(checked(a.Value + b.Value));
}
```

## Биты и байты

```csharp
public static int[] Operations() =>
[
    BitOperations.PopCount(0xFFu),                  // number of set bits
    BitOperations.Log2(1024u),
    (int)BitOperations.RoundUpToPowerOf2(100u),
    BitOperations.TrailingZeroCount(8),
    BitOperations.LeadingZeroCount(1u),
    (int)BitOperations.RotateLeft(0x80000001u, 1),
];
```

Результат: `[8, 10, 128, 3, 31, 3]`.

```csharp
[Flags] public enum Access { None = 0, Read = 1, Write = 2, Delete = 4 }

public static (string Text, bool CanWrite, int Count) Flags()
{
    var access = Access.Read | Access.Write;
    access &= ~Access.Delete;
    return (access.ToString(), access.HasFlag(Access.Write), BitOperations.PopCount((uint)access));
}
```

Количество сдвига **маскируется** по размеру типа: `1 << 32` равно `1`, а не `0`:

```csharp
public static (int By32, int By33, long By64) Shifts()
{
    int one = 1; long wide = 1; int count32 = 32, count33 = 33, count64 = 64;
    return (one << count32, one << count33, wide << count64);   // the count is masked
}
```

Порядок байтов при записи в сеть или файл задавайте явно:

```csharp
public static (string Little, string Big) Endianness()
{
    Span<byte> little = stackalloc byte[4], big = stackalloc byte[4];
    BinaryPrimitives.WriteInt32LittleEndian(little, 1);
    BinaryPrimitives.WriteInt32BigEndian(big, 1);
    return (Convert.ToHexString(little), Convert.ToHexString(big));
}
```

## Буферы без выделений

`TryFormat` и разбор из `Span<char>` не создают строк; интерфейсы `ISpanFormattable`, `ISpanParsable<T>`, `IUtf8SpanParsable<T>` делают то же в обобщённом коде:

```csharp
public static string SpanRoundTrip(int value)
{
    Span<char> buffer = stackalloc char[16];
    value.TryFormat(buffer, out var written, default, CultureInfo.InvariantCulture);
    return int.Parse(buffer[..written], CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
}
```

## Лучшие практики

- Деньги — `decimal` и явное правило округления; решите, где именно округляете.
- Вход от пользователя и из файлов — `TryParse` с явной культурой и `NumberStyles`.
- Сравнение `double` — с допуском, подходящим к масштабу величин.
- Индексы и длины из внешних данных проверяйте в `checked`.
- Не полагайтесь на переполнение как на «фичу», если только это не хеш-функция: тогда пишите `unchecked` явно.
- Библиотечный код, работающий с разными числами, пишите через `INumber<T>`.

## Частые ошибки

| Ошибка | Последствие | Исправление |
|---|---|---|
| `(a + b) / 2` для больших `int` | отрицательный результат | `a + (b - a) / 2` или через `long` |
| `if (total == expected)` для `double` | редкие «не равны» | допуск |
| `(int)(amount * 100)` | `0.29 * 100` даёт `28` | `decimal` и `Math.Round` |
| `value != double.NaN` | всегда истина | `double.IsNaN(value)` |
| `(float)long` «для экономии» | потеря точности | `double` или целые |
| строки с числами без культуры | сломанный разбор на другой локали | `InvariantCulture` |

## Связанные материалы

- Назад: [базовая теория](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Рядом: [12a · Span и память](../12a-span-and-memory/overview.ru.md), [05 · Интерфейсы, структуры, записи](../05-interfaces-structs-records/advanced.ru.md), [19 · Производительность](../19-performance/overview.ru.md)

## Источники

- [Generic math](https://learn.microsoft.com/dotnet/standard/generics/math)
- [Static abstract members in interfaces](https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/static-virtual-interface-members)
- [BigInteger struct](https://learn.microsoft.com/dotnet/api/system.numerics.biginteger)
- [BitOperations class](https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations)
- [BinaryPrimitives class](https://learn.microsoft.com/dotnet/api/system.buffers.binary.binaryprimitives)

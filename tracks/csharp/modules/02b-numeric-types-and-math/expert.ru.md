---
title: "Справочник чисел и математики .NET: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 02b-numeric-types-and-math
part: 1
tags: [ieee-754, decimal, simd, tensor-primitives, performance, generic-math, interview-questions]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник чисел и математики .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md), [computer-architecture 01](../../../computer-architecture/modules/01-data-representation/overview.ru.md) · **Время:** ~3 ч

Как числа лежат в памяти, SIMD, сколько стоят операции; справочник `Math`; подвохи; code review; вопросы с собеседований. Замеры — .NET 11.0.1, x64, Windows 11, Release.

## Под капотом

### Целые

Знаковые целые хранятся в **дополнительном коде**: у `int` диапазон несимметричен (`MinValue` = −2 147 483 648, `MaxValue` = 2 147 483 647), поэтому `-int.MinValue` в `int` не помещается. Отсюда все особые случаи `MinValue`.

### `float` и `double`: IEEE 754

```mermaid
flowchart LR
  S["знак 1 бит"] --- E["порядок 11 бит"] --- M["мантисса 52 бита"]
```

Для `double` значение — это `±(1.мантисса) · 2^(порядок−1023)`. `float` — 1 + 8 + 23 бита, `Half` — 1 + 5 + 10. Особые значения: все единицы в порядке дают `Infinity` (мантисса 0) или `NaN`; все нули — `±0` и денормализованные числа (`double.Epsilon` ≈ 4,9·10⁻³²⁴). Увидеть биты: `BitConverter.DoubleToInt64Bits(1.0)` равно `3FF0000000000000` в шестнадцатеричном виде.

### `decimal`

`decimal` — это 96-битное целое и отдельный **масштаб** от 0 до 28 (плюс знак): значение равно `целое / 10^масштаб`. Поэтому `1.10m` и `1.1m` равны, но печатаются по-разному.

```csharp
public static (int Scale, bool Negative, int Size) Bits()
{
    Span<int> parts = stackalloc int[4];
    decimal.GetBits(-1.10m, parts);                     // 96-bit integer + flags
    return ((parts[3] >> 16) & 0xFF, parts[3] < 0, sizeof(decimal));
}
```

Размер — 16 байт; аппаратной поддержки нет, всё считается программно.

### `BigInteger`

Неизменяемая структура: маленькие значения помещаются в саму структуру (сложение `12345 + 12345` не выделило память), большие хранятся в массиве, и каждая операция создаёт новый массив (умножение двух чисел по 1000 цифр — 856 байт).

### Форматирование `double`

С .NET Core 3.0 `ToString()`, `"G"` и `"R"` дают **кратчайшую** строку, которая разбирается обратно в то же число. Вывод не прячет погрешность: он показывает ровно то, что хранится.

```csharp
var inv = CultureInfo.InvariantCulture;
Console.WriteLine((0.1 + 0.2).ToString(inv));       // 0.30000000000000004
Console.WriteLine(0.1.ToString("G17", inv));        // 0.10000000000000001
Console.WriteLine(123456789f.ToString(inv));        // 123456790
```

`"G17"` печатает 17 значащих цифр — столько требовали старые среды для обратного преобразования. `float` хранит около 7 значащих цифр, поэтому `123456789f` хранится как `123456792` и печатается кратчайшим эквивалентом `123456790`.

### `NaN` и отрицательный ноль

| Выражение | Результат |
|---|---|
| `double.NaN == double.NaN` | `False` |
| `double.NaN.Equals(double.NaN)` | `True` |
| `double.NaN.CompareTo(0.0)` | `-1`: при сортировке `NaN` меньше всех |
| `Array.Sort([3, NaN, -1, -∞])` | `NaN, -∞, -1, 3` |
| `-0.0 == 0.0` | `True` |
| `double.IsNegative(-0.0)` | `True` |
| `1 / -0.0` | `-∞` |
| `(-0.0).ToString()` | `-0` |

`==` следует IEEE 754, а `Equals` и `CompareTo` — контрактам `Dictionary` и сортировки: иначе ключ `NaN` нельзя было бы найти. Поэтому LINQ `Min` возвращает `NaN`, а `Max` его пропускает.

### Вещественное в целое

Непроверяемое приведение `double` или `float` к целому **насыщается**: значения ниже диапазона дают `MinValue`, выше — `MaxValue`, `NaN` даёт `0`.

| `x` | `(int)x` | `(long)x` |
|---|---|---|
| `NaN` | 0 | 0 |
| `1e20` | 2147483647 | 9223372036854775807 |
| `-1e20` | -2147483648 | -9223372036854775808 |
| `3.9` / `-3.9` | 3 / -3 | 3 / -3 |
| `+∞` | 2147483647 | 9223372036854775807 |

Такое поведение гарантировано с .NET 9 на x86 и x64 (раньше значения вне диапазона давали `int.MinValue` и странные результаты для `uint`). В .NET 11 оно распространено на `sbyte`, `byte`, `short`, `ushort` и `char` в CoreCLR и Native AOT, но не в Mono: `(byte)300.7` — это `255`, `(short)1e9` — `32767`. Методы `double.ConvertToIntegerNative<T>` быстрее, но вне диапазона ничего не гарантируют.

### `Random`

`new Random()` и `Random.Shared` используют алгоритм xoshiro, а `new Random(seed)` сохраняет прежний алгоритм, чтобы старые последовательности не менялись: внутренняя реализация — соответственно `XoshiroImpl` и `CompatSeedImpl` (видно рефлексией на .NET 11.0.1). В пределах одной версии среды одно зерно даёт одну последовательность: `new Random(42).Next(100)` дважды вернул `66`. Одинаковую последовательность между версиями .NET документация не обещает, поэтому не храните данные годами как «воспроизводимые по зерну». `Random.Shared` потокобезопасен, обычный экземпляр — нет.

## SIMD

Процессор умеет обрабатывать несколько элементов одной инструкцией. Есть три уровня доступа:

| Уровень | Что | Когда |
|---|---|---|
| `TensorPrimitives` (пакет `System.Numerics.Tensors`) | готовые операции над `Span<T>` | **начинайте отсюда** |
| `Vector<T>` | переносимый вектор, ширина зависит от процессора | своя логика |
| `Vector128/256/512`, `System.Runtime.Intrinsics.X86`/`Arm` | конкретные инструкции | критичные участки |

```csharp
public static int SumVector(ReadOnlySpan<int> values)
{
    var accumulator = Vector<int>.Zero;
    var i = 0;
    for (; i <= values.Length - Vector<int>.Count; i += Vector<int>.Count)
        accumulator += new Vector<int>(values[i..]);

    var sum = Vector.Sum(accumulator);
    for (; i < values.Length; i++) sum += values[i];     // the tail
    return sum;
}
```

На проверочной машине `Vector<int>.Count` равен 8 (256 бит), `Vector128` и `Vector256` аппаратно ускорены, `Vector512` — нет. Не забывайте «хвост»: элементы, не заполнившие вектор.

```csharp
public static (float[] Sum, float Total, float Dot, float Max) Tensor()
{
    float[] a = [1, 2, 3], b = [4, 5, 6], destination = new float[3];
    TensorPrimitives.Add(a, b, destination);
    return (destination, TensorPrimitives.Sum<float>(a), TensorPrimitives.Dot<float>(a, b), TensorPrimitives.Max<float>(a));
}
```

## Стоимость

Замеры на 10 000 элементов; разброс между запусками достигал двух раз, поэтому смотрите на порядок.

| Операция | Время | Выделено |
|---|---|---|
| сумма `long` в цикле | 8–17 мкс | 0 |
| сумма `double` в цикле | 8–10 мкс | 0 |
| сумма `decimal` в цикле | 62–71 мкс | 0 |
| умножение и сложение `decimal` | 93–282 мкс | 0 |
| сумма `float` в цикле / `TensorPrimitives.Sum` | 8–12 / 0,9–1,7 мкс | 0 |
| `ints.Sum()` (LINQ) / `TensorPrimitives.Sum` | 2–2,6 / 0,7–0,9 мкс | 0 |

Одиночные операции (на вызов):

| Операция | Время | Выделено |
|---|---|---|
| `int.Parse` / `double.Parse` / `decimal.Parse` | 23–36 / 120–160 / 120 нс | 0 |
| `int.ToString` / `TryFormat` в `Span` | 24–116 / 9–16 нс | 40 Б / 0 |
| `Random.Next` / `Random.Shared.Next` | 9–11 / 8–17 нс | 0 |
| `RandomNumberGenerator.GetInt32` | 105–147 нс | 0 |
| `Math.Pow(x, 2)` / `x * x` | 24 / 5 нс | 0 |

Выводы: `decimal` в разы медленнее `double` (используйте там, где нужна десятичная точность), векторизованные операции в разы быстрее циклов, а `TryFormat` не выделяет память.

## Справочник

### `Math` и `MathF`

| Группа | Методы |
|---|---|
| Округление | `Round`, `Floor`, `Ceiling`, `Truncate` |
| Ограничение и знак | `Clamp` (ошибка, если min > max), `Abs`, `Sign`, `Min`, `Max` |
| Степени и корни | `Pow`, `Sqrt`, `Cbrt`, `Exp`, `Log`, `Log2`, `Log10`, `ILogB` |
| Тригонометрия | `Sin`, `Cos`, `Tan`, `Atan2`, гиперболические, `SinCos` |
| Целочисленное | `DivRem`, `BigMul` |
| Точность | `FusedMultiplyAdd`, `BitIncrement`, `BitDecrement`, `IEEERemainder`, `ReciprocalEstimate` |
| Знак и порядок | `CopySign(3.0, -0.0)` = `-3`, `ScaleB(1.5, 3)` = `12`, `MaxMagnitude(-5, 3)` = `-5`, `MinMagnitude(-5, 3)` = `3` |
| Обратная тригонометрия | `Asin`, `Acos`, `Atan`, `Asinh`, `Acosh`, `Atanh` |
| Классификация (`double.`) | `IsNaN`, `IsFinite`, `IsInfinity`, `IsNegative`, `IsNormal`, `IsSubnormal` (`double.Epsilon` — субнормальное), `IsInteger` |

`double.RootN`, `double.Hypot`, `int.IsOddInteger` — методы из интерфейсов обобщённой математики.

### `BitOperations` и методы целых

| Вызов | Результат |
|---|---|
| `BitOperations.PopCount(255u)` | 8 |
| `BitOperations.LeadingZeroCount(1u)` | 31 |
| `BitOperations.TrailingZeroCount(8u)` | 3 |
| `BitOperations.Log2(1000u)` | 9 |
| `BitOperations.RotateLeft(0x80000001u, 1)` | 3 |
| `BitOperations.IsPow2(64)` | True |
| `BitOperations.RoundUpToPowerOf2(100u)` | 128 |
| `-8 >> 1` / `-8 >>> 1` (C# 11) | -4 / 2147483644 |

Те же операции есть статическими методами самих типов через обобщённую математику: `int.PopCount(7)` = 3, `int.Log2(1000)` = 9, `int.IsPow2(64)`, `int.RotateLeft(1, 33)` = 2.

### Интерфейсы `System.Numerics`

| Интерфейс | Что даёт |
|---|---|
| `INumber<T>` | операторы, сравнение, `Zero`, `One`, `CreateChecked/Saturating/Truncating` |
| `IBinaryInteger<T>` | биты, `PopCount`, сдвиги |
| `IFloatingPoint<T>`, `IFloatingPointIeee754<T>` | округление, `NaN`, `Infinity`, `Epsilon` |
| `IAdditionOperators<,,>` и другие операторные | минимальное ограничение для своих типов |
| `IParsable<T>`, `ISpanParsable<T>`, `IUtf8SpanParsable<T>` | разбор |
| `INumberBase<T>` | основа всех чисел, включая `Complex`: `Zero`, `One`, `IsNaN`, `Abs`, `CreateChecked` |
| `IMinMaxValue<T>` | `MinValue`, `MaxValue` |
| `ISignedNumber<T>`, `IUnsignedNumber<T>` | `NegativeOne`; пометка беззнаковых типов |
| `IShiftOperators<,,>`, `IBitwiseOperators<,,>` | `<<`, `>>`, `>>>`, `&`, `\|`, `^`, `~` |
| `IExponentialFunctions<T>`, `ILogarithmicFunctions<T>`, `IPowerFunctions<T>`, `IRootFunctions<T>`, `ITrigonometricFunctions<T>`, `IHyperbolicFunctions<T>` | функции `Math` статическими членами: `T.Sqrt(x)`, `T.Sin(x)` |

`double` реализует 29 интерфейсов `System.Numerics` (проверено рефлексией); `int` добавляет к общим `IBinaryInteger<T>` и `IShiftOperators`, а вещественных интерфейсов и интерфейсов функций у него нет.

### Режимы преобразования

| Способ | Значение вне диапазона |
|---|---|
| `(T)x` из целого, `unchecked` | отбрасывает старшие биты |
| `(T)x` из вещественного, `unchecked` | насыщает, `NaN` → 0 (.NET 9+ для `int`/`long`, .NET 11 и для малых типов; см. [выше](#вещественное-в-целое)) |
| `checked((T)x)`, `CreateChecked`, `Convert.ToXxx` | `OverflowException` |
| `CreateSaturating` | границы диапазона |
| `CreateTruncating` | отбрасывает биты |

### Типы и версии

| Тип или возможность | С версии |
|---|---|
| `Complex`, `BigInteger` | .NET Framework 4 |
| `Half` (16 бит, максимум `65504`) | .NET 5 |
| `nint`, `nuint` | C# 9; с C# 11 — псевдонимы `IntPtr`/`UIntPtr` |
| `NFloat` (`float` или `double` по разрядности процесса, для interop) | .NET 6 |
| `Int128`, `UInt128`, обобщённая математика (`INumber<T>`) | .NET 7 |
| `>>>`, `checked`-операторы своих типов, статические абстрактные члены интерфейсов | C# 11 |
| `Vector512`, `TensorPrimitives` | .NET 8 |
| насыщение вещественного → `int`/`long` на x86/x64 | .NET 9 |
| насыщение для `byte`, `short`, `char` | .NET 11 |

`System.Numerics.BFloat16` (16-битный формат машинного обучения) есть в `System.Private.CoreLib` .NET 11.

## Подвохи

### `(int)(amount * 100)`

```csharp
Console.WriteLine((int)(0.29 * 100));   // 28
Console.WriteLine((int)(1.15 * 100));   // 114
```

`0.29 * 100` — это `28.999999999999996`, а приведение отбрасывает дробь.

### `Math.Round(1.005, 2)`

Для `double` получится `1`, потому что `1.005` хранится чуть меньшим числом; для `decimal` — `1.00` по умолчанию (к чётному) и `1.01` с `AwayFromZero`.

### `Max` в LINQ и `Math.Max` расходятся

`Math.Max(double.NaN, 1)` — `NaN`, а `new[] { 1.0, double.NaN }.Max()` — `1`.

### Переполнение в `Sum`, но не в `Average`

`new[] { int.MaxValue, 1 }.Sum()` бросает `OverflowException`, а `Average` двух `int.MaxValue` возвращает `2147483647`.

### `Math.Clamp` с перепутанными границами

`Math.Clamp(1, 10, 0)` бросает `ArgumentException` (`'10' cannot be greater than 0.`), а не меняет границы местами.

### Количество сдвига маскируется

`1 << 33` равно `2`, а не `0`: берутся только младшие 5 бит количества (6 для `long`).

### Приведение константы — не приведение во время выполнения

```csharp
double big = 300.7;
Console.WriteLine(unchecked((byte)big));     // 255: the runtime saturates
Console.WriteLine(unchecked((byte)300.7));   // 0: the compiler folded the constant
```

Выражение из констант вычисляет компилятор, и для значений вне диапазона его результат отличается от результата среды. Тест на литералах проверяет не то, что делает рабочий код с переменными.

## Чек-лист code review

1. Деньги — в `decimal`, правило округления указано явно.
2. Нет `==` и `!=` для `float`/`double`; `NaN` проверяется `IsNaN`.
3. Разбор и форматирование передают культуру.
4. Арифметика над внешними данными в `checked`, там где переполнение возможно.
5. Нет `Random` для секретов.
6. Приведения из большого типа в малый осознанны (`CreateChecked` вместо тихого отбрасывания).
7. Горячие циклы над массивами: есть ли готовая векторная операция?

### Пример ревью

Задача: посчитать итог счёта и проверить оплату.

```csharp
static class Invoice
{
    public static double Total(double[] prices, int[] counts) { double sum = 0; for (var i = 0; i < prices.Length; i++) sum += prices[i] * counts[i]; return Math.Round(sum, 2); }
    public static bool IsPaid(double paid, double total) => paid == total;
    public static int Cents(double amount) => (int)(amount * 100);
}
```

Замечания ревьюера (проверено запуском):

1. **`double` для денег.** `Total([1.005], [1])` вернул `1`, ожидали `1.01`.
2. **`==` для вещественных.** `IsPaid(0.1 + 0.2, 0.3)` — `False`.
3. **Отбрасывание вместо округления.** `Cents(0.29)` — `28`, `Cents(1.15)` — `114`.
4. **Переплата не считается оплатой** из-за `==`.
5. **`int` для копеек** переполнится на крупных суммах.

Исправленный код:

```csharp
static class Invoice
{
    public static decimal Total(decimal[] prices, int[] counts) { decimal sum = 0; for (var i = 0; i < prices.Length; i++) sum += prices[i] * counts[i]; return Math.Round(sum, 2, MidpointRounding.AwayFromZero); }
    public static bool IsPaid(decimal paid, decimal total) => paid >= total;
    public static long Cents(decimal amount) => checked((long)Math.Round(amount * 100, MidpointRounding.AwayFromZero));
}
```

Проверка: `Total` — `1.01`, `IsPaid(0.1m + 0.2m, 0.3m)` — `True`, `Cents` — `29` и `115`.

## Компромиссы и альтернативы

| Выбор | За | Против |
|---|---|---|
| `decimal` против `double` | точные десятичные доли | в разы медленнее, меньший диапазон |
| целые копейки (`long`) против `decimal` | быстро, нет округлений при сложении | легко перепутать единицы, нужен тип-обёртка |
| `checked` по проекту (`<CheckForOverflowUnderflow>`) | ловит ошибки всюду | хеши и битовые трюки требуют `unchecked` |
| `TensorPrimitives` против циклов | быстро и просто | отдельный пакет; только поддерживаемые операции |
| `BigInteger` против `Int128` | без ограничения | выделения и медленнее |

## Вопросы с собеседований

<details>
<summary>1. Почему `0.1 + 0.2 != 0.3`?</summary>

`0.1`, `0.2` и `0.3` в двоичной системе бесконечны и хранятся приближённо; ошибки не совпадают. Сравнивайте с допуском или используйте `decimal`.

</details>

<details>
<summary>2. Чем `decimal` отличается от `double`?</summary>

`decimal` — 96-битное целое с десятичным масштабом: точные десятичные доли, 28–29 цифр, программная арифметика. `double` — IEEE 754 с двоичной мантиссой: аппаратная, больший диапазон, меньшая десятичная точность.

</details>

<details>
<summary>3. Что вернёт `int.MaxValue + 1`?</summary>

В `unchecked` (по умолчанию) — `int.MinValue`; в `checked` — `OverflowException`. Для константы компилятор выдаст ошибку.

</details>

<details>
<summary>4. Почему `Math.Abs(int.MinValue)` бросает исключение? (вопрос с подвохом)</summary>

Диапазон `int` несимметричен: положительного значения для `MinValue` нет. Так же ведут себя `MinValue / -1` и `MinValue % -1`, даже без `checked`.

</details>

<details>
<summary>5. Что такое банковское округление?</summary>

Половина округляется к ближайшему чётному: `2.5` → `2`, `3.5` → `4`. Это режим по умолчанию у `Math.Round`; он не накапливает смещение на больших объёмах.

</details>

<details>
<summary>6. Как проверить, что значение `NaN`?</summary>

`double.IsNaN(x)`. `x == double.NaN` всегда `False`.

</details>

<details>
<summary>7. Где теряется точность при `long` → `double`?</summary>

`double` хранит 53 значащих бита: целые больше 2⁵³ не все представимы.

</details>

<details>
<summary>8. Что такое обобщённая математика?</summary>

Интерфейсы `INumber<T>` и другие со статическими абстрактными членами, позволяющие писать алгоритм один раз для всех числовых типов.

</details>

<details>
<summary>9. Что вернёт `(byte)300`?</summary>

`44` (отбрасываются старшие биты) в `unchecked`; в `checked` — исключение. А `(byte)x` для `double x = 300.7` в .NET 11 насыщается до `255`, тогда как константу `unchecked((byte)300.7)` компилятор сворачивает в `0`.

</details>

<details>
<summary>10. Как получить случайный токен?</summary>

`RandomNumberGenerator.GetHexString` или `GetString`; `Random` предсказуем.

</details>

<details>
<summary>11. Что быстрее: `x * x` или `Math.Pow(x, 2)`?</summary>

`x * x`: в замере 5 нс против 24.

</details>

<details>
<summary>12. Как суммировать `float` без накопления ошибки?</summary>

Копить в `double`, использовать компенсированное суммирование (Кэхэн, Ноймайер) или сортировать по возрастанию модуля.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| безопасная середина | `low + (high - low) / 2` |
| деньги | `decimal`, `Math.Round(x, 2, MidpointRounding.AwayFromZero)` |
| равенство `double` | допуск |
| поймать переполнение | `checked(...)` |
| из любого числа в `T` | `T.CreateChecked(x)` |
| токен | `RandomNumberGenerator.GetHexString(32)` |
| сумма массива быстро | `TensorPrimitives.Sum` |
| разбор из файла | `TryParse(…, CultureInfo.InvariantCulture, out …)` |

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md)
- Самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- Рядом: [19 · Производительность](../19-performance/expert.ru.md), [12a · Span и память](../12a-span-and-memory/expert.ru.md), [computer-architecture 01](../../../computer-architecture/modules/01-data-representation/overview.ru.md)

## Источники

- [IEEE 754 binary formats in .NET](https://learn.microsoft.com/dotnet/api/system.double)
- [Decimal struct](https://learn.microsoft.com/dotnet/api/system.decimal)
- [SIMD-accelerated types](https://learn.microsoft.com/dotnet/standard/simd)
- [TensorPrimitives class](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.tensorprimitives)
- [Math class](https://learn.microsoft.com/dotnet/api/system.math)
- [Floating point-to-integer conversions are saturating (.NET 9)](https://learn.microsoft.com/dotnet/core/compatibility/jit/9.0/fp-to-integer)
- [Standard numeric format strings: round-trip](https://learn.microsoft.com/dotnet/standard/base-types/standard-numeric-format-strings#round-trip-format-specifier-r)
- [BitOperations class](https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations)
- [Generic math](https://learn.microsoft.com/dotnet/standard/generics/math)

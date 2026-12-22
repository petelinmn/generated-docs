---
title: "Квиз: справочник чисел и математики .NET"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 02b-numeric-types-and-math
part: 1
tags: [numeric-types, integer-overflow, floating-point, decimal, rounding]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Квиз: справочник чисел и математики .NET

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выведет код?

```csharp
double sum = 0.1 + 0.2;
Console.WriteLine(sum == 0.3);
```

<details><summary>Ответ</summary>

**`False`.** Двоичные дроби приближённые: сумма равна `0.30000000000000004`. → [Базовая теория](basics.ru.md#двоичная-арифметика-float-и-double)

</details>

## 2. 🟢 Какой тип выбрать для суммы денежного счёта?

- A. `float`
- B. `double`
- C. `decimal`
- D. `int` без пояснения единиц

<details><summary>Ответ</summary>

**C.** Десятичные доли хранятся точно. → [Базовая теория](basics.ru.md#decimal)

</details>

## 3. 🟢 Чему равно `Math.Round(2.5)` и `Math.Round(3.5)`?

<details><summary>Ответ</summary>

**2 и 4**: по умолчанию округление к чётному. → [Базовая теория](basics.ru.md#округление-и-преобразования)

</details>

## 4. 🟢 Чему равно `Convert.ToInt32(2.5)` и `(int)-2.9`?

<details><summary>Ответ</summary>

**2 и -2**: `Convert` округляет к чётному, приведение отбрасывает дробь. → [Базовая теория](basics.ru.md#округление-и-преобразования)

</details>

## 5. 🟢 Что выведет код?

```csharp
int max = int.MaxValue;
Console.WriteLine(unchecked(max + 1));
```

<details><summary>Ответ</summary>

**`-2147483648`**: переполнение переходит через границу. → [Базовая теория](basics.ru.md#переполнение)

</details>

## 6. 🟡 Что вернёт `Math.Abs(int.MinValue)`?

<details><summary>Ответ</summary>

Бросит `OverflowException`: положительного значения нет. → [Базовая теория](basics.ru.md#переполнение)

</details>

## 7. 🟡 Что выведет код?

```csharp
double[] a = [1.0, double.NaN];
Console.WriteLine($"{a.Max()} {a.Min()} {Math.Max(double.NaN, 1)}");
```

<details><summary>Ответ</summary>

**`1 NaN NaN`.** LINQ считает `NaN` самым маленьким. → [Продвинутая теория](advanced.ru.md#особые-значения-double)

</details>

## 8. 🟡 Что вернут `byte.CreateSaturating(300)` и `byte.CreateTruncating(300)`?

<details><summary>Ответ</summary>

**255 и 44.** → [Продвинутая теория](advanced.ru.md#приведения-что-отбрасывается)

</details>

## 9. 🟡 Какие утверждения верны? (несколько ответов)

- A. `(float)16_777_217` равно `16777216`
- B. `-0.0 == 0.0`
- C. `double.NaN == double.NaN`
- D. `1.10m == 1.1m`

<details><summary>Ответ</summary>

**A, B, D.** `NaN` не равен себе через `==`. → [Продвинутая теория](advanced.ru.md#точность-больших-чисел)

</details>

## 10. 🟡 Чему равно `1 << 33` для `int`?

<details><summary>Ответ</summary>

**2**: количество сдвига маскируется по 32. → [Продвинутая теория](advanced.ru.md#биты-и-байты)

</details>

## 11. 🔴 Что выведет `(int)(0.29 * 100)`?

<details><summary>Ответ</summary>

**28**: произведение `28.999999999999996`, дробь отбрасывается. → [Экспертная теория](expert.ru.md#подвохи)

</details>

## 12. 🔴 `new[] { int.MaxValue, 1 }.Sum()` — что будет?

- A. `int.MinValue`
- B. `OverflowException`
- C. `2147483648`
- D. ошибка компиляции

<details><summary>Ответ</summary>

**B**: `Enumerable.Sum` проверяет переполнение, в отличие от обычного сложения. → [Экспертная теория](expert.ru.md#переполнение-в-sum-но-не-в-average)

</details>

## 13. 🔴 Почему `decimal` медленнее `double`?

<details><summary>Ответ</summary>

Арифметика программная (96-битные целые и масштаб), а `double` считается процессором. → [Экспертная теория](expert.ru.md#стоимость)

</details>

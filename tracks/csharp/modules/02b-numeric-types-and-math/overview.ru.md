---
title: "Справочник чисел и математики .NET"
lang: ru
track: csharp
kind: module
doc: overview
slug: 02b-numeric-types-and-math
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [numeric-types, integer-overflow, floating-point, ieee-754, decimal, biginteger, generic-math, simd, rounding, parsing, random-numbers, bit-manipulation]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник чисел и математики .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

Числа — источник самых тихих ошибок: переполнение без исключения, `0.1 + 0.2 != 0.3`, потерянная копейка, разбор, зависящий от культуры. Этот модуль — справочник по всем числовым инструментам .NET 11: типы и литералы, `checked` и приведения, IEEE 754 и `decimal`, округление, `BigInteger` и `Complex`, обобщённая математика, биты, разбор и форматирование, случайные числа, SIMD. Вводное объяснение — в [модуле 02](../02-types-and-variables/overview.ru.md).

## Ключевые идеи

- Целая арифметика по умолчанию не проверяется; `checked` включает проверку, а `MinValue`-случаи бросают всегда.
- `double` — двоичный и приближённый: сравнивайте с допуском; деньги считайте в `decimal`.
- `Math.Round` по умолчанию округляет к чётному.
- Приведение из `double` в целое насыщает, из целого в меньшее — отбрасывает биты; `CreateChecked`/`CreateSaturating` делают намерение явным.
- Разбор и форматирование всегда с культурой.
- `INumber<T>` позволяет писать алгоритм один раз для всех числовых типов.
- `Random` не для секретов; `TensorPrimitives` ускоряет операции над массивами в разы.

## Минимальный пример

```csharp
decimal price = 10m / 3;
Console.WriteLine(decimal.Round(price, 2, MidpointRounding.AwayFromZero));   // 3.33
Console.WriteLine(0.1 + 0.2 == 0.3);                                        // False
int max = int.MaxValue;
Console.WriteLine(unchecked(max + 1));                                      // -2147483648
```

## Когда применять, а когда нет

- ✅ Выбор числового типа, расчёты с деньгами, разбор ошибок точности и переполнения, оптимизация числовых циклов, ревью и собеседование.
- ❌ Первое знакомство с переменными — начните с [модуля 02](../02-types-and-variables/basics.ru.md). Устройство чисел в железе — [computer-architecture 01](../../../computer-architecture/modules/01-data-representation/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | типы и литералы, переполнение, `double` и `decimal`, округление, разбор и форматирование, случайные числа |
| [2. Продвинутая теория](advanced.ru.md) | приведения и насыщение, `NaN` и `-0`, точность, `BigInteger`, `Complex`, обобщённая математика, биты и байты |
| [3. Экспертная теория](expert.ru.md) | устройство IEEE 754 и `decimal`, SIMD, замеры, справочник, подвохи, code review, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md): безопасное среднее, деньги, равенство с допуском, дисперсия, компенсированная сумма, дробь |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Types.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [02 · Типы и переменные](../02-types-and-variables/overview.ru.md)
- Рядом: [02a · Строки и текст](../02a-strings-and-text/overview.ru.md), [12a · Span и память](../12a-span-and-memory/overview.ru.md), [19 · Производительность](../19-performance/overview.ru.md)
- Аналог: [computer-architecture 01 · Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)

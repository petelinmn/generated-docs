---
title: "Запахи кода и рефакторинг: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Запахи кода и рефакторинг: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Процесс рефакторинга

1. **Зафиксировать поведение** тестами (при необходимости — характеризующими).
2. **Сделать один маленький шаг** (переименование, выделение метода, перенос).
3. **Запустить тесты.** Красные — откатить шаг, а не чинить «на ходу».
4. **Закоммитить.** Каждый коммит — рабочее состояние.
5. Повторять, пока запах не исчезнет.

Правило «двух шляп»: в каждый момент вы либо добавляете функциональность, либо рефакторите, но не то и другое одновременно.

## Характеризующие тесты

Когда в унаследованном коде нет тестов, их пишут не по спецификации, а по **фактическому поведению**: подают входные данные, записывают, что код вернул, и закрепляют как ожидаемое (метод «золотого эталона»). Цель — не доказать правильность, а заметить любое изменение при рефакторинге:
```csharp
public static class Legacy
{
    public static string Grade(int score)                       // legacy code with a quirk: 90 is a "B", not an "A"
    {
        if (score > 100 || score < 0) return "invalid";
        if (score > 90) return "A";
        if (score >= 80) return "B";
        if (score >= 60) return "C";
        return "F";
    }
}

public static class Refactored
{
    private static readonly (int Min, string Grade)[] Bands = [(91, "A"), (80, "B"), (60, "C"), (0, "F")];

    public static string Grade(int score) =>
        score is < 0 or > 100 ? "invalid" : Bands.First(b => score >= b.Min).Grade;
}

public static class Demo
{
    public static void Run()
    {
        // characterization test: pin the legacy behaviour on a range of inputs, then compare
        var mismatches = Enumerable.Range(-5, 112).Where(s => Legacy.Grade(s) != Refactored.Grade(s)).ToList();
        Console.WriteLine($"mismatches: {mismatches.Count}");
        Console.WriteLine($"90 -> {Refactored.Grade(90)}, 91 -> {Refactored.Grade(91)}");   // the quirk is preserved
    }
}
```

```python
def legacy_grade(score: int) -> str:             # legacy code with a quirk: 90 is a "B", not an "A"
    if score > 100 or score < 0:
        return "invalid"
    if score > 90:
        return "A"
    if score >= 80:
        return "B"
    if score >= 60:
        return "C"
    return "F"


BANDS = [(91, "A"), (80, "B"), (60, "C"), (0, "F")]


def refactored_grade(score: int) -> str:
    if not 0 <= score <= 100:
        return "invalid"
    return next(grade for minimum, grade in BANDS if score >= minimum)


# characterization test: pin the legacy behaviour on a range of inputs, then compare
mismatches = [s for s in range(-5, 107) if legacy_grade(s) != refactored_grade(s)]
print(f"mismatches: {len(mismatches)}")
print(f"90 -> {refactored_grade(90)}, 91 -> {refactored_grade(91)}")   # the quirk is preserved
```

```text
mismatches: 0
90 -> B, 91 -> A
```

Старая функция относила 90 баллов к «B», а не «A» (строгое сравнение `> 90`). Новая версия сохраняет эту странность: пока нет решения, что это ошибка, рефакторинг её не «чинит». Исправление поведения — отдельный шаг с отдельным коммитом.

## Подвохи при рефакторинге

Даже безобидные преобразования могут менять поведение:

**Порядок вычислений с плавающей точкой.** Перестановка слагаемых может изменить результат:
```csharp
public static class Demo
{
    public static void Run()
    {
        double a = 0.1, b = 0.2, c = 0.3;
        Console.WriteLine((a + b) + c);          // 0.6000000000000001
        Console.WriteLine(a + (b + c));          // 0.6  -- the "same" expression, reordered
        Console.WriteLine((a + b) + c == a + (b + c));

        decimal x = 0.1m, y = 0.2m, z = 0.3m;
        Console.WriteLine((x + y) + z == x + (y + z));   // decimal does not have this problem here
    }
}
```

```python
a, b, c = 0.1, 0.2, 0.3
print((a + b) + c)                               # 0.6000000000000001
print(a + (b + c))                               # 0.6  -- the "same" expression, reordered
print((a + b) + c == a + (b + c))

from decimal import Decimal
x, y, z = Decimal("0.1"), Decimal("0.2"), Decimal("0.3")
print((x + y) + z == x + (y + z))                # Decimal does not have this problem here
```

```text
0.6000000000000001
0.6
False
True
```

Для денег используйте `decimal` (C#) или `Decimal` (Python): в этом примере порядок на них не влияет.

**Отложенные вычисления.** Замена цикла на LINQ или генератор откладывает выполнение и меняет момент побочных эффектов:
```csharp
public static class Demo
{
    public static void Run()
    {
        var log = new List<string>();
        int Square(int n) { log.Add($"square({n})"); return n * n; }

        // original loop: runs immediately
        var eager = new List<int>();
        foreach (var n in new[] { 1, 2 }) eager.Add(Square(n));
        Console.WriteLine($"loop:  {log.Count} calls right away");

        log.Clear();
        // "refactored" to LINQ: nothing runs until the result is enumerated
        var lazy = new[] { 1, 2 }.Select(Square);
        Console.WriteLine($"LINQ:  {log.Count} calls right away");
        Console.WriteLine($"first enumeration:  {lazy.Sum()} ({log.Count} calls)");
        Console.WriteLine($"second enumeration: {lazy.Sum()} ({log.Count} calls)");   // side effects run again
    }
}
```

```python
log = []


def square(n: int) -> int:
    log.append(f"square({n})")
    return n * n


eager = [square(n) for n in (1, 2)]              # list comprehension: runs immediately
print(f"list:       {len(log)} calls right away")

log.clear()
lazy = (square(n) for n in (1, 2))               # "refactored" to a generator: nothing runs yet
print(f"generator:  {len(log)} calls right away")
print(f"first pass:  {sum(lazy)} ({len(log)} calls)")
print(f"second pass: {sum(lazy)} ({len(log)} calls)")   # the generator is exhausted: sums to 0
```

```text
loop:  2 calls right away
LINQ:  0 calls right away
first enumeration:  5 (2 calls)
second enumeration: 5 (4 calls)
```

Вывод Python:

```text
list:       2 calls right away
generator:  0 calls right away
first pass:  5 (2 calls)
second pass: 0 (2 calls)
```

В C# ленивая последовательность выполняет побочные эффекты **заново при каждом переборе** (4 вызова вместо 2), а генератор Python одноразовый: второй проход пуст. Если важны побочные эффекты или повторный обход, материализуйте результат (`ToList()`, `list(...)`).

## Технический долг

Технический долг — накопленные компромиссы, которые удорожают будущие изменения. Запахи — его видимые признаки. Практика: исправлять мелкие запахи по ходу работы («правило бойскаута»: оставь код чище, чем нашёл), а крупные — планировать отдельно и объяснять бизнесу через цену изменений. Не всякий долг плох: сознательный компромисс ради срока допустим, если он записан и у него есть план погашения.

## Как выбрать приём

| Запах | Первый приём |
|---|---|
| Длинный метод | Extract Method |
| Большой класс | Extract Class |
| `switch` по типу | полиморфизм (или Strategy/State) |
| Длинный список параметров | Parameter Object |
| Метод завидует чужим данным | Move Method |
| Одержимость примитивами | объект-значение |
| Дублирование | Extract Method, затем подъём в общее место |

## Лучшие практики

- Рефакторьте под защитой тестов, маленькими шагами.
- Используйте автоматические рефакторинги IDE: они меняют все ссылки согласованно.
- Не смешивайте рефакторинг и изменение поведения в одном коммите.
- Давайте методам и классам имена, которые объясняют намерение.
- Начинайте с запаха, а не с паттерна.

## Частые ошибки

- ❌ «Исправить» странное поведение при рефакторинге → ✅ зафиксировать, обсудить, исправить отдельно.
- ❌ Заменить цикл ленивым выражением, не проверив побочные эффекты → ✅ материализовать результат.
- ❌ Переписать модуль целиком вместо шагов → ✅ постепенная замена.
- ❌ Раздробить код на десятки микро-методов без смысла → ✅ выделять по смыслу, а не по числу строк.

## Связанные материалы

- Раньше: [базовая теория](basics.ru.md), [01 · SOLID](../01-solid/advanced.ru.md), [02 · Базовые принципы проектирования](../02-core-principles/advanced.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Следующий модуль: [09 · Паттерны доступа к данным](../09-data-access-patterns/overview.ru.md)

## Источники

- [Refactoring Catalog (Martin Fowler)](https://refactoring.com/catalog/)
- [Deferred execution — LINQ](https://learn.microsoft.com/en-us/dotnet/csharp/linq/get-started/introduction-to-linq-queries)
- [Floating point arithmetic: issues and limitations — Python](https://docs.python.org/3/tutorial/floatingpoint.html)
- [decimal — Decimal fixed-point and floating-point arithmetic](https://docs.python.org/3/library/decimal.html)

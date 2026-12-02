---
title: "Паттерны и идиомы языков: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Паттерны и идиомы языков: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Паттерн и его форма

Паттерн отвечает на вопрос «как решить повторяющуюся проблему». GoF отвечали классами и интерфейсами, потому что других средств не было. В языке с функциями первого класса то же решение короче.

| Паттерн | Классическая форма | Идиоматичная форма |
|---|---|---|
| Strategy | интерфейс и класс на алгоритм | функция или делегат |
| Command | класс с `Execute` | функция или замыкание |
| Decorator | класс-обёртка | функция высшего порядка, `@decorator` |
| Iterator | класс с `MoveNext` | `yield` (генератор) |
| Visitor | `Accept` и `Visit` | сопоставление с образцом |

## Strategy как функция

Класс с единственным методом без состояния — это функция. Передайте её параметром или положите в словарь по имени:
```csharp
// Classic Strategy: an interface and a class per algorithm
public interface IDiscount { decimal Apply(decimal price); }
public class TenPercent : IDiscount { public decimal Apply(decimal p) => p * 0.9m; }

// Idiomatic: a delegate is the strategy
public static class Demo
{
    static decimal Checkout(decimal price, Func<decimal, decimal> discount) => discount(price);

    public static void Run()
    {
        Console.WriteLine($"class: {Checkout(100m, new TenPercent().Apply)}");
        Console.WriteLine($"lambda: {Checkout(100m, p => p - 5m)}");
        var rules = new Dictionary<string, Func<decimal, decimal>>
        {
            ["ten"] = p => p * 0.9m,
            ["flat"] = p => p - 5m,
        };
        Console.WriteLine($"by name: {Checkout(100m, rules["flat"])}");
    }
}
```

```python
# Classic Strategy: a class per algorithm
class TenPercent:
    def apply(self, price): return price * 0.9

# Idiomatic: a function is the strategy
def checkout(price, discount): return discount(price)

print(f"class: {checkout(100, TenPercent().apply)}")
print(f"lambda: {checkout(100, lambda p: p - 5)}")
rules = {"ten": lambda p: p * 0.9, "flat": lambda p: p - 5}
print(f"by name: {checkout(100, rules['flat'])}")
```

```text
class: 90.0
lambda: 95
by name: 95
```

Класс `TenPercent` и лямбда `p => p - 5` взаимозаменяемы для `Checkout`. Выбор по имени из словаря заменяет фабрику. Это [Strategy](../06-behavioral-patterns-2/basics.ru.md) без иерархии. Вывод Python отличается только типом числа (`90.0` и `95`), потому что `*` с `0.9` даёт `float`.

## Decorator как функция высшего порядка

Обёртка вокруг функции добавляет поведение, не меняя её. В Python для этого есть синтаксис `@`; в C# обёртку пишут функцией, возвращающей функцию:
```csharp
// Decorator as a higher-order function: wrap any Func with timing-like logging
public static class Demo
{
    static Func<int, int> WithLog(Func<int, int> inner, List<string> log) => x =>
    {
        log.Add($"call({x})");
        var r = inner(x);
        log.Add($"result={r}");
        return r;
    };

    public static void Run()
    {
        var log = new List<string>();
        var square = WithLog(x => x * x, log);
        square(4);
        Console.WriteLine(string.Join(" | ", log));
    }
}
```

```python
import functools

# Decorator as a higher-order function: the language has syntax for it
def with_log(log):
    def deco(fn):
        @functools.wraps(fn)
        def wrapper(x):
            log.append(f"call({x})")
            r = fn(x)
            log.append(f"result={r}")
            return r
        return wrapper
    return deco

log = []

@with_log(log)
def square(x): return x * x

square(4)
print(" | ".join(log), "| name:", square.__name__)
```

```text
call(4) | result=16
```

Вывод Python:

```text
call(4) | result=16 | name: square
```

`functools.wraps` сохраняет имя и документацию исходной функции (`square.__name__` остался `square`). Без него `__name__` был бы `wrapper`. Это [Decorator](../04-structural-patterns/basics.ru.md) без класса-обёртки.

## Iterator как генератор

Метод с `yield return` (C#) или `yield` (Python) сам превращается в итератор с сохранением состояния. Выполнение **ленивое**: тело не стартует, пока не начали перебор, и останавливается, когда потребителю хватило:
```csharp
// Iterator pattern: yield return writes the state machine for you
public static class Demo
{
    static IEnumerable<int> Evens(int limit)
    {
        for (var i = 0; i < limit; i++)
        {
            if (i % 2 == 0) { Console.WriteLine($"  producing {i}"); yield return i; }
        }
    }

    public static void Run()
    {
        var seq = Evens(6);                       // nothing runs yet: iteration is lazy
        Console.WriteLine("created");
        foreach (var x in seq.Take(2)) Console.WriteLine($"got {x}");
    }
}
```

```python
# Iterator pattern: a generator keeps its state between yields
def evens(limit):
    for i in range(limit):
        if i % 2 == 0:
            print(f"  producing {i}")
            yield i

seq = evens(6)                       # nothing runs yet: iteration is lazy
print("created")
for n, x in zip(range(2), seq):
    print(f"got {x}")
```

```text
created
  producing 0
got 0
  producing 2
got 2
```

Строка `created` напечатана до `producing 0`, а `producing 4` не появилась вовсе: потребитель взял два элемента. Это [Iterator](../06-behavioral-patterns-2/basics.ru.md) без класса.

## Типичные ошибки новичков

- ❌ Интерфейс и класс на каждую стратегию в Python → ✅ функция.
- ❌ Забыть `functools.wraps` в декораторе → ✅ использовать его, чтобы сохранить имя и документацию.
- ❌ Ждать, что генератор выполнится при создании → ✅ помнить о ленивости.
- ❌ Переиспользовать исчерпанный генератор → ✅ создавать новый.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Структурные паттерны](../04-structural-patterns/basics.ru.md), [06 · Поведенческие паттерны, часть 2](../06-behavioral-patterns-2/basics.ru.md)
- В C#: [Делегаты, события, лямбды](../../../csharp/modules/09-delegates-events-lambdas/basics.ru.md)

## Источники

- [Lambda expressions — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)
- [yield statement — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Generator expressions and yield — Python Glossary](https://docs.python.org/3/glossary.html#term-generator)
- [functools.wraps — Python docs](https://docs.python.org/3/library/functools.html#functools.wraps)

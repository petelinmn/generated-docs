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
status: draft
updated: 2026-12-24
---

# Паттерны и идиомы языков: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Паттерны из книги Gang of Four (GoF) появились для языков без функций первого класса, поэтому описывают всё через классы и интерфейсы. В современных языках многие из них сводятся к функции, замыканию или генератору. Модуль показывает, как выглядят стратегия, декоратор, итератор и команда в идиоматичной форме, и когда класс всё же нужен; сквозной сценарий на скидках и повторных запросах сравнивает классическую и функциональную записи. Опирается на паттерны из модулей [04](../04-structural-patterns/basics.ru.md), [05](../05-behavioral-patterns-1/basics.ru.md) и [06](../06-behavioral-patterns-2/basics.ru.md): здесь те же идеи записываются короче.

К концу модуля читатель умеет:

- заменить класс-стратегию функцией или словарём функций;
- написать декоратор с параметрами и сохранить имя функции;
- заменить класс-итератор генератором;
- назвать случаи, когда класс остаётся лучше функции.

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

## Аналогия: рецепт и рецепт-карточка

Идею «как приготовить суп» можно записать двадцатью страницами с главами и приложениями, а можно одной карточкой. Суть та же, а форма зависит от того, что у повара под рукой. Паттерн — это суть; класс — лишь одна из форм записи.

```mermaid
flowchart LR
    P[pattern idea] --> C[class form: interface + classes]
    P --> F[function form: lambda, closure, generator]
    C --> U1[state or several methods]
    F --> U2[one stateless action]
```

## Сценарий: скидки, повторы и обратный отсчёт

`Discount` и `TenPercent` — классическая стратегия, рядом `lambda` и словарь `RULES` — то же самое функциями. `counted` и `retry` — декораторы: первый считает вызовы, второй повторяет при `ConnectionError`. `CountDown` и `countdown` — итератор классом и генератором. `make_command` возвращает команду как замыкание. Скрипт `idioms.py` использует только стандартную библиотеку (Python 3.13):

```python
import functools
from abc import ABC, abstractmethod

# Strategy: classic class vs a function.
class Discount(ABC):
    @abstractmethod
    def apply(self, price): ...
class TenPercent(Discount):
    def apply(self, price): return price * 0.9
def checkout(price, discount): return discount(price)
print("class:", checkout(100, TenPercent().apply))
print("lambda:", checkout(100, lambda p: p - 5))
RULES = {"ten": lambda p: p * 0.9, "flat": lambda p: p - 5}
print("by name:", checkout(100, RULES["flat"]))

# Decorator: a higher-order function with a closure.
def counted(fn):
    @functools.wraps(fn)
    def wrapper(*a, **k):
        wrapper.calls += 1
        return fn(*a, **k)
    wrapper.calls = 0
    return wrapper
def retry(times):
    def deco(fn):
        @functools.wraps(fn)
        def wrapper(*a, **k):
            for i in range(times):
                try: return fn(*a, **k)
                except ConnectionError:
                    if i == times - 1: raise
        return wrapper
    return deco
state = {"n": 0}
@retry(3)
@counted
def fetch():
    state["n"] += 1
    if state["n"] < 3: raise ConnectionError
    return "ok"
print("retry:", fetch(), "| name kept:", fetch.__name__)

# Iterator: a generator instead of a class with __next__.
class CountDown:
    def __init__(self, n): self.n = n
    def __iter__(self): return self
    def __next__(self):
        if self.n == 0: raise StopIteration
        self.n -= 1; return self.n + 1
def countdown(n):
    while n:
        yield n; n -= 1
print("class vs generator:", list(CountDown(3)), list(countdown(3)))
g = (x * x for x in range(10**9))                  # lazy: no billion-item list
print("lazy first three:", [next(g) for _ in range(3)])

# Command as a closure.
log = []
def make_command(msg): return lambda: log.append(msg)
for c in (make_command("a"), make_command("b")): c()
print("closures:", log)
```

```text
class: 90.0
lambda: 95
by name: 95
retry: ok | name kept: fetch
class vs generator: [3, 2, 1] [3, 2, 1]
lazy first three: [0, 1, 4]
closures: ['a', 'b']
```

### Разбор

- Стратегия: три записи дают тот же вид результата — `checkout` принимает любой вызываемый объект. Класс `TenPercent` понадобился бы, если бы у скидки были состояние или несколько связанных методов; для одной формулы он — лишний шаблонный код. Результат `90.0` у класса и `95` у функции отличается только формулой.
- Декоратор: `@retry(3)` над `@counted` повторяет вызов, пока не получится (`retry: ok`, две попытки провалились на `ConnectionError`). Благодаря `functools.wraps` имя функции сохранилось (`name kept: fetch`), иначе в журналах и отладчике появилось бы безликое `wrapper`.
- Итератор: класс и генератор дают одинаковый результат `[3, 2, 1]`, но генератор короче и хранит состояние сам. Генераторное выражение `x * x for x in range(10**9)` не создаёт миллиард элементов — три значения получены лениво (`[0, 1, 4]`). Команда как замыкание: `make_command("a")` запоминает аргумент, поэтому `log` содержит `['a', 'b']`.

## Когда что использовать

| Паттерн | Форма-функция | Когда нужен класс |
|---|---|---|
| стратегия | функция, лямбда, словарь | у алгоритма состояние или несколько методов |
| команда | замыкание | нужна отмена (`undo`) и история |
| декоратор | функция высшего порядка | нужно хранить состояние между вызовами |
| итератор | генератор | сложное поведение, несколько методов обхода |
| посетитель | сопоставление с образцом | набор операций открыт для расширения третьими сторонами |

Сравнение: в Java до появления лямбд и в C# до делегатов классы были единственным способом; в Python, JavaScript и современном C# достаточно функций. Не нужно механически превращать каждый паттерн в функцию: если у объекта есть состояние и несколько операций, класс остаётся ясным. См. также [функции высшего порядка в Python](../../../python/modules/08-comprehensions-and-functional/basics.ru.md).

## Попробуйте сами

1. Уберите `@functools.wraps` у декоратора. Что станет с `fetch.__name__`?
2. Постройте `fs = [lambda: i for i in range(3)]` и вызовите каждую. Что получите?
3. Когда `TenPercent` лучше лямбды?

<details>
<summary>Ответы</summary>

1. Имя заменится на имя внутренней функции (`w` или `wrapper`), строка документации потеряется; отладка и журналы станут менее понятными.
2. `[2, 2, 2]`: замыкание хранит переменную, а не её значение на момент создания, и все лямбды видят последнее `i`. Исправление — `lambda i=i: i` или `functools.partial`.
3. Когда у скидки есть состояние (например, лимит применений), несколько связанных методов или нужно проверять тип через `isinstance`; лямбда выражает только одно вычисление.

</details>

## Итоги

- Паттерн — идея, а класс — одна из форм; в языках с функциями первого класса формы короче.
- Стратегия и команда сводятся к функции или замыканию, декоратор — к функции высшего порядка, итератор — к генератору.
- Замыкания хранят переменные, а не значения: помните о позднем связывании.
- Класс нужен, когда есть состояние или несколько связанных операций.

**Дальше:** приёмы внутри программы описаны; как проектировать веб-интерфейс программы по правилам REST — в модуле [«REST-архитектура»](../15-rest-architecture/basics.ru.md), а о том, как писать код, который легко проверять, — в модуле [«Проектирование для тестируемости»](../14-designing-for-testability/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Структурные паттерны](../04-structural-patterns/basics.ru.md), [06 · Поведенческие паттерны, часть 2](../06-behavioral-patterns-2/basics.ru.md)
- В C#: [Делегаты, события, лямбды](../../../csharp/modules/09-delegates-events-lambdas/basics.ru.md)

## Источники

- [Lambda expressions — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions)
- [yield statement — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
- [Generator expressions and yield — Python Glossary](https://docs.python.org/3/glossary.html#term-generator)
- [functools.wraps — Python docs](https://docs.python.org/3/library/functools.html#functools.wraps)

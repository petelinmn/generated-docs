---
title: "Паттерны и идиомы языков: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Паттерны и идиомы языков: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Visitor и сопоставление с образцом

[Visitor](../06-behavioral-patterns-2/advanced.ru.md) добавляет операции над **закрытым** набором типов, не меняя их. Сопоставление с образцом (`switch` по типам в C#, `match` в Python) решает ту же задачу в одном месте:
```csharp
// Visitor replaced by pattern matching over a closed set of types
public abstract record Shape;
public record Circle(double R) : Shape;
public record Rect(double W, double H) : Shape;

public static class Demo
{
    static double Area(Shape s) => s switch
    {
        Circle c => Math.Round(Math.PI * c.R * c.R, 2),
        Rect r => r.W * r.H,
        _ => throw new ArgumentException("unknown shape"),
    };

    public static void Run()
    {
        foreach (var s in new Shape[] { new Circle(1), new Rect(2, 3) })
            Console.WriteLine($"{s.GetType().Name}: {Area(s)}");
    }
}
```

```python
import math
from dataclasses import dataclass

# Visitor replaced by structural pattern matching
@dataclass
class Circle: r: float

@dataclass
class Rect:
    w: float
    h: float

def area(s):
    match s:
        case Circle(r=r): return round(math.pi * r * r, 2)
        case Rect(w=w, h=h): return w * h
        case _: raise ValueError("unknown shape")

for s in (Circle(1), Rect(2, 3)):
    print(f"{type(s).__name__}: {area(s)}")
```

```text
Circle: 3.14
Rect: 6
```

Вывод Python:

```text
Circle: 3.14
Rect: 6
```

Новая операция (периметр) — ещё одна функция с `switch`, без изменения классов. Цена: новый тип требует поправить каждый `switch`. Visitor и сопоставление хороши, когда типы стабильны, а операции растут; полиморфизм — когда растут типы (**проблема выражения**, expression problem).

## Соответствие паттернов и конструкций

| Паттерн | C# | Python |
|---|---|---|
| Strategy, Command | `Func<>`, `Action<>`, лямбда | функция, `lambda` |
| Decorator | функция высшего порядка | `@decorator`, `functools.wraps` |
| Iterator | `yield return`, `IEnumerable<T>` | `yield`, протокол итератора |
| Observer | `event`, делегаты | список функций-обработчиков |
| Visitor | `switch` по типам | `match`/`case` |
| Template Method | метод с делегатом-параметром | функция с функцией-параметром |
| Singleton | DI-контейнер, `static` | модуль |
| Factory | статический метод, делегат-фабрика | функция, класс как вызываемый |
| Adapter | обёртка или методы расширения | функция-адаптер, `Protocol` |

Модуль в Python — естественный Singleton: код выполняется один раз при первом импорте. Классический Singleton в Python почти не нужен.

## Когда класс лучше функции

- **Есть состояние и несколько операций,** которые вместе поддерживают инвариант.
- **Нужен интерфейс с несколькими реализациями,** и вызывающий код использует несколько методов.
- **Нужна регистрация и жизненный цикл** (создание, освобождение ресурсов).
- **Команде удобнее явная форма:** паттерн по имени проще обсуждать на ревью.

Замыкание с изменяемым состоянием (счётчик в `nonlocal` или захваченной переменной) — повод задуматься: это класс, которому не дали имени.

## Как выбрать

| Задача | Выбор |
|---|---|
| Один алгоритм подменяется | функция |
| Алгоритмов несколько методов | интерфейс или `Protocol` |
| Операции растут, типы стабильны | сопоставление с образцом |
| Типы растут, операции стабильны | полиморфизм |
| Нужна ленивая последовательность | генератор |

## Лучшие практики

- Называйте паттерн в комментарии или имени, даже если реализация — функция.
- Предпочитайте функцию, пока не появилось состояние.
- Сохраняйте метаданные в декораторах (`functools.wraps`).
- Не смешивайте стили: придерживайтесь идиом языка.

## Частые ошибки

- ❌ Visitor с `Accept` в C# при закрытом наборе записей → ✅ `switch`.
- ❌ Захват изменяемой переменной цикла в замыкании → ✅ копировать значение явно.
- ❌ Singleton-класс в Python → ✅ модуль или передача зависимости.

## Связанные материалы

- Раньше: [базовая теория](basics.ru.md), [06 · Поведенческие паттерны, часть 2](../06-behavioral-patterns-2/advanced.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Pattern matching — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns)
- [match statement — Python docs](https://docs.python.org/3/reference/compound_stmts.html#the-match-statement)
- [Expression problem (Wikipedia)](https://en.wikipedia.org/wiki/Expression_problem)

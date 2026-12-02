---
title: "Паттерны и идиомы языков"
lang: ru
track: software-design
kind: module
doc: overview
slug: 13-patterns-and-language-idioms
part: 3
levels: [1, 2, 3, 4]
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Паттерны и идиомы языков

🌐 **Русский** · [English](overview.en.md)

> Многие паттерны GoF в современных C# и Python сворачиваются в одну языковую конструкцию: функцию, замыкание, декоратор, генератор, сопоставление с образцом.

## Коротко

Паттерны GoF описаны в 1994 году для языков без функций первого класса, генераторов и сопоставления с образцом. Паттерн — это **решение повторяющейся проблемы**, а не обязательная структура классов. Если язык решает проблему встроенной конструкцией, отдельная иерархия классов становится церемонией. [Strategy](../06-behavioral-patterns-2/overview.ru.md) превращается в функцию, [Decorator](../04-structural-patterns/overview.ru.md) — в декоратор функции, [Iterator](../06-behavioral-patterns-2/overview.ru.md) — в генератор, [Visitor](../06-behavioral-patterns-2/overview.ru.md) — в сопоставление с образцом. Идея паттерна остаётся, форма меняется. Знать оба уровня нужно, чтобы читать чужой код, общаться на языке паттернов и не писать лишнего.

## Ключевые идеи

- **Паттерн — идея, не шаблон кода:** форма зависит от возможностей языка.
- **Функции первого класса** заменяют Strategy, Command, Template Method и часть Observer.
- **Замыкание** хранит состояние вместо класса с одним методом.
- **Декоратор функции** (`@decorator` в Python, функция высшего порядка в C#) заменяет класс-обёртку.
- **Генератор** (`yield`) заменяет ручной Iterator.
- **Сопоставление с образцом** заменяет Visitor для закрытого набора типов.
- **Класс остаётся уместным,** когда у объекта есть состояние, несколько операций и инварианты.

## Минимальный пример

Стратегия как функция, без интерфейса и класса:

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

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что взять |
|---|---|
| Один метод, нет состояния | функция вместо класса |
| Нужно хранить состояние и несколько операций | класс |
| Расширяемый набор типов | полиморфизм (интерфейс) |
| Закрытый набор типов, много операций | сопоставление с образцом |
| Обход структуры лениво | генератор |
| Команда общается на языке GoF | называть паттерн, реализовать идиоматично |

- ❌ Не тащите в Python иерархию классов «как в Java»: это неидиоматично.
- ❌ Не заменяйте класс замыканием, если нужны состояние и несколько операций.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Strategy и Decorator как функции, генераторы вместо Iterator |
| [2. Продвинутая теория](advanced.ru.md) | Visitor и сопоставление с образцом, соответствие паттернов и конструкций, когда класс лучше |
| [3. Экспертная теория](expert.ru.md) | справочник соответствий, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 13-patterns-and-language-idioms level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 13-patterns-and-language-idioms level 6` |

## Связанные материалы

- Пререквизиты: [04 · Структурные паттерны](../04-structural-patterns/overview.ru.md), [05 · Поведенческие паттерны, часть 1](../05-behavioral-patterns-1/overview.ru.md), [06 · Поведенческие паттерны, часть 2](../06-behavioral-patterns-2/overview.ru.md)
- Дальше: [14 · Проектирование для тестируемости](../14-designing-for-testability/overview.ru.md)
- В C#: [Делегаты, события, лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- В Python: [Управление потоком и функции](../../../python/modules/03-control-flow-and-functions/overview.ru.md)

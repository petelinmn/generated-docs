---
title: "Поведенческие паттерны, часть 1: экспертный уровень"
lang: ru
track: software-design
kind: module
doc: expert
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Поведенческие паттерны, часть 1: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую](advanced.ru.md) теорию. Из 11 поведенческих паттернов GoF здесь пять; остальные шесть — в [модуле 06](../06-behavioral-patterns-2/overview.ru.md).

## Справочник

### Паттерны группы

| Паттерн | Назначение | Участники | Когда |
|---|---|---|---|
| **Strategy** | взаимозаменяемые алгоритмы | `Context`, `Strategy` | подмена алгоритма |
| **Observer** | рассылка изменений подписчикам | `Subject`, `Observer` | один источник, много получателей |
| **Command** | запрос как объект | `Command`, `Invoker`, `Receiver` | очередь, журнал, отмена |
| **State** | поведение зависит от состояния | `Context`, `State` | жизненный цикл, автоматы |
| **Template Method** | скелет в базе, шаги в подклассах | абстрактный класс, подклассы | фиксированный порядок шагов |

### Сходства и различия

| Пара | Что общего | Что различает |
|---|---|---|
| Strategy и State | контекст делегирует объекту | стратегию выбирает клиент, состояние меняется само |
| Strategy и Template Method | оба варьируют алгоритм | композиция против наследования |
| Command и Strategy | оба — объект-действие | команда — конкретный запрос с данными и отменой, стратегия — способ |
| Observer и Command | оба развязывают отправителя и получателя | наблюдатель — широковещание, команда — один адресат |

### Идиомы: C# и Python

| Паттерн | C# | Python |
|---|---|---|
| Strategy | интерфейс, `Func<...>`, `IComparer<T>` | функция, `key=` у `sorted` |
| Observer | `event`, `IObservable<T>` | список обратных вызовов, сигналы библиотек |
| Command | интерфейс `ICommand`, делегаты в очереди | класс с `execute/undo`, `functools.partial` |
| State | классы состояний, `switch`-выражение | классы или `enum` и таблица |
| Template Method | абстрактный класс, не виртуальный метод-скелет | `ABC` и `@abstractmethod` |

## Внутреннее устройство

- **`event` в C# — это делегат с ограниченным доступом.** Многоадресный делегат неизменяем: `+=` создаёт новый делегат, поэтому вызов идёт по снимку (проверено: самоотписка не пропустила `B`).
- **В Python рассылка по живому списку чувствительна к удалению** (проверено: самоотписка `A` пропустила `B`).
- **Command — это замыкание плюс данные.** Любая отложенная функция (`partial`, лямбда с захваченными данными) — команда без `Undo`.
- **State — частный случай Strategy** с переходами: состояние само возвращает следующее состояние (проверено: `Order.Pay` заменяет объект состояния).
- **Template Method — инверсия управления:** базовый класс вызывает код подкласса, а не наоборот («принцип Голливуда»).

## Подвохи

### 1. Самоотписка во время рассылки

Подписчик `A` отписывается сам при вызове. В C# остальные получили событие, в Python — при обходе живого списка потеряли `B`:
```csharp
public class Subject
{
    public event Action? Fired;
    public void Fire() => Fired?.Invoke();
}

public static class Demo
{
    public static void Run()
    {
        var subject = new Subject();
        Action? once = null;
        once = () => { Console.WriteLine("A (unsubscribes itself)"); subject.Fired -= once; };
        subject.Fired += once;
        subject.Fired += () => Console.WriteLine("B");
        subject.Fired += () => Console.WriteLine("C");

        subject.Fire();
        Console.WriteLine("--");
        subject.Fire();
    }
}
```

```python
class Subject:
    def __init__(self) -> None:
        self.subscribers = []

    def fire(self) -> None:
        for callback in self.subscribers:         # iterating the live list
            callback()

    def fire_safe(self) -> None:
        for callback in list(self.subscribers):   # iterating a snapshot
            callback()


def make(subject: Subject):
    def once() -> None:
        print("A (unsubscribes itself)")
        subject.subscribers.remove(once)
    return once


for method in ("fire", "fire_safe"):
    subject = Subject()
    subject.subscribers += [make(subject), lambda: print("B"), lambda: print("C")]
    print(f"{method}:")
    getattr(subject, method)()
```

```text
A (unsubscribes itself)
B
C
--
B
C
```

Вывод Python:

```text
fire:
A (unsubscribes itself)
C
fire_safe:
A (unsubscribes itself)
B
C
```

Рассылка по живому списку (`fire`) пропустила `B`: после удаления `A` элементы сдвинулись, а итератор перешёл к следующему индексу. Копия списка (`fire_safe`) решает проблему.

### 2. Забытая подписка

Событие хранит ссылку на подписчика, поэтому короткоживущий объект, подписанный на долгоживущий источник, не освободится, пока не отпишется. Это самая частая утечка памяти при использовании Observer.

### 3. Исключение подписчика прерывает рассылку

Если подписчик бросает исключение, остальные не получат событие (в C# при вызове `Invoke` многоадресного делегата исключение прерывает цепочку). Решите политику заранее: перехватывать и логировать у каждого или собирать исключения.

### 4. Undo через «обратное действие»

Команда «удалить символ» не может отменить сама себя, не зная удалённого символа. Команда обязана сохранять то, что нужно для отката.

## Компромиссы и альтернативы

- **Strategy против `if`/`switch`:** при двух стабильных вариантах `if` проще; стратегия оправдана, когда варианты растут или подменяются тестом.
- **Observer против прямого вызова:** развязка стоит неочевидного потока управления: труднее читать и отлаживать.
- **Command против простой функции:** если не нужны отмена, очередь и журнал, хватит функции.
- **State против `enum` и таблицы:** классы состояний полезны при разном поведении, таблицы — при разных переходах.
- **Template Method против Strategy:** композиция гибче, наследование проще для двух-трёх подклассов.

## Вопросы с собеседований

<details><summary>1. Что делает паттерн Strategy?</summary>

Выносит взаимозаменяемые алгоритмы в отдельные объекты с общим интерфейсом, а контекст получает нужный снаружи.

→ [Основы](basics.ru.md#strategy--взаимозаменяемые-алгоритмы)

</details>

<details><summary>2. Чем State отличается от Strategy?</summary>

Структура похожа. Стратегию выбирает клиент и она редко меняется; состояние меняется во время жизни объекта, а переходы между состояниями — часть модели.

→ [Продвинутая теория](advanced.ru.md#strategy-и-state-похожи-но-разные)

</details>

<details><summary>3. Как реализован Observer в C#?</summary>

Через `event` — инкапсулированный многоадресный делегат: снаружи доступны `+=` и `-=`, вызывать событие может только владелец.

→ [Продвинутая теория](advanced.ru.md#события-в-c-и-python)

</details>

<details><summary>4. Подвох: что произойдёт, если подписчик отпишется во время рассылки в Python?</summary>

При обходе живого списка следующий подписчик пропускается (индекс сдвигается). Рассылайте по копии списка.

→ [Экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>5. Почему забытая подписка — утечка памяти?</summary>

Источник хранит сильную ссылку на подписчика, и тот остаётся достижимым, пока не отпишется.

→ [Продвинутая теория](advanced.ru.md#события-в-c-и-python)

</details>

<details><summary>6. Зачем нужен паттерн Command?</summary>

Превращает запрос в объект: его можно поставить в очередь, записать в журнал, отложить, сериализовать и отменить.

→ [Основы](basics.ru.md#command--действие-как-объект)

</details>

<details><summary>7. Как реализовать отмену (Undo)?</summary>

Команды сохраняют данные для отката (предыдущее значение) и кладутся в стек; Undo берёт последнюю и вызывает её `Undo`. Для Redo — второй стек.

→ [Продвинутая теория](advanced.ru.md#command-с-отменой-и-очередью)

</details>

<details><summary>8. Подвох: почему Command-«обратное действие» ненадёжно?</summary>

Не всякое действие однозначно обратимо без знания прежнего состояния (удалённый символ). Надёжнее сохранить снимок.

→ [Экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>9. Что такое Template Method и «принцип Голливуда»?</summary>

Базовый класс задаёт порядок шагов и вызывает код подкласса («не звоните нам, мы позвоним вам»).

→ [Основы](basics.ru.md#template-method--скелет-алгоритма)

</details>

<details><summary>10. Template Method или Strategy?</summary>

Template Method — наследование, выбор при создании подкласса; Strategy — композиция, выбор во время выполнения. Если вариативность нужна на ходу, берите Strategy.

→ [Продвинутая теория](advanced.ru.md#template-method-против-strategy)

</details>

<details><summary>11. Когда лучше `enum` и таблица, чем State?</summary>

Когда состояния отличаются в основном допустимыми переходами, а поведение у них одинаковое.

→ [Продвинутая теория](advanced.ru.md#strategy-и-state-похожи-но-разные)

</details>

<details><summary>12. Подвох: почему в C# метод-скелет Template Method делают не виртуальным?</summary>

Чтобы подкласс не мог нарушить порядок шагов: переопределяются только шаги и хуки.

→ [Основы](basics.ru.md#template-method--скелет-алгоритма)

</details>

## Шпаргалка

| Паттерн | В одной фразе |
|---|---|
| Strategy | алгоритм — зависимость |
| Observer | источник не знает подписчиков |
| Command | действие как объект: очередь, журнал, отмена |
| State | поведение — в классах состояний |
| Template Method | скелет в базе, шаги в подклассах |

## Связанные материалы

- Раньше: [базовая](basics.ru.md) и [продвинутая теория](advanced.ru.md)
- Следующий модуль: [06 · Поведенческие паттерны GoF, часть 2](../06-behavioral-patterns-2/overview.ru.md)
- Раньше по треку: [04 · Структурные паттерны](../04-structural-patterns/expert.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Events — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/)
- [weakref — Weak references](https://docs.python.org/3/library/weakref.html)

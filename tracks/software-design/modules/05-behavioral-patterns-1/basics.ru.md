---
title: "Поведенческие паттерны, часть 1: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Поведенческие паттерны, часть 1: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Зачем нужны поведенческие паттерны

Структурные паттерны отвечают на вопрос «как соединить объекты», поведенческие — «кто что делает и как они общаются». Они убирают из кода разросшиеся `if`/`switch` по типу или состоянию и жёсткие связи «кто кого вызывает». Опора — [открытость/закрытость](../01-solid/basics.ru.md) и [инверсия зависимостей](../01-solid/basics.ru.md).

| Паттерн | Вопрос, на который отвечает |
|---|---|
| Strategy | как подменять алгоритм без `if` по типу |
| Observer | как оповестить многих об изменении, не зная кого |
| Command | как превратить действие в объект: очередь, журнал, отмена |
| State | как поведение зависит от состояния без большого `switch` |
| Template Method | как зафиксировать порядок шагов и дать подставить детали |

## Strategy — взаимозаменяемые алгоритмы

Заказ не решает, как считать доставку: способ ему передают. Новый способ — новый класс (или функция), `Order` не меняется:
```csharp
public interface IShipping { decimal Cost(decimal weightKg); }
public class Standard : IShipping { public decimal Cost(decimal weightKg) => 5 + weightKg; }
public class Express : IShipping { public decimal Cost(decimal weightKg) => 15 + weightKg * 2; }

public class Order(IShipping shipping)                    // the strategy is injected, the order does not choose it
{
    public decimal ShippingCost(decimal weightKg) => shipping.Cost(weightKg);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"standard: {new Order(new Standard()).ShippingCost(3)}");
        Console.WriteLine($"express:  {new Order(new Express()).ShippingCost(3)}");

        // for a one-method strategy a delegate is enough
        Func<decimal, decimal> pickup = _ => 0;
        Console.WriteLine($"pickup:   {pickup(3)}");
    }
}
```

```python
from typing import Callable

# a strategy is just a function: no class hierarchy needed
def standard(weight_kg: float) -> float:
    return 5 + weight_kg


def express(weight_kg: float) -> float:
    return 15 + weight_kg * 2


class Order:
    def __init__(self, shipping: Callable[[float], float]) -> None:
        self._shipping = shipping                # injected, the order does not choose it

    def shipping_cost(self, weight_kg: float) -> float:
        return self._shipping(weight_kg)


print(f"standard: {Order(standard).shipping_cost(3)}")
print(f"express:  {Order(express).shipping_cost(3)}")
print(f"pickup:   {Order(lambda w: 0).shipping_cost(3)}")
```

```text
standard: 8
express:  21
pickup:   0
```

Для стратегии из одного метода хватает делегата (`Func`) или функции Python. Классический пример в библиотеках — компаратор сортировки: `List<T>.Sort(IComparer<T>)` и параметр `key` у `sorted`.

## Observer — уведомление подписчиков

Источник (термометр) не знает, кто на него подписан: он просто вызывает подписчиков при изменении. В C# для этого есть `event`, в Python подписчиков хранят в списке:
```csharp
public class Thermometer
{
    public event Action<double>? Changed;                 // subscribers register here

    public void Set(double value) => Changed?.Invoke(value);
}

public static class Demo
{
    public static void Run()
    {
        var thermometer = new Thermometer();
        Action<double> display = v => Console.WriteLine($"display: {v}");
        thermometer.Changed += display;
        thermometer.Changed += v => { if (v > 30) Console.WriteLine("alarm: too hot"); };

        thermometer.Set(21);
        thermometer.Set(35);

        thermometer.Changed -= display;                   // unsubscribe: otherwise the subject keeps the subscriber alive
        thermometer.Set(36);
    }
}
```

```python
from typing import Callable


class Thermometer:
    def __init__(self) -> None:
        self._subscribers: list[Callable[[float], None]] = []

    def subscribe(self, callback: Callable[[float], None]) -> None:
        self._subscribers.append(callback)

    def unsubscribe(self, callback: Callable[[float], None]) -> None:
        self._subscribers.remove(callback)

    def set(self, value: float) -> None:
        for callback in self._subscribers:
            callback(value)


def display(v: float) -> None:
    print(f"display: {v}")


def alarm(v: float) -> None:
    if v > 30:
        print("alarm: too hot")


thermometer = Thermometer()
thermometer.subscribe(display)
thermometer.subscribe(alarm)

thermometer.set(21)
thermometer.set(35)

thermometer.unsubscribe(display)                 # otherwise the subject keeps the subscriber alive
thermometer.set(36)
```

```text
display: 21
display: 35
alarm: too hot
alarm: too hot
```

После отписки `display` его строки исчезли, а `alarm` продолжает работать. Забытая подписка — классическая утечка: источник держит подписчика живым ([продвинутая теория](advanced.ru.md#события-в-c-и-python)).

## Command — действие как объект

Команда знает, как выполнить действие и как его отменить. Журнал команд даёт Undo:
```csharp
public class Document { public string Text { get; set; } = ""; }

public interface ICommand { void Execute(); void Undo(); }

public class AppendText(Document doc, string text) : ICommand
{
    public void Execute() => doc.Text += text;
    public void Undo() => doc.Text = doc.Text[..^text.Length];
}

public class History
{
    private readonly Stack<ICommand> _done = new();
    public void Run(ICommand command) { command.Execute(); _done.Push(command); }
    public void Undo() { if (_done.Count > 0) _done.Pop().Undo(); }
}

public static class Demo
{
    public static void Run()
    {
        var doc = new Document();
        var history = new History();
        history.Run(new AppendText(doc, "Hello"));
        history.Run(new AppendText(doc, ", world"));
        Console.WriteLine(doc.Text);
        history.Undo();
        Console.WriteLine(doc.Text);
        history.Undo();
        Console.WriteLine($"[{doc.Text}]");
    }
}
```

```python
class Document:
    def __init__(self) -> None:
        self.text = ""


class AppendText:
    def __init__(self, doc: Document, text: str) -> None:
        self.doc, self.text = doc, text

    def execute(self) -> None:
        self.doc.text += self.text

    def undo(self) -> None:
        self.doc.text = self.doc.text[: -len(self.text)]


class History:
    def __init__(self) -> None:
        self._done = []

    def run(self, command) -> None:
        command.execute()
        self._done.append(command)

    def undo(self) -> None:
        if self._done:
            self._done.pop().undo()


doc, history = Document(), History()
history.run(AppendText(doc, "Hello"))
history.run(AppendText(doc, ", world"))
print(doc.text)
history.undo()
print(doc.text)
history.undo()
print(f"[{doc.text}]")
```

```text
Hello, world
Hello
[]
```

Та же идея лежит в очередях задач, макросах и кнопках интерфейса: интерфейс `System.Windows.Input.ICommand` используется в XAML-фреймворках.

## State — поведение зависит от состояния

У заказа три состояния. Вместо `switch` по состоянию в каждом методе каждое состояние — класс, который сам решает, что допустимо и какое состояние следующее:
```csharp
public interface IState
{
    IState Pay();
    IState Ship();
    string Name { get; }
}

public class New : IState
{
    public string Name => "New";
    public IState Pay() => new Paid();
    public IState Ship() => throw new InvalidOperationException("cannot ship an unpaid order");
}

public class Paid : IState
{
    public string Name => "Paid";
    public IState Pay() => throw new InvalidOperationException("already paid");
    public IState Ship() => new Shipped();
}

public class Shipped : IState
{
    public string Name => "Shipped";
    public IState Pay() => throw new InvalidOperationException("already paid");
    public IState Ship() => throw new InvalidOperationException("already shipped");
}

public class Order
{
    public IState State { get; private set; } = new New();
    public void Pay() => State = State.Pay();            // the state object decides the transition
    public void Ship() => State = State.Ship();
}

public static class Demo
{
    public static void Run()
    {
        var order = new Order();
        try { order.Ship(); } catch (InvalidOperationException e) { Console.WriteLine($"{order.State.Name}: {e.Message}"); }
        order.Pay();  Console.WriteLine(order.State.Name);
        order.Ship(); Console.WriteLine(order.State.Name);
        try { order.Pay(); } catch (InvalidOperationException e) { Console.WriteLine($"{order.State.Name}: {e.Message}"); }
    }
}
```

```python
class New:
    name = "New"

    def pay(self):
        return Paid()

    def ship(self):
        raise RuntimeError("cannot ship an unpaid order")


class Paid:
    name = "Paid"

    def pay(self):
        raise RuntimeError("already paid")

    def ship(self):
        return Shipped()


class Shipped:
    name = "Shipped"

    def pay(self):
        raise RuntimeError("already paid")

    def ship(self):
        raise RuntimeError("already shipped")


class Order:
    def __init__(self) -> None:
        self.state = New()

    def pay(self) -> None:
        self.state = self.state.pay()            # the state object decides the transition

    def ship(self) -> None:
        self.state = self.state.ship()


order = Order()
try:
    order.ship()
except RuntimeError as e:
    print(f"{order.state.name}: {e}")
order.pay();  print(order.state.name)
order.ship(); print(order.state.name)
try:
    order.pay()
except RuntimeError as e:
    print(f"{order.state.name}: {e}")
```

```text
New: cannot ship an unpaid order
Paid
Shipped
Shipped: already paid
```

Недопустимые переходы (отправить неоплаченный заказ, оплатить дважды) невозможны по построению. Для простых автоматов удобнее `enum` и таблица переходов ([продвинутая теория](advanced.ru.md#strategy-и-state-похожи-но-разные)).

## Template Method — скелет алгоритма

Базовый класс фиксирует порядок шагов (читать → разобрать → отфильтровать → преобразовать), а подклассы определяют детали. Подкласс может переопределить только «хук» (шаг с поведением по умолчанию):
```csharp
public abstract class Importer
{
    // the skeleton is fixed and cannot be overridden (non-virtual)
    public IReadOnlyList<string> Import(string source)
    {
        var raw = Read(source);
        var rows = Parse(raw);
        return rows.Where(IsValid).Select(r => r.ToUpperInvariant()).ToList();
    }

    protected abstract string Read(string source);                       // steps that subclasses must define
    protected abstract IEnumerable<string> Parse(string raw);
    protected virtual bool IsValid(string row) => row != "";             // a hook with a default
}

public class CsvImporter : Importer
{
    protected override string Read(string source) => source;
    protected override IEnumerable<string> Parse(string raw) => raw.Split(',');
}

public class StrictCsvImporter : CsvImporter
{
    protected override bool IsValid(string row) => row.Length >= 3;     // overrides only the hook
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(string.Join("|", new CsvImporter().Import("ab,,cde,f")));
        Console.WriteLine(string.Join("|", new StrictCsvImporter().Import("ab,,cde,f")));
    }
}
```

```python
from abc import ABC, abstractmethod


class Importer(ABC):
    def import_(self, source: str) -> list[str]:
        # the skeleton: Python does not forbid overriding it, only convention does
        raw = self.read(source)
        rows = self.parse(raw)
        return [r.upper() for r in rows if self.is_valid(r)]

    @abstractmethod
    def read(self, source: str) -> str: ...      # steps that subclasses must define

    @abstractmethod
    def parse(self, raw: str) -> list[str]: ...

    def is_valid(self, row: str) -> bool:        # a hook with a default
        return row != ""


class CsvImporter(Importer):
    def read(self, source: str) -> str:
        return source

    def parse(self, raw: str) -> list[str]:
        return raw.split(",")


class StrictCsvImporter(CsvImporter):
    def is_valid(self, row: str) -> bool:        # overrides only the hook
        return len(row) >= 3


print("|".join(CsvImporter().import_("ab,,cde,f")))
print("|".join(StrictCsvImporter().import_("ab,,cde,f")))
```

```text
AB|CDE|F
CDE
```

В C# метод-скелет не виртуальный, поэтому подкласс не может нарушить порядок шагов; в Python запретить переопределение нельзя — только договорённость. Тот же принцип в `unittest`: `setUp`, тест и `tearDown` вызываются в порядке, заданном базой.

## Типичные ошибки новичков

- ❌ Большой `switch` по типу вместо Strategy → ✅ вынести ветки в объекты или функции.
- ❌ Подписаться на событие и не отписаться → ✅ отписывайтесь, когда подписчик больше не нужен.
- ❌ Команда `Undo`, которая «вычисляет обратное действие», когда оно не однозначно → ✅ сохранить предыдущее состояние и восстановить его.
- ❌ `switch` по состоянию в каждом методе, когда состояний больше трёх → ✅ State или таблица переходов.
- ❌ Template Method с десятком абстрактных шагов → ✅ оставить 2–3 шага и хуки, остальное — через Strategy.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Strategy и State, события, отмена, выбор паттерна
- Раньше: [04 · Структурные паттерны](../04-structural-patterns/basics.ru.md), [01 · SOLID](../01-solid/basics.ru.md)
- Следующий модуль: [06 · Поведенческие паттерны GoF, часть 2](../06-behavioral-patterns-2/overview.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/basics.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Events — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/)
- [sorted — Python built-in functions](https://docs.python.org/3/library/functions.html#sorted)
- [abc — Abstract Base Classes](https://docs.python.org/3/library/abc.html)

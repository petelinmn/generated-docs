---
title: "Поведенческие паттерны, часть 2: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 06-behavioral-patterns-2
part: 2
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Поведенческие паттерны, часть 2: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Зачем нужны эти паттерны

Первая часть ([Strategy, Observer, Command, State, Template Method](../05-behavioral-patterns-1/basics.ru.md)) — самые частые. Эти шесть решают более узкие задачи: как обойти структуру, как провести запрос через обработчики, как не связывать компоненты «каждый с каждым», как сохранить состояние, как добавить операции и как вычислять предложения языка.

| Паттерн | Вопрос, на который отвечает |
|---|---|
| Iterator | как перебирать элементы, не зная устройства коллекции |
| Chain of Responsibility | как провести запрос через несколько обработчиков |
| Mediator | как развязать множество взаимодействующих объектов |
| Memento | как сохранить и восстановить состояние объекта |
| Visitor | как добавить операцию над набором типов, не меняя их |
| Interpreter | как вычислять предложения небольшого языка |

## Iterator — обход без знания устройства

В C# коллекция реализует `IEnumerable<T>`, а `yield return` создаёт итератор — компилятор строит конечный автомат. В Python метод `__iter__`, написанный как генератор, делает объект итерируемым:
```csharp
public class Countdown(int from) : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator()
    {
        for (int i = from; i > 0; i--)
            yield return i;                              // the compiler generates the iterator state machine
    }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class Demo
{
    public static void Run()
    {
        foreach (var n in new Countdown(3)) Console.Write($"{n} ");
        Console.WriteLine();
        Console.WriteLine(string.Join(",", new Countdown(5).Where(n => n % 2 == 1)));   // works with LINQ for free
    }
}
```

```python
class Countdown:
    def __init__(self, start: int) -> None:
        self.start = start

    def __iter__(self):                          # a generator function returns an iterator
        for i in range(self.start, 0, -1):
            yield i


for n in Countdown(3):
    print(n, end=" ")
print()
print(",".join(str(n) for n in Countdown(5) if n % 2 == 1))
```

```text
3 2 1 
5,3,1
```

Благодаря общему протоколу работают `foreach`, LINQ (`Where`) и генераторные выражения Python — без дополнительного кода. Подвох — изменение коллекции во время обхода ([продвинутая теория](advanced.ru.md#изменение-коллекции-во-время-обхода)).

## Chain of Responsibility — цепочка обработчиков

Запрос проходит по звеньям: каждое либо отвечает, либо передаёт дальше. Отправитель не знает, кто его обработает:
```csharp
public record Request(string User, int Amount);

public abstract class Handler
{
    private Handler? _next;
    public Handler Then(Handler next) { _next = next; return next; }

    public string Handle(Request request) => Check(request) ?? _next?.Handle(request) ?? "approved";

    protected abstract string? Check(Request request);        // null means "pass to the next handler"
}

public class Authenticated : Handler
{
    protected override string? Check(Request r) => r.User == "" ? "rejected: anonymous" : null;
}

public class LimitCheck(int limit) : Handler
{
    protected override string? Check(Request r) => r.Amount > limit ? $"rejected: over limit {limit}" : null;
}

public static class Demo
{
    public static void Run()
    {
        var chain = new Authenticated();
        chain.Then(new LimitCheck(1000));

        Console.WriteLine(chain.Handle(new Request("", 10)));
        Console.WriteLine(chain.Handle(new Request("ann", 5000)));
        Console.WriteLine(chain.Handle(new Request("ann", 50)));
    }
}
```

```python
from dataclasses import dataclass


@dataclass
class Request:
    user: str
    amount: int


def authenticated(request: Request):
    return "rejected: anonymous" if request.user == "" else None   # None means "pass to the next handler"


def limit_check(limit: int):
    def check(request: Request):
        return f"rejected: over limit {limit}" if request.amount > limit else None
    return check


def run_chain(handlers, request: Request) -> str:
    for handler in handlers:
        result = handler(request)
        if result is not None:
            return result                        # the chain stops at the first handler that answers
    return "approved"


chain = [authenticated, limit_check(1000)]
print(run_chain(chain, Request("", 10)))
print(run_chain(chain, Request("ann", 5000)))
print(run_chain(chain, Request("ann", 50)))
```

```text
rejected: anonymous
rejected: over limit 1000
approved
```

Порядок звеньев важен: проверку личности ставят до проверки лимита. Так устроены middleware в веб-фреймворках и обработчики логов.

## Mediator — посредник

Вместо того чтобы каждый пользователь знал всех остальных, они общаются через комнату. Связей становится «каждый с комнатой», а не «каждый с каждым»:
```csharp
public class ChatRoom                                    // the mediator: users know only the room
{
    private readonly List<User> _users = new();
    public void Join(User user) { _users.Add(user); user.Room = this; }
    public void Send(User from, string text)
    {
        foreach (var user in _users.Where(u => u != from))
            user.Receive(from.Name, text);
    }
}

public class User(string name)
{
    public string Name { get; } = name;
    public ChatRoom? Room { get; set; }
    public void Say(string text) => Room?.Send(this, text);
    public void Receive(string from, string text) => Console.WriteLine($"{Name} got '{text}' from {from}");
}

public static class Demo
{
    public static void Run()
    {
        var room = new ChatRoom();
        User ann = new("Ann"), bob = new("Bob"), cid = new("Cid");
        room.Join(ann); room.Join(bob); room.Join(cid);
        ann.Say("hi all");
    }
}
```

```python
class ChatRoom:                                  # the mediator: users know only the room
    def __init__(self) -> None:
        self._users = []

    def join(self, user) -> None:
        self._users.append(user)
        user.room = self

    def send(self, sender, text: str) -> None:
        for user in self._users:
            if user is not sender:
                user.receive(sender.name, text)


class User:
    def __init__(self, name: str) -> None:
        self.name, self.room = name, None

    def say(self, text: str) -> None:
        self.room.send(self, text)

    def receive(self, sender: str, text: str) -> None:
        print(f"{self.name} got '{text}' from {sender}")


room = ChatRoom()
ann, bob, cid = User("Ann"), User("Bob"), User("Cid")
for user in (ann, bob, cid):
    room.join(user)
ann.say("hi all")
```

```text
Bob got 'hi all' from Ann
Cid got 'hi all' from Ann
```

Сообщение Ann получили Bob и Cid, но не она сама. Посредник сосредоточивает логику взаимодействия: удобно, но он легко разрастается ([продвинутая теория](advanced.ru.md#посредник-и-события)).

## Memento — снимок состояния

Редактор умеет сохранять неизменяемый снимок и восстанавливаться из него; хранить снимки (историю) может кто-то другой:
```csharp
public record EditorMemento(string Text, int Cursor);    // an immutable snapshot

public class Editor
{
    public string Text { get; private set; } = "";
    public int Cursor { get; private set; }

    public void Type(string s) { Text = Text.Insert(Cursor, s); Cursor += s.Length; }
    public EditorMemento Save() => new(Text, Cursor);
    public void Restore(EditorMemento m) { Text = m.Text; Cursor = m.Cursor; }
}

public static class Demo
{
    public static void Run()
    {
        var editor = new Editor();
        var history = new Stack<EditorMemento>();

        editor.Type("Hello");
        history.Push(editor.Save());
        editor.Type(", world");
        Console.WriteLine($"{editor.Text} (cursor {editor.Cursor})");

        editor.Restore(history.Pop());
        Console.WriteLine($"{editor.Text} (cursor {editor.Cursor})");
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class EditorMemento:                             # an immutable snapshot
    text: str
    cursor: int


class Editor:
    def __init__(self) -> None:
        self.text, self.cursor = "", 0

    def type(self, s: str) -> None:
        self.text = self.text[: self.cursor] + s + self.text[self.cursor:]
        self.cursor += len(s)

    def save(self) -> EditorMemento:
        return EditorMemento(self.text, self.cursor)

    def restore(self, m: EditorMemento) -> None:
        self.text, self.cursor = m.text, m.cursor


editor, history = Editor(), []
editor.type("Hello")
history.append(editor.save())
editor.type(", world")
print(f"{editor.text} (cursor {editor.cursor})")

editor.restore(history.pop())
print(f"{editor.text} (cursor {editor.cursor})")
```

```text
Hello, world (cursor 12)
Hello (cursor 5)
```

Снимок неизменяем (`record`, `frozen dataclass`), поэтому его нельзя испортить снаружи. Отличие от Command с Undo: команда помнит, что изменила, а снимок — полное состояние на момент.

## Visitor — операции над набором типов

Фигуры (`Circle`, `Rect`) не знают о площади или названии. Каждая операция — отдельный посетитель; фигура лишь вызывает `Accept` (двойная диспетчеризация: метод выбирается по типу и посетителя, и элемента):
```csharp
public interface IShapeVisitor<T>
{
    T Visit(Circle circle);
    T Visit(Rect rect);
}

public interface IShape { T Accept<T>(IShapeVisitor<T> visitor); }

public record Circle(double R) : IShape { public T Accept<T>(IShapeVisitor<T> v) => v.Visit(this); }   // double dispatch
public record Rect(double W, double H) : IShape { public T Accept<T>(IShapeVisitor<T> v) => v.Visit(this); }

public class AreaVisitor : IShapeVisitor<double>
{
    public double Visit(Circle c) => Math.Round(Math.PI * c.R * c.R, 2);
    public double Visit(Rect r) => r.W * r.H;
}

public class NameVisitor : IShapeVisitor<string>          // a new operation without touching the shapes
{
    public string Visit(Circle c) => $"circle r={c.R}";
    public string Visit(Rect r) => $"rect {r.W}x{r.H}";
}

public static class Demo
{
    public static void Run()
    {
        IShape[] shapes = [new Circle(1), new Rect(2, 3)];
        foreach (var s in shapes)
            Console.WriteLine($"{s.Accept(new NameVisitor())}: area {s.Accept(new AreaVisitor())}");

        // the modern alternative: pattern matching over a closed set of types
        foreach (var s in shapes)
            Console.WriteLine(s switch { Circle c => c.R * 2, Rect r => r.W + r.H, _ => 0 });
    }
}
```

```python
import math
from dataclasses import dataclass
from functools import singledispatch


@dataclass
class Circle:
    r: float


@dataclass
class Rect:
    w: float
    h: float


@singledispatch                                  # dispatch on the type of the first argument
def area(shape) -> float:
    raise TypeError(f"no area for {type(shape).__name__}")


@area.register
def _(shape: Circle) -> float:
    return round(math.pi * shape.r ** 2, 2)


@area.register
def _(shape: Rect) -> float:
    return shape.w * shape.h


@singledispatch
def name(shape) -> str:
    raise TypeError(f"no name for {type(shape).__name__}")


@name.register
def _(shape: Circle) -> str:
    return f"circle r={shape.r}"


@name.register
def _(shape: Rect) -> str:
    return f"rect {shape.w}x{shape.h}"


for s in (Circle(1), Rect(2, 3)):
    print(f"{name(s)}: area {area(s)}")

try:
    area("not a shape")
except TypeError as e:
    print(e)
```

```text
circle r=1: area 3.14
rect 2x3: area 6
2
5
```

Вывод Python: тот же результат для фигур, а неизвестный тип даёт `TypeError`. В Python двойная диспетчеризация не нужна: `functools.singledispatch` выбирает функцию по типу аргумента. В C# современная альтернатива — `switch` по типам (последние две строки вывода).

## Interpreter — предложения языка как дерево

Правило «премиум и не заблокирован, или администратор» хранится деревом объектов, у каждого узла есть `Eval`:
```csharp
public interface IExpr { bool Eval(IReadOnlyDictionary<string, bool> context); }

public record Var(string Name) : IExpr { public bool Eval(IReadOnlyDictionary<string, bool> c) => c[Name]; }
public record Not(IExpr Inner) : IExpr { public bool Eval(IReadOnlyDictionary<string, bool> c) => !Inner.Eval(c); }
public record And(IExpr Left, IExpr Right) : IExpr { public bool Eval(IReadOnlyDictionary<string, bool> c) => Left.Eval(c) && Right.Eval(c); }
public record Or(IExpr Left, IExpr Right) : IExpr { public bool Eval(IReadOnlyDictionary<string, bool> c) => Left.Eval(c) || Right.Eval(c); }

public static class Demo
{
    public static void Run()
    {
        // the rule "premium and not blocked, or admin" as a tree of objects
        IExpr rule = new Or(new And(new Var("premium"), new Not(new Var("blocked"))), new Var("admin"));

        Console.WriteLine(rule.Eval(new Dictionary<string, bool> { ["premium"] = true, ["blocked"] = false, ["admin"] = false }));
        Console.WriteLine(rule.Eval(new Dictionary<string, bool> { ["premium"] = true, ["blocked"] = true, ["admin"] = false }));
        Console.WriteLine(rule.Eval(new Dictionary<string, bool> { ["premium"] = false, ["blocked"] = true, ["admin"] = true }));
    }
}
```

```python
from dataclasses import dataclass


class Expr:
    def eval(self, ctx: dict) -> bool:
        raise NotImplementedError


@dataclass
class Var(Expr):
    name: str

    def eval(self, ctx): return ctx[self.name]


@dataclass
class Not(Expr):
    inner: Expr

    def eval(self, ctx): return not self.inner.eval(ctx)


@dataclass
class And(Expr):
    left: Expr
    right: Expr

    def eval(self, ctx): return self.left.eval(ctx) and self.right.eval(ctx)


@dataclass
class Or(Expr):
    left: Expr
    right: Expr

    def eval(self, ctx): return self.left.eval(ctx) or self.right.eval(ctx)


# the rule "premium and not blocked, or admin" as a tree of objects
rule = Or(And(Var("premium"), Not(Var("blocked"))), Var("admin"))

print(rule.eval({"premium": True, "blocked": False, "admin": False}))
print(rule.eval({"premium": True, "blocked": True, "admin": False}))
print(rule.eval({"premium": False, "blocked": True, "admin": True}))
```

```text
True
False
True
```

Паттерн описывает **представление и вычисление** дерева, но не разбор текста в дерево: для этого нужен парсер. Для маленьких грамматик это удобно; для больших — парсер-генераторы.

## Типичные ошибки новичков

- ❌ Менять список во время `foreach` → ✅ собрать изменения и применить после обхода или обходить копию.
- ❌ Цепочка, где порядок звеньев случаен → ✅ зафиксировать порядок в одном месте и покрыть тестом.
- ❌ Посредник, который знает всю бизнес-логику → ✅ посредник маршрутизирует, а решения принимают компоненты.
- ❌ Снимок, который хранит ссылку на изменяемый объект → ✅ копировать или использовать неизменяемые данные.
- ❌ Visitor для набора типов, который растёт → ✅ `match`/`switch` или методы в самих типах.
- ❌ Interpreter для большого языка → ✅ парсер-генератор или готовая библиотека.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Поведенческие паттерны, часть 1](../05-behavioral-patterns-1/basics.ru.md), [04 · Структурные паттерны](../04-structural-patterns/basics.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/basics.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Iterators — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/iterators)
- [Iterator Types — Python documentation](https://docs.python.org/3/library/stdtypes.html#iterator-types)
- [functools.singledispatch — Python documentation](https://docs.python.org/3/library/functools.html#functools.singledispatch)

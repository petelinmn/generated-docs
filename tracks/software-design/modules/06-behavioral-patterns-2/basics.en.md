---
title: "Behavioural patterns, part 2: basics"
lang: en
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

# Behavioural patterns, part 2: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## Why these patterns exist

The first part ([Strategy, Observer, Command, State, Template Method](../05-behavioral-patterns-1/basics.en.md)) holds the most frequent ones. These six solve narrower tasks: how to traverse a structure, how to pass a request through handlers, how not to couple components "everyone with everyone", how to save a state, how to add operations and how to evaluate sentences of a language.

| Pattern | The question it answers |
|---|---|
| Iterator | how to go over elements without knowing the collection's structure |
| Chain of Responsibility | how to pass a request through several handlers |
| Mediator | how to decouple many interacting objects |
| Memento | how to save and restore an object's state |
| Visitor | how to add an operation over a set of types without changing them |
| Interpreter | how to evaluate sentences of a small language |

## Iterator — traversal without knowing the structure

In C# a collection implements `IEnumerable<T>`, and `yield return` creates an iterator — the compiler builds a state machine. In Python an `__iter__` method written as a generator makes the object iterable:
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

Thanks to the shared protocol `foreach`, LINQ (`Where`) and Python generator expressions work with no extra code. The catch is modifying the collection during traversal ([advanced theory](advanced.en.md#modifying-a-collection-during-traversal)).

## Chain of Responsibility — a chain of handlers

A request goes through the links: each either answers or passes it on. The sender does not know who will handle it:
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

The order of links matters: the identity check goes before the limit check. This is how middleware in web frameworks and log handlers are built.

## Mediator — a go-between

Instead of every user knowing all the others, they talk through a room. The links become "everyone with the room" rather than "everyone with everyone":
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

Bob and Cid received Ann's message, but she did not. The mediator concentrates interaction logic: convenient, but it easily grows ([advanced theory](advanced.en.md#mediator-and-events)).

## Memento — a state snapshot

An editor can save an immutable snapshot and restore itself from it; someone else can keep the snapshots (the history):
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

The snapshot is immutable (`record`, `frozen dataclass`), so it cannot be spoiled from outside. The difference from Command with Undo: a command remembers what it changed, a snapshot is the full state at a moment.

## Visitor — operations over a set of types

Shapes (`Circle`, `Rect`) know nothing about area or name. Each operation is a separate visitor; a shape only calls `Accept` (double dispatch: the method is chosen by the type of both the visitor and the element):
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

Python output: the same result for the shapes, and an unknown type gives `TypeError`. Python does not need double dispatch: `functools.singledispatch` picks a function by the type of the argument. In C# the modern alternative is a `switch` over types (the last two lines of output).

## Interpreter — sentences of a language as a tree

The rule "premium and not blocked, or admin" is stored as a tree of objects; each node has `Eval`:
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

The order of links matters: the check of identity goes before the limit check. This is how middleware in web frameworks and log handlers are built.

## Common beginner mistakes

- ❌ Changing a list during `foreach` → ✅ collect the changes and apply them after the traversal, or iterate a copy.
- ❌ A chain whose link order is accidental → ✅ fix the order in one place and cover it with a test.
- ❌ A mediator that knows all the business logic → ✅ the mediator routes, the components decide.
- ❌ A snapshot that holds a reference to a mutable object → ✅ copy or use immutable data.
- ❌ Visitor for a set of types that keeps growing → ✅ `match`/`switch` or methods in the types themselves.
- ❌ Interpreter for a large language → ✅ a parser generator or a ready library.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [05 · Behavioural patterns, part 1](../05-behavioral-patterns-1/basics.en.md), [04 · Structural patterns](../04-structural-patterns/basics.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/basics.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Iterators — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/iterators)
- [Iterator Types — Python documentation](https://docs.python.org/3/library/stdtypes.html#iterator-types)
- [functools.singledispatch — Python documentation](https://docs.python.org/3/library/functools.html#functools.singledispatch)

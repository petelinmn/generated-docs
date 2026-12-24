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
status: draft
updated: 2026-12-24
---

# Поведенческие паттерны, часть 2: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Часть поведенческих паттернов отвечает на вопросы «как обойти структуру, не зная её устройства», «кто обработает запрос», «как убрать прямые связи между компонентами», «как вернуть прежнее состояние» и «как добавить операцию, не меняя классы узлов». Модуль разбирает итератор, цепочку обязанностей, посредник, хранитель, посетитель и интерпретатор; сквозной сценарий на заказах обходит дерево категорий, проверяет заказ цепочкой проверок, связывает поля формы через посредника, откатывает текст снимком, считает и печатает выражение и разбирает простое правило скидки. Продолжает [модуль 05](../05-behavioral-patterns-1/basics.ru.md) (стратегия, наблюдатель, команда, состояние) и использует идею общего интерфейса из [модуля 04](../04-structural-patterns/basics.ru.md).

К концу модуля читатель умеет:

- обойти дерево генератором, не раскрывая его структуру;
- собрать цепочку проверок и объяснить значение порядка;
- собрать правила взаимодействия компонентов в посреднике;
- сохранить и восстановить состояние неизменяемым снимком;
- добавить новую операцию над деревом выражений, не правя узлы.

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

## Аналогия: аэропорт

Самолёты не договариваются между собой — они говорят с диспетчером, а он решает, кто садится (посредник). Пассажир проходит регистрацию, паспортный контроль и досмотр, и любой пункт может его остановить (цепочка обязанностей). Экскурсовод ведёт по залам, не показывая план здания (итератор). Фотография багажа перед вылетом позволяет потом сверить, что изменилось (хранитель). Инспектор приходит в каждый зал со своим чек-листом, а залы остаются прежними (посетитель).

```mermaid
flowchart LR
    O[order] --> S[StockCheck]
    S -->|ok| F[FraudCheck]
    F -->|ok| A[accepted]
    S -->|too many| R1[rejected: stock]
    F -->|too large| R2[rejected: fraud]
```

## Сценарий: проверка заказа и дерево выражений

`walk` — генератор, обходящий словарь-дерево категорий. `StockCheck` и `FraudCheck` — звенья цепочки: каждое либо отклоняет заказ, либо передаёт дальше. `CheckoutForm` — посредник между `CountrySelect` и `VatField`. `Snapshot` — неизменяемый снимок текста редактора. Функции `evaluate` и `show` — две операции над одним деревом выражений; `interpret` разбирает правило вида `amount > 100`. Скрипт `behavioral2.py` использует только стандартную библиотеку (Python 3.13):

```python
from dataclasses import dataclass

# Iterator: a generator walks a category tree without exposing its structure.
tree = {"name": "shop", "children": [
    {"name": "books", "children": [{"name": "novels", "children": []}]},
    {"name": "toys", "children": []}]}
def walk(node, depth=0):
    yield depth, node["name"]
    for child in node["children"]:
        yield from walk(child, depth + 1)
print("iterator:", list(walk(tree)))

# Chain of responsibility: each handler decides to handle or pass on.
class Handler:
    def __init__(self, nxt=None): self.nxt = nxt
    def handle(self, order):
        if self.nxt: return self.nxt.handle(order)
        return "accepted"
class StockCheck(Handler):
    def handle(self, order):
        if order["qty"] > 10: return "rejected: stock"
        return super().handle(order)
class FraudCheck(Handler):
    def handle(self, order):
        if order["amount"] > 1000: return "rejected: fraud"
        return super().handle(order)
chain = StockCheck(FraudCheck())
for o in ({"qty": 1, "amount": 50}, {"qty": 20, "amount": 5000}, {"qty": 1, "amount": 5000}):
    print("chain:", chain.handle(o))

# Mediator: components talk to the mediator, not to each other.
class VatField:
    def __init__(self): self.visible = False
class CountrySelect:
    def __init__(self, mediator): self.mediator, self.value = mediator, ""
    def choose(self, country):
        self.value = country
        self.mediator.changed(self)
class CheckoutForm:                       # the mediator: all rules in one place
    def __init__(self):
        self.vat = VatField()
        self.country = CountrySelect(self)
    def changed(self, source):
        if source is self.country:
            self.vat.visible = self.country.value in {"DE", "FR"}
form = CheckoutForm()
form.country.choose("DE"); shown = form.vat.visible
form.country.choose("US")
print("mediator:", shown, form.vat.visible)

# Memento: a snapshot of the state taken without exposing internals.
@dataclass(frozen=True)
class Snapshot:
    text: str
class Editor:
    def __init__(self): self.text = ""
    def save(self): return Snapshot(self.text)
    def restore(self, s): self.text = s.text
e = Editor(); e.text = "v1"; snap = e.save(); e.text = "v2"; e.restore(snap)
print("memento:", e.text)

# Visitor: a new operation over a closed set of node types.
@dataclass
class Num: v: float
@dataclass
class Add: l: object; r: object
@dataclass
class Mul: l: object; r: object
def evaluate(n):
    match n:
        case Num(v): return v
        case Add(l, r): return evaluate(l) + evaluate(r)
        case Mul(l, r): return evaluate(l) * evaluate(r)
def show(n):
    match n:
        case Num(v): return str(v)
        case Add(l, r): return f"({show(l)} + {show(r)})"
        case Mul(l, r): return f"({show(l)} * {show(r)})"
expr = Add(Num(2), Mul(Num(3), Num(4)))
print("visitor:", show(expr), "=", evaluate(expr))

# Interpreter: a tiny discount rule language parsed into the same kind of tree.
def interpret(rule: str, order: dict) -> bool:
    field, op, value = rule.split()
    left = order[field]
    return {">": left > float(value), "<": left < float(value)}[op]
print("interpreter:", interpret("amount > 100", {"amount": 150}), interpret("amount < 100", {"amount": 150}))
```

```text
iterator: [(0, 'shop'), (1, 'books'), (2, 'novels'), (1, 'toys')]
chain: accepted
chain: rejected: stock
chain: rejected: fraud
mediator: True False
memento: v1
visitor: (2 + (3 * 4)) = 14
interpreter: True False
```

### Разбор

- Итератор: `walk` выдаёт пары «глубина — имя» (`(2, 'novels')`), вызывающий не знает, что внутри словари. Генератор лениво создаёт значения, но обходится один раз.
- Цепочка: первый заказ прошёл оба звена (`accepted`), второй остановил `StockCheck` (`rejected: stock`) — до `FraudCheck` дело не дошло, третий отклонён на втором звене (`rejected: fraud`). Порядок звеньев задаётся сборкой цепочки и влияет на причину отказа.
- Посредник: поля не знают друг о друге — `CountrySelect` сообщает `CheckoutForm`, а правило «НДС виден для DE и FR» лежит в одном месте; после выбора `DE` поле видно (`True`), после `US` — нет (`False`). Риск: посредник со временем разрастается в «божественный объект».
- Хранитель: `Snapshot` неизменяем, поэтому после `restore` текст вернулся к `v1`. Посетитель: `show` и `evaluate` — две операции над `Add`, `Mul` и `Num`, добавленные без правки узлов (`(2 + (3 * 4)) = 14`); в Python для этого естественно сопоставление с образцом, а классический посетитель с `accept` нужен в языках без него. Интерпретатор: правило из строки превращается в проверку; для сложных языков берут готовые парсеры.

## Когда что использовать

| Паттерн | Подходит | Не подходит, лучше |
|---|---|---|
| итератор | обход коллекции или дерева | обычный список: цикл `for` |
| цепочка обязанностей | несколько проверок, порядок меняется | порядок и состав постоянны: обычная функция |
| посредник | много связей «каждый с каждым» | два компонента |
| хранитель | отмена, снимки, черновики | состояние огромно: храните изменения (команды) |
| посетитель | много операций над стабильным набором типов | набор типов часто растёт |
| интерпретатор | небольшой язык правил | сложная грамматика: готовый парсер |

Сравнение: цепочка обязанностей похожа на конвейер middleware в веб-серверах (см. [ASP.NET Core](../../../aspnet-core/overview.ru.md)); посредник близок к наблюдателю из [модуля 05](../05-behavioral-patterns-1/basics.ru.md), но централизует правила; хранитель дополняет команду с `undo`. Итератор в Python и C# встроен в язык (`for`, `yield`), поэтому отдельный класс почти никогда не пишут.

## Попробуйте сами

1. Соберите цепочку наоборот: `FraudCheck(StockCheck())`. Что вернёт заказ с `qty=20` и `amount=5000`?
2. Вызовите `len(list(g))` дважды для одного генератора `g = walk(tree)`. Что получится?
3. Присвойте `form.country.value = "DE"` напрямую, без `choose`. Станет ли поле НДС видимым?

<details>
<summary>Ответы</summary>

1. `rejected: fraud`: теперь первым срабатывает проверка мошенничества. Порядок цепочки определяет, какая причина будет названа.
2. `4` и `0`: генератор исчерпывается за один проход. Для повторного обхода создайте новый генератор вызовом `walk(tree)`.
3. Нет, остаётся `False`: правило срабатывает только в `changed`, а прямое присваивание его обходит. Поэтому изменения компонентов делают только через методы, уведомляющие посредника.

</details>

## Итоги

- Итератор скрывает устройство коллекции; в современных языках это генератор.
- Цепочка обязанностей разбивает проверки на звенья, порядок звеньев влияет на результат.
- Посредник централизует правила взаимодействия, но может разрастись.
- Хранитель — неизменяемый снимок для отката.
- Посетитель добавляет операции над стабильным набором типов, интерпретатор разбирает небольшой язык.

**Дальше:** паттерны проектирования описаны; как передавать объектам их зависимости, не создавая их внутри, — в модуле [«Внедрение зависимостей»](../07-dependency-injection/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Поведенческие паттерны, часть 1](../05-behavioral-patterns-1/basics.ru.md), [04 · Структурные паттерны](../04-structural-patterns/basics.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/basics.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Iterators — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/iterators)
- [Iterator Types — Python documentation](https://docs.python.org/3/library/stdtypes.html#iterator-types)
- [functools.singledispatch — Python documentation](https://docs.python.org/3/library/functools.html#functools.singledispatch)

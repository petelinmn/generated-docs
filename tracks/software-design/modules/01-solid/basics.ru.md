---
title: "SOLID: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# SOLID: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Код живёт дольше, чем кажется, и почти всё время его меняют. Принципы SOLID отвечают на вопрос «что делает изменение дорогим»: класс с несколькими причинами для правки, `switch`, который дописывают на каждый новый вид, наследник, ломающий вызывающего, интерфейс с лишними методами, зависимость от конкретного класса. Модуль разбирает пять принципов на плохих и хороших примерах на C# и Python, а в сквозном сценарии показывает все пять сразу на сервисе оформления заказа: до и после, и что нужно изменить при новом требовании. Сквозной пример трека — заказы интернет-магазина. Нужны классы, наследование и интерфейсы (абстрактные классы) любого языка — например, из [трека Python](../../../python/modules/05-oop/basics.ru.md) или [C#](../../../csharp/overview.ru.md).

К концу модуля читатель умеет:

- назвать пять принципов SOLID и симптом нарушения каждого;
- разделить класс на части с одной причиной для изменения;
- добавлять новые виды скидок и каналов без правки существующего кода;
- подменять зависимости заглушками в тестах;
- понимать, когда принципы доводят до избыточной сложности.

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков. Для каждого принципа показаны **плохой** вариант с симптомом и **хороший** вариант, на C# и на Python. Код в документе — целиком тот, что запускался (в C# к каждому фрагменту добавлено только объявление пространства имён).

## Зачем нужны принципы

Код живёт дольше, чем кажется, и почти всё время его **меняют**. Принципы SOLID отвечают на вопрос «что делает изменение дорогим»: класс с несколькими причинами изменения, `switch`, который правят при каждой новой разновидности, наследник, ломающий вызывающий код, зависимость от конкретной базы данных в бизнес-правилах.

| Принцип | Одной фразой | Симптом нарушения |
|---|---|---|
| **S**ingle responsibility | у класса одна причина для изменения | правка отчёта ломает расчёт, класс на тысячу строк |
| **O**pen–closed | расширять, не правя проверенный код | `switch` по типу, который правят каждый раз |
| **L**iskov substitution | наследник заменяет предка, не ломая ожиданий | `NotSupportedException`, проверки типа в вызывающем коде |
| **I**nterface segregation | узкие интерфейсы под роли клиентов | пустые или бросающие методы в реализации |
| **D**ependency inversion | зависеть от абстракций, а не от деталей | `new` конкретного класса в бизнес-логике, тесты без подмены |

## S — одна причина для изменения

Класс `Invoice` ниже считает сумму, форматирует текст, сохраняет и отправляет — это четыре причины для изменения: правило расчёта, формат, хранилище, канал доставки.
```csharp
public class Invoice
{
    public List<(string Name, decimal Price, int Qty)> Lines { get; } = new();

    public decimal Total() => Lines.Sum(l => l.Price * l.Qty);

    // Formatting, persistence and notification live here too: four reasons to change this class.
    public string ToText() =>
        string.Join("\n", Lines.Select(l => $"{l.Name} x{l.Qty} = {l.Price * l.Qty:0.00}")) + $"\nTOTAL {Total():0.00}";

    public void Save(TextWriter storage) => storage.WriteLine(ToText());

    public void Send(string email) => Console.WriteLine($"mail to {email}: invoice, total {Total():0.00}");
}

public static class Demo
{
    public static void Run()
    {
        var invoice = new Invoice();
        invoice.Lines.Add(("Book", 12.5m, 2));
        invoice.Lines.Add(("Pen", 1.2m, 5));
        Console.WriteLine(invoice.ToText());
        invoice.Send("ann@example.com");
    }
}
```

```python
class Invoice:
    def __init__(self):
        self.lines = []                                  # (name, price, qty)

    def total(self):
        return sum(price * qty for _, price, qty in self.lines)

    # Formatting, persistence and notification live here too: four reasons to change this class.
    def to_text(self):
        rows = [f"{n} x{q} = {p * q:.2f}" for n, p, q in self.lines]
        return "\n".join(rows) + f"\nTOTAL {self.total():.2f}"

    def save(self, storage):
        storage.append(self.to_text())

    def send(self, email):
        print(f"mail to {email}: invoice, total {self.total():.2f}")


invoice = Invoice()
invoice.lines += [("Book", 12.5, 2), ("Pen", 1.2, 5)]
print(invoice.to_text())
invoice.send("ann@example.com")
```

```text
Book x2 = 25.00
Pen x5 = 6.00
TOTAL 31.00
mail to ann@example.com: invoice, total 31.00
```

Разделим ответственности: счёт хранит данные и считает сумму (бизнес-правило), форматирование и уведомление — отдельные классы:
```csharp
// Each class has one reason to change.
public record Line(string Name, decimal Price, int Qty);

public class Invoice
{
    public List<Line> Lines { get; } = new();
    public decimal Total() => Lines.Sum(l => l.Price * l.Qty);          // business rule
}

public class InvoiceTextFormatter                                        // presentation
{
    public string Format(Invoice invoice) =>
        string.Join("\n", invoice.Lines.Select(l => $"{l.Name} x{l.Qty} = {l.Price * l.Qty:0.00}"))
        + $"\nTOTAL {invoice.Total():0.00}";
}

public interface IInvoiceNotifier { void Notify(string email, Invoice invoice); }

public class ConsoleNotifier : IInvoiceNotifier                          // delivery
{
    public void Notify(string email, Invoice invoice) =>
        Console.WriteLine($"mail to {email}: invoice, total {invoice.Total():0.00}");
}

public static class Demo
{
    public static void Run()
    {
        var invoice = new Invoice();
        invoice.Lines.Add(new Line("Book", 12.5m, 2));
        invoice.Lines.Add(new Line("Pen", 1.2m, 5));
        Console.WriteLine(new InvoiceTextFormatter().Format(invoice));
        new ConsoleNotifier().Notify("ann@example.com", invoice);
    }
}
```

```python
from dataclasses import dataclass, field
from typing import Protocol


@dataclass(frozen=True)
class Line:
    name: str
    price: float
    qty: int


@dataclass
class Invoice:                                           # business rule
    lines: list[Line] = field(default_factory=list)

    def total(self) -> float:
        return sum(l.price * l.qty for l in self.lines)


def format_text(invoice: Invoice) -> str:                # presentation
    rows = [f"{l.name} x{l.qty} = {l.price * l.qty:.2f}" for l in invoice.lines]
    return "\n".join(rows) + f"\nTOTAL {invoice.total():.2f}"


class Notifier(Protocol):
    def notify(self, email: str, invoice: Invoice) -> None: ...


class ConsoleNotifier:                                   # delivery
    def notify(self, email: str, invoice: Invoice) -> None:
        print(f"mail to {email}: invoice, total {invoice.total():.2f}")


invoice = Invoice([Line("Book", 12.5, 2), Line("Pen", 1.2, 5)])
print(format_text(invoice))
ConsoleNotifier().notify("ann@example.com", invoice)
```

```text
Book x2 = 25.00
Pen x5 = 6.00
TOTAL 31.00
mail to ann@example.com: invoice, total 31.00
```

Поведение то же, но теперь смена формата письма не затрагивает расчёт, а расчёт тестируется без форматирования и почты. Современная формулировка Роберта Мартина: модуль отвечает **перед одним актором** (одной группой людей, требующих изменений: бухгалтерия, маркетинг, администраторы), а не «делает одно дело».

## O — открыт для расширения, закрыт для правки

Каждый новый тип клиента требует правки метода — а вместе с ним и повторной проверки всех старых веток:
```csharp
public enum CustomerType { Regular, Vip, Student }

public class PriceCalculator
{
    // Every new customer type means editing this method (and re-testing all of it).
    public decimal Final(CustomerType type, decimal amount) => type switch
    {
        CustomerType.Regular => amount,
        CustomerType.Vip => amount * 0.8m,
        CustomerType.Student => amount * 0.9m,
        _ => throw new ArgumentOutOfRangeException(nameof(type)),
    };
}

public static class Demo
{
    public static void Run()
    {
        var calc = new PriceCalculator();
        foreach (var type in Enum.GetValues<CustomerType>())
            Console.WriteLine($"{type}: {calc.Final(type, 100m):0.00}");
    }
}
```

```python
from enum import Enum


class CustomerType(Enum):
    REGULAR = "regular"
    VIP = "vip"
    STUDENT = "student"


def final_price(kind: CustomerType, amount: float) -> float:
    # Every new customer type means editing this function (and re-testing all of it).
    if kind is CustomerType.REGULAR:
        return amount
    if kind is CustomerType.VIP:
        return amount * 0.8
    if kind is CustomerType.STUDENT:
        return amount * 0.9
    raise ValueError(kind)


for kind in CustomerType:
    print(f"{kind.name}: {final_price(kind, 100):.2f}")
```

```text
Regular: 100.00
Vip: 80.00
Student: 90.00
```

Вынесем правило скидки за абстракцию: новое правило — новый класс (или функция), калькулятор не меняется:
```csharp
public interface IDiscount { decimal Apply(decimal amount); }

public class NoDiscount : IDiscount { public decimal Apply(decimal amount) => amount; }
public class VipDiscount : IDiscount { public decimal Apply(decimal amount) => amount * 0.8m; }
public class StudentDiscount : IDiscount { public decimal Apply(decimal amount) => amount * 0.9m; }

// A new rule is a new class: PriceCalculator is closed for modification.
public class SeasonalDiscount : IDiscount { public decimal Apply(decimal amount) => amount - 5m; }

public class PriceCalculator
{
    public decimal Final(IDiscount discount, decimal amount) => discount.Apply(amount);
}

public static class Demo
{
    public static void Run()
    {
        var calc = new PriceCalculator();
        IDiscount[] rules = { new NoDiscount(), new VipDiscount(), new StudentDiscount(), new SeasonalDiscount() };
        foreach (var rule in rules)
            Console.WriteLine($"{rule.GetType().Name}: {calc.Final(rule, 100m):0.00}");
    }
}
```

```python
from typing import Callable

Discount = Callable[[float], float]

# A rule is just a function: a new rule is a new entry, final_price is closed for modification.
rules: dict[str, Discount] = {
    "regular": lambda amount: amount,
    "vip": lambda amount: amount * 0.8,
    "student": lambda amount: amount * 0.9,
}
rules["seasonal"] = lambda amount: amount - 5          # added without touching the code above


def final_price(rule: Discount, amount: float) -> float:
    return rule(amount)


for name, rule in rules.items():
    print(f"{name}: {final_price(rule, 100):.2f}")
```

```text
NoDiscount: 100.00
VipDiscount: 80.00
StudentDiscount: 90.00
SeasonalDiscount: 95.00
```

Правило `SeasonalDiscount` добавлено без правки `PriceCalculator`. Это [Strategy](../05-behavioral-patterns-1/basics.ru.md): полиморфизм вместо условных веток. В Python роль стратегии часто играет обычная функция.

## L — наследник заменяет предка

Класс `Square` «является» прямоугольником в геометрии, но не по поведению: установка одной стороны меняет другую, и код, написанный для `Rectangle`, ломается:
```csharp
public class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int Area => Width * Height;
}

// A square "is a" rectangle in geometry, but not in behaviour: setting one side changes the other.
public class Square : Rectangle
{
    public override int Width { get => base.Width; set { base.Width = value; base.Height = value; } }
    public override int Height { get => base.Height; set { base.Width = value; base.Height = value; } }
}

public static class Demo
{
    // Written against Rectangle and correct for every Rectangle...
    static int StretchToTen(Rectangle r) { r.Width = 10; r.Height = 5; return r.Area; }

    public static void Run()
    {
        Console.WriteLine($"Rectangle: {StretchToTen(new Rectangle())}");   // 50
        Console.WriteLine($"Square:    {StretchToTen(new Square())}");      // 25, the contract is broken
    }
}
```

```python
class Rectangle:
    def __init__(self, width, height):
        self._w, self._h = width, height

    width = property(lambda s: s._w, lambda s, v: setattr(s, "_w", v))
    height = property(lambda s: s._h, lambda s, v: setattr(s, "_h", v))

    def area(self):
        return self.width * self.height


class Square(Rectangle):                                  # setting one side changes the other
    def __init__(self, side):
        super().__init__(side, side)

    width = property(lambda s: s._w, lambda s, v: (setattr(s, "_w", v), setattr(s, "_h", v)))
    height = property(lambda s: s._h, lambda s, v: (setattr(s, "_w", v), setattr(s, "_h", v)))


def stretch_to_ten(r: Rectangle) -> int:                  # correct for every Rectangle...
    r.width = 10
    r.height = 5
    return r.area()


print("Rectangle:", stretch_to_ten(Rectangle(1, 1)))      # 50
print("Square:   ", stretch_to_ten(Square(1)))            # 25, the contract is broken
```

```text
Rectangle: 50
Square:    25
```

Проблема не в синтаксисе, а в контракте: у `Rectangle` стороны независимы, у `Square` — нет. Исправление — не наследовать то, что нельзя сохранить; общим остаётся только то, что обе фигуры гарантируют (площадь):
```csharp
// Do not inherit behaviour you cannot keep: share only what both really guarantee.
public interface IShape { int Area { get; } }

public record Rectangle(int Width, int Height) : IShape
{
    public int Area => Width * Height;
}

public record Square(int Side) : IShape
{
    public int Area => Side * Side;
}

public static class Demo
{
    public static void Run()
    {
        IShape[] shapes = { new Rectangle(10, 5), new Square(5) };
        foreach (var shape in shapes)
            Console.WriteLine($"{shape}: area {shape.Area}");
        // To "stretch" a shape you create a new one: with Rectangle and Square that is explicit.
        Console.WriteLine(new Rectangle(10, 5) with { Width = 20 });
    }
}
```

```python
from dataclasses import dataclass, replace
from typing import Protocol


class Shape(Protocol):
    def area(self) -> int: ...


@dataclass(frozen=True)
class Rectangle:
    width: int
    height: int

    def area(self) -> int:
        return self.width * self.height


@dataclass(frozen=True)
class Square:
    side: int

    def area(self) -> int:
        return self.side * self.side


shapes: list[Shape] = [Rectangle(10, 5), Square(5)]
for shape in shapes:
    print(shape, "area", shape.area())
print(replace(Rectangle(10, 5), width=20))                # "stretching" creates a new value
```

```text
Rectangle { Width = 10, Height = 5, Area = 50 }: area 50
Square { Side = 5, Area = 25 }: area 25
Rectangle { Width = 20, Height = 5, Area = 100 }
```

## I — узкие интерфейсы

Один «толстый» интерфейс заставляет простое устройство притворяться, что оно умеет всё, а ошибка обнаруживается только при выполнении:
```csharp
// One fat interface: every implementer must support everything.
public interface IMultiFunctionDevice
{
    void Print(string document);
    void Scan(string document);
    void Fax(string document);
}

public class OfficeMachine : IMultiFunctionDevice
{
    public void Print(string d) => Console.WriteLine($"print {d}");
    public void Scan(string d) => Console.WriteLine($"scan {d}");
    public void Fax(string d) => Console.WriteLine($"fax {d}");
}

public class CheapPrinter : IMultiFunctionDevice
{
    public void Print(string d) => Console.WriteLine($"print {d}");
    public void Scan(string d) => throw new NotSupportedException();   // forced to lie
    public void Fax(string d) => throw new NotSupportedException();
}

public static class Demo
{
    public static void Run()
    {
        IMultiFunctionDevice device = new CheapPrinter();
        device.Print("report");
        try { device.Scan("report"); }
        catch (NotSupportedException) { Console.WriteLine("scan: NotSupportedException at run time"); }
    }
}
```

```python
from abc import ABC, abstractmethod


class MultiFunctionDevice(ABC):                           # one fat interface
    @abstractmethod
    def print_doc(self, doc): ...

    @abstractmethod
    def scan(self, doc): ...

    @abstractmethod
    def fax(self, doc): ...


class CheapPrinter(MultiFunctionDevice):
    def print_doc(self, doc):
        print("print", doc)

    def scan(self, doc):
        raise NotImplementedError                         # forced to lie

    def fax(self, doc):
        raise NotImplementedError


device = CheapPrinter()
device.print_doc("report")
try:
    device.scan("report")
except NotImplementedError:
    print("scan: NotImplementedError at run time")
```

```text
print report
scan: NotSupportedException at run time
```

Разделим интерфейс на роли: клиент зависит только от того, чем пользуется, а недопустимый вызов не компилируется (в Python его находит статический анализатор):
```csharp
// Small role interfaces: a client depends only on what it uses.
public interface IPrinter { void Print(string document); }
public interface IScanner { void Scan(string document); }
public interface IFax { void Fax(string document); }

public class CheapPrinter : IPrinter
{
    public void Print(string d) => Console.WriteLine($"print {d}");
}

public class OfficeMachine : IPrinter, IScanner, IFax
{
    public void Print(string d) => Console.WriteLine($"print {d}");
    public void Scan(string d) => Console.WriteLine($"scan {d}");
    public void Fax(string d) => Console.WriteLine($"fax {d}");
}

public static class Demo
{
    static void Archive(IScanner scanner, string doc) => scanner.Scan(doc);     // needs only scanning

    public static void Run()
    {
        new CheapPrinter().Print("report");
        var machine = new OfficeMachine();
        machine.Print("report");
        Archive(machine, "contract");
        // Archive(new CheapPrinter(), "x");   // does not compile: a printer cannot scan
    }
}
```

```python
from typing import Protocol


class Printer(Protocol):
    def print_doc(self, doc: str) -> None: ...


class Scanner(Protocol):
    def scan(self, doc: str) -> None: ...


class CheapPrinter:                                       # only what it can do
    def print_doc(self, doc: str) -> None:
        print("print", doc)


class OfficeMachine:
    def print_doc(self, doc: str) -> None:
        print("print", doc)

    def scan(self, doc: str) -> None:
        print("scan", doc)


def archive(scanner: Scanner, doc: str) -> None:          # needs only scanning
    scanner.scan(doc)


CheapPrinter().print_doc("report")
machine = OfficeMachine()
machine.print_doc("report")
archive(machine, "contract")
# archive(CheapPrinter(), "x")   # a static checker such as mypy rejects this call
```

```text
print report
print report
scan contract
```

## D — зависеть от абстракций

Сервис заказов сам создаёт отправщика почты: бизнес-логика привязана к конкретной технологии, подменить её в тесте нечем:
```csharp
public class SmtpSender
{
    public void Send(string to, string text) => Console.WriteLine($"SMTP -> {to}: {text}");
}

public class OrderService
{
    private readonly SmtpSender _sender = new();          // high-level policy creates a low-level detail

    public void Place(string customerEmail) => _sender.Send(customerEmail, "order accepted");
}

public static class Demo
{
    public static void Run()
    {
        new OrderService().Place("ann@example.com");
        // To test Place without sending real mail we have no seam: SmtpSender is hard-wired.
    }
}
```

```python
class SmtpSender:
    def send(self, to, text):
        print(f"SMTP -> {to}: {text}")


class OrderService:
    def __init__(self):
        self._sender = SmtpSender()                       # high-level policy creates a low-level detail

    def place(self, email):
        self._sender.send(email, "order accepted")


OrderService().place("ann@example.com")
# To test place() without real mail we would have to patch SmtpSender globally.
```

```text
SMTP -> ann@example.com: order accepted
```

Сервис получает абстракцию снаружи (внедрение зависимости), а конкретная реализация выбирается там, где собирается приложение; в тесте подставляется двойник:
```csharp
public interface IMessageSender { void Send(string to, string text); }

public class SmtpSender : IMessageSender
{
    public void Send(string to, string text) => Console.WriteLine($"SMTP -> {to}: {text}");
}

public class OrderService
{
    private readonly IMessageSender _sender;
    public OrderService(IMessageSender sender) => _sender = sender;     // depends on an abstraction

    public void Place(string customerEmail) => _sender.Send(customerEmail, "order accepted");
}

public class FakeSender : IMessageSender                                 // a test double
{
    public List<string> Sent { get; } = new();
    public void Send(string to, string text) => Sent.Add($"{to}: {text}");
}

public static class Demo
{
    public static void Run()
    {
        new OrderService(new SmtpSender()).Place("ann@example.com");     // production wiring
        var fake = new FakeSender();
        new OrderService(fake).Place("bob@example.com");                 // test wiring
        Console.WriteLine($"fake recorded: {string.Join("; ", fake.Sent)}");
    }
}
```

```python
from typing import Protocol


class MessageSender(Protocol):
    def send(self, to: str, text: str) -> None: ...


class SmtpSender:
    def send(self, to: str, text: str) -> None:
        print(f"SMTP -> {to}: {text}")


class FakeSender:                                         # a test double
    def __init__(self):
        self.sent = []

    def send(self, to: str, text: str) -> None:
        self.sent.append(f"{to}: {text}")


class OrderService:
    def __init__(self, sender: MessageSender):            # depends on an abstraction
        self._sender = sender

    def place(self, email: str) -> None:
        self._sender.send(email, "order accepted")


OrderService(SmtpSender()).place("ann@example.com")       # production wiring
fake = FakeSender()
OrderService(fake).place("bob@example.com")               # test wiring
print("fake recorded:", "; ".join(fake.sent))
```

```text
SMTP -> ann@example.com: order accepted
fake recorded: bob@example.com: order accepted
```

Важно различать: **инверсия зависимостей** — принцип (верхний уровень владеет абстракцией, детали подстраиваются под неё), **внедрение зависимостей** — приём, **контейнер DI** — инструмент.

## Типичные ошибки новичков

- ❌ Понимать S как «в классе один метод» → ✅ одна причина для изменения, одна группа заинтересованных людей.
- ❌ Делать интерфейс на каждый класс «для SOLID» → ✅ абстракция там, где есть вторая реализация или нужна подмена.
- ❌ Решать задачу LSP проверками типа в вызывающем коде → ✅ исправить иерархию или контракт.
- ❌ Считать, что DIP — это использование контейнера DI → ✅ главное — направление зависимостей.
- ❌ Применять все принципы к скрипту на двадцать строк → ✅ принципы нужны там, где код будут менять.

## Аналогия: кухня ресторана

Если один повар одновременно принимает заказы, готовит, считает скидки и звонит клиентам, любое изменение (новая скидка, новый способ связи) требует вмешательства в его работу и рискует испортить остальное. Если у каждого своя роль, а повара взаимозаменяемы по общему «рабочему интерфейсу» (принять ингредиенты, вернуть блюдо), то нового повара можно поставить, не перестраивая кухню. Принципы SOLID — это разделение ролей, договор о том, что можно ожидать от замены, и узкие интерфейсы между ними.

```mermaid
classDiagram
    class OrderService {
        +checkout(items)
    }
    class Discount {
        <<interface>>
        +apply(total)
    }
    class Notifier {
        <<interface>>
        +send(total)
    }
    OrderService --> Discount
    OrderService --> Notifier
    Discount <|-- NoDiscount
    Discount <|-- VipDiscount
    Discount <|-- StudentDiscount
    Notifier <|-- EmailNotifier
    Notifier <|-- SmsNotifier
    Notifier <|-- PushNotifier
```

## Сценарий: оформление заказа до и после

`OrderServiceBefore` считает сумму, применяет скидку по виду клиента и формирует сообщение по каналу: три причины для изменения, два `if` на строках. `OrderService` после разделения получает скидку и уведомитель извне; конкретные `VipDiscount`, `SmsNotifier` реализуют общие интерфейсы. Затем в проект добавляются скидка для студентов и канал push, а в тесте вместо настоящего канала подставляется заглушка. Здесь пример на Python; те же приёмы на C# разобраны в разделах ниже. Скрипт `solid.py` использует только стандартную библиотеку (Python 3.13):

```python
from abc import ABC, abstractmethod
from dataclasses import dataclass

# ---- Before: one class, one switch, concrete dependencies ----
class OrderServiceBefore:
    def checkout(self, items, customer_kind, channel):
        total = sum(q * p for q, p in items)
        if customer_kind == "regular":
            total *= 1.0
        elif customer_kind == "vip":
            total = round(total * 0.9, 2)
        else:
            raise ValueError(customer_kind)
        if channel == "email":
            message = f"email: your total is {total:.2f}"
        elif channel == "sms":
            message = f"sms: total {total:.2f}"
        else:
            raise ValueError(channel)
        return total, message

# ---- After: each reason to change lives in its own place ----
class Discount(ABC):
    @abstractmethod
    def apply(self, total: float) -> float: ...

class NoDiscount(Discount):
    def apply(self, total): return total

class VipDiscount(Discount):
    def apply(self, total): return round(total * 0.9, 2)

class Notifier(ABC):
    @abstractmethod
    def send(self, total: float) -> str: ...

class EmailNotifier(Notifier):
    def send(self, total): return f"email: your total is {total:.2f}"

class SmsNotifier(Notifier):
    def send(self, total): return f"sms: total {total:.2f}"

@dataclass
class OrderService:
    discount: Discount          # depend on abstractions, injected from outside (D)
    notifier: Notifier
    def checkout(self, items):
        total = self.discount.apply(sum(q * p for q, p in items))
        return total, self.notifier.send(total)

items = [(2, 12.5), (4, 1.5)]
print("before:", OrderServiceBefore().checkout(items, "vip", "sms"))
print("after: ", OrderService(VipDiscount(), SmsNotifier()).checkout(items))

# New requirement: a student discount and a push channel.
class StudentDiscount(Discount):
    def apply(self, total): return total * 0.8

class PushNotifier(Notifier):
    def send(self, total): return f"push: {total:.2f} to pay"

print("new kinds, no edits to OrderService:", OrderService(StudentDiscount(), PushNotifier()).checkout(items))

# Testing without real channels: a fake notifier (L: any Notifier is substitutable).
class FakeNotifier(Notifier):
    def __init__(self): self.sent = []
    def send(self, total):
        self.sent.append(total); return "ok"
fake = FakeNotifier()
OrderService(NoDiscount(), fake).checkout(items)
print("test double saw:", fake.sent)

# The symptom of the 'before' version: an unknown value fails inside a method that mixes concerns.
try:
    OrderServiceBefore().checkout(items, "student", "push")
except ValueError as e:
    print("before fails for a new kind:", e)
```

```text
before: (27.9, 'sms: total 27.90')
after:  (27.9, 'sms: total 27.90')
new kinds, no edits to OrderService: (24.8, 'push: 24.80 to pay')
test double saw: [31.0]
before fails for a new kind: student
```

### Разбор

- Первые две строки показывают, что поведение сохранено: и до, и после для VIP-клиента и канала SMS получается `27.9` и то же сообщение. Рефакторинг не меняет результата, а меняет цену следующих правок.
- Принцип S (одна причина для изменения): скидки и каналы вынесены из `OrderService`; он только собирает порядок вызовов. Принцип O (открыт для расширения, закрыт для правки): строка «new kinds» — добавление `StudentDiscount` и `PushNotifier` потребовало лишь новых классов, `OrderService` не менялся. В версии «до» тот же запрос закончился ошибкой `student` (последняя строка): пришлось бы править метод и перепроверять все остальные ветки.
- Принцип D (зависеть от абстракций): `OrderService` знает только интерфейсы `Discount` и `Notifier`, их передают снаружи, поэтому в тесте подставляется `FakeNotifier` — он записал сумму `[31.0]` без отправки писем. Принцип L: любая реализация должна вести себя как договорено; скидка, возвращающая отрицательную сумму или нуль, формально подходит, но ломает ожидания вызывающего (см. «Попробуйте сами»). Принцип I: интерфейсы маленькие — по одному методу, никто не обязан реализовывать лишнее.
- Цена: вместо одного класса стало семь. Для двух видов скидки и двух каналов «до» проще; выгода появляется, когда виды продолжают добавляться и код нужно тестировать. Принципы — не цель, а способ удешевить ожидаемые изменения.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| SOLID-разделение | виды правил часто добавляются, код тестируют | два фиксированных варианта, код не меняется |
| один класс с `if` | прототип, правила не меняются | растёт число видов, пишутся тесты |
| функции вместо классов (стратегия как функция) | язык поддерживает функции первого класса | нужно состояние и несколько методов |
| таблица правил (данные) | правила настраивает бизнес | логика сложнее значения |
| паттерн «Стратегия» ([модуль 06](../06-behavioral-patterns-2/basics.ru.md)) | подмена алгоритма | один алгоритм |

Сравнение: SOLID — не закон, а набор эвристик о цене изменений. Те же идеи в других формулировках: «высокая связность, слабая зацепленность» ([основные принципы](../02-core-principles/basics.ru.md)), внедрение зависимостей ([модуль 07](../07-dependency-injection/basics.ru.md)), а их избыточное применение — в [анти-паттернах](../12-anti-patterns/basics.ru.md).

## Попробуйте сами

1. Создайте `Broken(Discount)` без метода `apply` и создайте объект. Что произойдёт?
2. Сделайте скидку, возвращающую `-total`, и вызовите `checkout([(1, 10.0)])`. Какой принцип нарушен?
3. Сколько файлов нужно править для нового канала в версиях «до» и «после»?

<details>
<summary>Ответы</summary>

1. `TypeError: Can't instantiate abstract class Broken without an implementation for abstract method 'apply'`: интерфейс проверяет контракт при создании объекта, а не посреди заказа.
2. Вернётся `(-10.0, 'email: your total is -10.00')`: нарушен принцип подстановки Лисков (L). Сигнатура совпала, но контракт «скидка не увеличивает и не делает сумму отрицательной» нарушен; такие условия записывают в документации и проверяют тестами.
3. «До»: правка существующего метода с `if` (риск для остальных веток). «После»: новый класс-уведомитель и место, где он подключается; `OrderService` не меняется.

</details>

## Итоги

- SOLID — пять эвристик о том, как сделать ожидаемые изменения дешёвыми.
- Одна причина для изменения на класс, расширение через новые классы, подстановка по контракту, узкие интерфейсы, зависимость от абстракций.
- Выгода — в тестируемости и в добавлении видов без правки существующего кода.
- Цена — больше классов; для стабильного кода разделение не нужно.

**Дальше:** SOLID — частная формулировка общих принципов проектирования: связность, зацепление, DRY, KISS, YAGNI. Они разобраны в модуле [«Основные принципы»](../02-core-principles/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — контракты, ковариантность, SOLID в Python
- Следующий модуль: [02 · Базовые принципы проектирования](../02-core-principles/overview.ru.md)
- Паттерны: [03 · Порождающие паттерны GoF](../03-creational-patterns/overview.ru.md)
- В C#: [Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/basics.ru.md)

## Источники

- [SOLID (Wikipedia)](https://en.wikipedia.org/wiki/SOLID)
- [Interfaces — C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
- [typing.Protocol — Python documentation](https://docs.python.org/3/library/typing.html#typing.Protocol)

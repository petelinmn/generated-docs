---
title: "Предметно-ориентированное проектирование: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 11-domain-driven-design
part: 3
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Предметно-ориентированное проектирование: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В сложной предметной области код расходится с языком бизнеса: «заказ» в продажах и в доставке — разные вещи, правила «заказ нельзя менять после оформления» разбросаны по контроллерам, а таблицы диктуют классы. Предметно-ориентированное проектирование (domain-driven design, DDD) строит код вокруг модели предметной области. Модуль разбирает сущность и объект-значение, агрегат и инварианты, доменное событие и ограниченный контекст; сквозной сценарий показывает заказ как корень агрегата, событие «заказ оформлен» и перевод клиента между контекстами продаж и доставки. Опирается на инкапсуляцию и «Tell, Don't Ask» из [модуля 02](../02-core-principles/basics.ru.md), репозиторий из [модуля 09](../09-data-access-patterns/basics.ru.md) и границу домена из [модуля 10](../10-architectural-patterns/basics.ru.md).

К концу модуля читатель умеет:

- отличить сущность от объекта-значения;
- защитить инварианты внутри агрегата;
- опубликовать доменное событие как факт в прошедшем времени;
- провести границу контекстов и перевести данные на ней.

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков. Формулировка ошибки Python про `unhashable` относится к версии 3.15 и в других версиях немного отличается.

## Зачем нужен DDD

Когда логика сложна, самая дорогая ошибка — неверное понимание предметной области. DDD снижает риск: разработчики и эксперты строят общую модель и язык, а код отражает их буквально. Тогда новое требование читается из модели, а не из россыпи условий.

| Понятие | Что это |
|---|---|
| Единый язык | общий словарь экспертов и разработчиков, он же в коде |
| Ограниченный контекст | граница, внутри которой модель и термины однозначны |
| Сущность | объект с идентичностью, живущий во времени |
| Объект-значение | объект без идентичности, определяется значениями |
| Агрегат | группа объектов с корнем и общими инвариантами |
| Доменное событие | факт, который произошёл в домене |

## Сущность и объект-значение

**Объект-значение** (деньги, адрес, диапазон дат) неизменяем, сравнивается по значениям и взаимозаменяем: пять евро равны пяти евро. **Сущность** (клиент, заказ) определяется идентичностью: клиент остаётся тем же, даже если сменил имя:
```csharp
// Value object: no identity, equality by value, immutable
public record Money(decimal Amount, string Currency)
{
    public Money Add(Money other) =>
        other.Currency == Currency ? this with { Amount = Amount + other.Amount }
                                   : throw new InvalidOperationException("different currencies");
}

// Entity: identity matters, state may change over time
public class Customer(Guid id, string name)
{
    public Guid Id { get; } = id;
    public string Name { get; set; } = name;

    public override bool Equals(object? obj) => obj is Customer c && c.Id == Id;     // equality by identity
    public override int GetHashCode() => Id.GetHashCode();
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new Money(5, "EUR") == new Money(5, "EUR"));                 // two different objects, equal values

        var id = Guid.NewGuid();
        var before = new Customer(id, "Ann");
        var after = new Customer(id, "Ann Smith");                                     // the same customer, renamed
        Console.WriteLine($"same customer: {before.Equals(after)}");
        Console.WriteLine($"different customers: {!new Customer(Guid.NewGuid(), "Ann").Equals(before)}");
    }
}
```

```python
from dataclasses import dataclass
from uuid import UUID, uuid4


@dataclass(frozen=True)                          # value object: no identity, equality by value, immutable
class Money:
    amount: float
    currency: str

    def add(self, other: "Money") -> "Money":
        if other.currency != self.currency:
            raise ValueError("different currencies")
        return Money(self.amount + other.amount, self.currency)


class Customer:                                  # entity: identity matters, state may change over time
    def __init__(self, id: UUID, name: str) -> None:
        self.id, self.name = id, name

    def __eq__(self, other) -> bool:             # equality by identity
        return isinstance(other, Customer) and other.id == self.id

    def __hash__(self) -> int:
        return hash(self.id)


print(Money(5, "EUR") == Money(5, "EUR"))        # two different objects, equal values

id = uuid4()
before = Customer(id, "Ann")
after = Customer(id, "Ann Smith")                # the same customer, renamed
print(f"same customer: {before == after}")
print(f"different customers: {Customer(uuid4(), 'Ann') != before}")
```

```text
True
same customer: True
different customers: True
```

`record` в C# и `frozen` `dataclass` в Python дают равенство по значениям «из коробки». У сущности равенство по идентификатору пишется явно (`Equals`/`GetHashCode`, `__eq__`/`__hash__`). Объекты-значения заменяют [примитивы](../08-code-smells-and-refactoring/basics.ru.md).

## Агрегат — граница согласованности

**Агрегат** — группа объектов, которые меняются вместе. Один из них — **корень**: только через него вносят изменения, и он гарантирует **инвариант** (правило, всегда истинное). Здесь заказ не даёт превысить лимит суммы:
```csharp
public record OrderLine(string Sku, int Quantity, decimal Price);

// Aggregate root: the only way in; it protects the invariant "an order total never exceeds the limit"
public class Order
{
    private readonly List<OrderLine> _lines = new();
    public IReadOnlyList<OrderLine> Lines => _lines;            // read-only view: outsiders cannot add lines directly
    public decimal Limit { get; }
    public Order(decimal limit) => Limit = limit;

    public decimal Total => _lines.Sum(l => l.Quantity * l.Price);

    public void AddLine(string sku, int quantity, decimal price)
    {
        if (quantity <= 0) throw new ArgumentException("quantity must be positive");
        if (Total + quantity * price > Limit) throw new InvalidOperationException($"limit {Limit} exceeded");
        _lines.Add(new OrderLine(sku, quantity, price));
    }
}

public static class Demo
{
    public static void Run()
    {
        var order = new Order(100m);
        order.AddLine("pen", 10, 2m);
        try { order.AddLine("book", 10, 10m); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
        Console.WriteLine($"lines: {order.Lines.Count}, total: {order.Total}");
        // order.Lines.Add(...) does not compile: IReadOnlyList has no Add
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class OrderLine:
    sku: str
    quantity: int
    price: float


class Order:                                     # aggregate root: the only way in; it protects the invariant
    def __init__(self, limit: float) -> None:
        self.limit = limit
        self._lines: list[OrderLine] = []

    @property
    def lines(self) -> tuple[OrderLine, ...]:    # a read-only view: outsiders cannot append directly
        return tuple(self._lines)

    @property
    def total(self) -> float:
        return sum(l.quantity * l.price for l in self._lines)

    def add_line(self, sku: str, quantity: int, price: float) -> None:
        if quantity <= 0:
            raise ValueError("quantity must be positive")
        if self.total + quantity * price > self.limit:
            raise ValueError(f"limit {self.limit} exceeded")
        self._lines.append(OrderLine(sku, quantity, price))


order = Order(100)
order.add_line("pen", 10, 2)
try:
    order.add_line("book", 10, 10)
except ValueError as e:
    print(e)
print(f"lines: {len(order.lines)}, total: {order.total}")
```

```text
limit 100 exceeded
lines: 1, total: 20
```

Попытка добавить строку сверх лимита отклонена, а список строк наружу отдаётся только для чтения: нельзя обойти корень и нарушить инвариант. Это [Tell, Don't Ask](../02-core-principles/basics.ru.md) в масштабе модели.

## Доменное событие

Событие — факт, уже случившийся в домене (`OrderPlaced`, название в прошедшем времени). Агрегат только **записывает** событие, а отправляется оно после успешного сохранения; подписчики реагируют каждый по-своему:
```csharp
public record OrderPlaced(int OrderId, decimal Total);        // a fact that happened, named in the past tense

public class Order(int id, decimal total)
{
    private readonly List<object> _events = new();
    public IReadOnlyList<object> Events => _events;

    public void Place() => _events.Add(new OrderPlaced(id, total));   // the aggregate records, it does not send
    public void ClearEvents() => _events.Clear();
}

public class EventDispatcher
{
    private readonly List<Action<object>> _handlers = new();
    public void Subscribe(Action<object> handler) => _handlers.Add(handler);
    public void Dispatch(IEnumerable<object> events)
    {
        foreach (var e in events) foreach (var h in _handlers) h(e);
    }
}

public static class Demo
{
    public static void Run()
    {
        var dispatcher = new EventDispatcher();
        dispatcher.Subscribe(e => { if (e is OrderPlaced p) Console.WriteLine($"email: order {p.OrderId} placed, total {p.Total}"); });
        dispatcher.Subscribe(e => { if (e is OrderPlaced p) Console.WriteLine($"stock: reserve items for order {p.OrderId}"); });

        var order = new Order(7, 59.9m);
        order.Place();
        // ... the order is saved here; only after a successful save are the events published
        dispatcher.Dispatch(order.Events);
        order.ClearEvents();
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class OrderPlaced:                               # a fact that happened, named in the past tense
    order_id: int
    total: float


class Order:
    def __init__(self, id: int, total: float) -> None:
        self.id, self.total, self.events = id, total, []

    def place(self) -> None:
        self.events.append(OrderPlaced(self.id, self.total))   # the aggregate records, it does not send


class EventDispatcher:
    def __init__(self) -> None:
        self._handlers = []

    def subscribe(self, handler) -> None:
        self._handlers.append(handler)

    def dispatch(self, events) -> None:
        for event in events:
            for handler in self._handlers:
                handler(event)


dispatcher = EventDispatcher()
dispatcher.subscribe(lambda e: print(f"email: order {e.order_id} placed, total {e.total}"))
dispatcher.subscribe(lambda e: print(f"stock: reserve items for order {e.order_id}"))

order = Order(7, 59.9)
order.place()
# ... the order is saved here; only after a successful save are the events published
dispatcher.dispatch(order.events)
order.events.clear()
```

```text
email: order 7 placed, total 59.9
stock: reserve items for order 7
```

Заказ не знает, что будут отправлены письмо и резерв на складе: эти реакции добавляются подписчиками, а агрегат не меняется ([Observer](../05-behavioral-patterns-1/overview.ru.md)).

## Ограниченный контекст

Слово «продукт» в продажах — это цена, в доставке — вес и габариты. Единая модель «продукта на всё» превращается в разросшийся класс с противоречиями. Лучше два контекста с собственными моделями и **слой-переводчик** (anti-corruption layer) на границе:
```csharp
// Context "Sales": a product is something with a price
public class SalesProduct { public string Sku = ""; public decimal Price; }

// Context "Shipping": a product is something with weight and size; it has no price at all
public class ShippingItem { public string Sku = ""; public double WeightKg; }

// Anti-corruption layer: translates the other context's model; the contexts never share classes
public class ShippingCatalog
{
    private readonly Dictionary<string, double> _weights = new() { ["pen"] = 0.02, ["book"] = 0.5 };

    public ShippingItem ToShippingItem(SalesProduct product) =>
        new() { Sku = product.Sku, WeightKg = _weights.GetValueOrDefault(product.Sku, 1.0) };
}

public static class Demo
{
    public static void Run()
    {
        var sold = new SalesProduct { Sku = "book", Price = 12m };
        var item = new ShippingCatalog().ToShippingItem(sold);
        Console.WriteLine($"sales sees {sold.Sku} for {sold.Price}; shipping sees {item.Sku} weighing {item.WeightKg} kg");
    }
}
```

```python
from dataclasses import dataclass


@dataclass
class SalesProduct:                              # context "Sales": a product is something with a price
    sku: str
    price: float


@dataclass
class ShippingItem:                              # context "Shipping": weight and size; no price at all
    sku: str
    weight_kg: float


class ShippingCatalog:                           # anti-corruption layer: translates the other context's model
    _weights = {"pen": 0.02, "book": 0.5}

    def to_shipping_item(self, product: SalesProduct) -> ShippingItem:
        return ShippingItem(product.sku, self._weights.get(product.sku, 1.0))


sold = SalesProduct("book", 12)
item = ShippingCatalog().to_shipping_item(sold)
print(f"sales sees {sold.sku} for {sold.price}; shipping sees {item.sku} weighing {item.weight_kg} kg")
```

```text
sales sees book for 12; shipping sees book weighing 0.5 kg
```

Контексты не делят классы: `ShippingCatalog` переводит `SalesProduct` в `ShippingItem`. Изменение модели продаж не ломает доставку, пока не изменился перевод.

## Типичные ошибки новичков

- ❌ Один класс на все смыслы слова → ✅ отдельные модели в разных контекстах.
- ❌ Изменять части агрегата в обход корня → ✅ только через корень.
- ❌ Сущность без идентификатора или с равенством по всем полям → ✅ явная идентичность.
- ❌ Изменяемый объект-значение → ✅ неизменяемый.
- ❌ DDD «на всякий случай» для CRUD → ✅ только при сложной логике.

## Аналогия: склад и бухгалтерия

Слово «товар» на складе означает коробки на полке, в бухгалтерии — строку с ценой и НДС. Это два контекста, и общий словарь не нужен, нужен переводчик на границе. Сам заказ — как папка с документами: менять её содержимое можно только через секретаря (корень агрегата), который следит, чтобы в ней не оказалось пустого заказа или чужой валюты. Купюра в 5 евро равна любой другой такой же — это значение; клиент с номером 7 остаётся собой, даже сменив адрес — это сущность.

```mermaid
flowchart LR
    subgraph Sales
      O[Order aggregate] --> E[OrderPlaced event]
    end
    E --> T[translation at the border]
    subgraph Shipping
      S[ShippingCustomer]
    end
    T --> S
```

## Сценарий: оформление заказа

`Money` — объект-значение: неизменяем и сравнивается по значению. `Order` — сущность и корень агрегата: у неё есть идентификатор, строки доступны только через методы, а инварианты (нельзя менять оформленный заказ, нельзя оформить пустой, нельзя смешивать валюты) проверяются внутри. `OrderPlaced` — событие. `SalesCustomer` и `ShippingCustomer` показывают два контекста, а `to_shipping` — перевод на границе. Скрипт `ddd.py` использует только стандартную библиотеку (Python 3.13):

```python
from dataclasses import dataclass, field

@dataclass(frozen=True)
class Money:                                   # value object: equal by value
    amount: int; currency: str
    def __add__(self, o):
        if o.currency != self.currency:
            raise ValueError("currency mismatch")
        return Money(self.amount + o.amount, self.currency)

@dataclass(frozen=True)
class OrderPlaced:                             # domain event: a fact in the past
    order_id: int; total: Money

class Order:                                   # aggregate root + entity (identity = id)
    def __init__(self, id):
        self.id, self._lines, self.status, self.events = id, [], "draft", []
    def add_line(self, name, price: Money):
        if self.status != "draft":
            raise ValueError("order is not editable")
        self._lines.append((name, price))      # invariants live inside the aggregate
    def total(self):
        t = self._lines[0][1]
        for _, p in self._lines[1:]:
            t = t + p
        return t
    def place(self):
        if not self._lines:
            raise ValueError("empty order")
        self.status = "placed"
        self.events.append(OrderPlaced(self.id, self.total()))

print("value equality:", Money(5, "EUR") == Money(5, "EUR"), "| entity identity:", Order(1) is Order(1))
o = Order(1); o.add_line("pen", Money(250, "EUR")); o.add_line("ink", Money(1000, "EUR"))
o.place()
print("events:", o.events)
for bad in (lambda: o.add_line("late", Money(1, "EUR")), lambda: Order(2).place(), lambda: Money(1, "EUR") + Money(1, "USD")):
    try: bad()
    except ValueError as e: print("invariant:", e)

# Bounded contexts: the same word means different things, translated at the border.
@dataclass
class SalesCustomer:            # sales cares about discounts
    id: int; discount: float
@dataclass
class ShippingCustomer:         # shipping cares about the address
    id: int; address: str
def to_shipping(c: SalesCustomer, addresses: dict) -> ShippingCustomer:
    return ShippingCustomer(c.id, addresses[c.id])
print("translated:", to_shipping(SalesCustomer(7, 0.1), {7: "Main St 1"}))

# Handling an event in another context, after the transaction.
shipments = []
for e in o.events:
    shipments.append(f"ship order {e.order_id}")
print("reaction:", shipments)
```

```text
value equality: True | entity identity: False
events: [OrderPlaced(order_id=1, total=Money(amount=1250, currency='EUR'))]
invariant: order is not editable
invariant: empty order
invariant: currency mismatch
translated: ShippingCustomer(id=7, address='Main St 1')
reaction: ['ship order 1']
```

### Разбор

- Значение и сущность: два `Money(5, "EUR")` равны (`True`), а два `Order(1)` — разные объекты (`False`); сущность отличают по идентификатору, а не по содержимому. Сложение денег разных валют отвергается внутри `Money`.
- Агрегат: после `place()` правка заказа отвергается (`order is not editable`), пустой заказ не оформляется (`empty order`). Все изменения идут через корень, поэтому инварианты нельзя обойти. В событии `OrderPlaced` итоговая сумма `1250 EUR` — факт, записанный в момент оформления.
- Контексты: `SalesCustomer` с полем скидки и `ShippingCustomer` с адресом — разные модели одного человека, а `to_shipping` — переводчик на границе. Реакция на событие (`reaction: ['ship order 1']`) выполняется в другом контексте, не связывая его с внутренностями заказа.

## Когда что использовать

| Понятие | Подходит | Не подходит, лучше |
|---|---|---|
| сущность | есть идентичность и жизненный цикл | достаточно значения: объект-значение |
| агрегат | группа объектов с общим инвариантом | независимые данные: отдельные сущности |
| доменное событие | другим частям нужно знать о факте | единственный потребитель: прямой вызов |
| ограниченный контекст | один термин значит разное | маленькое приложение с одним словарём |
| полный DDD | сложная предметная область и эксперт домена | CRUD без правил |

Сравнение: анемичная модель (данные в классах, логика в сервисах) проще, но правила рассыпаются по сервисам; DDD переносит их в агрегаты. Границы контекстов часто становятся границами сервисов — см. [декомпозицию в микросервисах](../../../microservices/overview.ru.md); доставка событий между контекстами с гарантиями — в [распределённых транзакциях](../../../system-design/modules/10-distributed-transactions/basics.ru.md).

## Попробуйте сами

1. Вызовите `place()` дважды у корректного заказа. Сколько событий накопится?
2. Присвойте `Money(1, "EUR").amount = 3`. Что произойдёт?
3. Добавьте в `o._lines` строку в другой валюте напрямую. Защищает ли агрегат?

<details>
<summary>Ответы</summary>

1. Два: повторное оформление не запрещено, и событие дублируется. Инвариант «оформить можно один раз» нужно добавить: `if self.status != "draft": raise ...`.
2. `FrozenInstanceError`: объект-значение неизменяем; новое значение создаётся новым объектом.
3. Не защищает: подчёркивание в Python — соглашение, и прямое обращение обходит проверку; ошибка проявится позже в `total()` (`currency mismatch`). Инварианты работают, только если доступ идёт через методы корня.

</details>

## Итоги

- Объект-значение сравнивается по значению и неизменяем, сущность — по идентификатору.
- Агрегат — граница согласованности: изменения идут через корень, инварианты внутри.
- Доменное событие — факт в прошедшем времени для остальных частей системы.
- Ограниченный контекст разделяет значения терминов и требует перевода на границе.

**Дальше:** приёмы моделирования описаны; чего избегать — типичные плохие решения, которые выглядят разумно, — в модуле [«Антипаттерны»](../12-anti-patterns/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — границы агрегатов, согласованность, карта контекстов
- Раньше: [10 · Архитектурные шаблоны](../10-architectural-patterns/basics.ru.md), [09 · Паттерны доступа к данным](../09-data-access-patterns/basics.ru.md), [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/basics.ru.md)
- Следующий модуль: [12 · Антипаттерны](../12-anti-patterns/overview.ru.md)

## Источники

- [Domain-Driven Design (Wikipedia)](https://en.wikipedia.org/wiki/Domain-driven_design)
- [Bounded Context (Fowler)](https://martinfowler.com/bliki/BoundedContext.html)
- [DDD Aggregate (Fowler)](https://martinfowler.com/bliki/DDD_Aggregate.html)
- [Tackle business complexity in a microservice with DDD and CQRS patterns — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/)

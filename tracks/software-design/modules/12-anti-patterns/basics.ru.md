---
title: "Антипаттерны: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 12-anti-patterns
part: 3
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Антипаттерны: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Антипаттерн — решение, которое выглядит разумным, но систематически приводит к проблемам. Его трудно заметить, потому что код работает. Модуль разбирает четыре частых случая: божественный объект, анемичную модель, наследование ради повторного использования и проглоченные исключения; сквозной сценарий на заказах и стеке показывает, как каждый из них прячет ошибку и как выглядит исправление. Опирается на [модуль 01](../01-solid/basics.ru.md) (единственная ответственность, подстановка), [модуль 02](../02-core-principles/basics.ru.md) (композиция вместо наследования) и [модуль 11](../11-domain-driven-design/basics.ru.md) (богатая модель домена).

К концу модуля читатель умеет:

- узнать божественный объект по числу причин для изменения;
- отличить анемичную модель от богатой;
- выбрать композицию вместо наследования ради повторного использования;
- обрабатывать исключения так, чтобы ошибка не терялась.

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Что такое антипаттерн

Антипаттерн — «паттерн наоборот»: повторяющееся решение, которое даёт больше вреда, чем пользы. Его опасность в том, что в момент выбора оно выглядит удобным и быстрым. Его признаки: повторяемость, видимая выгода в начале, растущая цена со временем и известный способ исправления.

| Антипаттерн | Чем вреден | Лекарство |
|---|---|---|
| Божественный объект | всё зависит от одного класса, тесты тяжёлые | разделить по причинам изменения |
| Анемичная модель | правила можно обойти | переместить логику к данным |
| Наследование ради кода | в класс попадают лишние операции | композиция |
| Проглоченные исключения | сбой превращается в неверное значение | явная ошибка |

## Божественный объект

**Божественный объект** (God Object, God Class) знает и делает слишком много: расчёт, хранение и уведомления в одном классе. Любое изменение затрагивает его, а в тесте приходится создавать всё окружение. Исправление — выделить обязанности и связать их через внедрение зависимостей ([07](../07-dependency-injection/basics.ru.md)):
```csharp
// Anti-pattern: one class does pricing, persistence and notification
public class OrderManager
{
    public List<string> Log = new();
    public decimal Price(decimal net) => net * 1.2m;                   // pricing rule
    public void Save(int id) => Log.Add($"saved {id}");                // persistence
    public void Notify(int id) => Log.Add($"mailed {id}");             // notification
}

// Better: each reason to change lives in its own small class
public class PriceCalculator { public decimal Price(decimal net) => net * 1.2m; }
public interface IOrderStore { void Save(int id); }
public interface INotifier { void Notify(int id); }

public class PlaceOrder(PriceCalculator calc, IOrderStore store, INotifier notifier)
{
    public decimal Run(int id, decimal net)
    {
        var price = calc.Price(net);
        store.Save(id);
        notifier.Notify(id);
        return price;
    }
}

public class FakeStore : IOrderStore { public void Save(int id) => Console.WriteLine($"store: saved {id}"); }
public class FakeNotifier : INotifier { public void Notify(int id) => Console.WriteLine($"notifier: mailed {id}"); }

public static class Demo
{
    public static void Run()
    {
        var god = new OrderManager();
        god.Save(1); god.Notify(1);
        Console.WriteLine($"god object log: {string.Join(", ", god.Log)}");
        var price = new PlaceOrder(new PriceCalculator(), new FakeStore(), new FakeNotifier()).Run(2, 100m);
        Console.WriteLine($"split version price: {price}");
    }
}
```

```python
# Anti-pattern: one class does pricing, persistence and notification
class OrderManager:
    def __init__(self): self.log = []
    def price(self, net): return net * 1.2
    def save(self, id): self.log.append(f"saved {id}")
    def notify(self, id): self.log.append(f"mailed {id}")

# Better: each reason to change lives in its own small class
class PriceCalculator:
    def price(self, net): return net * 1.2

class PlaceOrder:
    def __init__(self, calc, store, notifier):
        self.calc, self.store, self.notifier = calc, store, notifier
    def run(self, id, net):
        price = self.calc.price(net)
        self.store.save(id)
        self.notifier.notify(id)
        return price

class FakeStore:
    def save(self, id): print(f"store: saved {id}")

class FakeNotifier:
    def notify(self, id): print(f"notifier: mailed {id}")

god = OrderManager()
god.save(1); god.notify(1)
print(f"god object log: {', '.join(god.log)}")
price = PlaceOrder(PriceCalculator(), FakeStore(), FakeNotifier()).run(2, 100)
print(f"split version price: {price}")
```

```text
god object log: saved 1, mailed 1
store: saved 2
notifier: mailed 2
split version price: 120.0
```

Разделённая версия тестируется подменой хранилища и уведомлений. Это [SRP](../01-solid/basics.ru.md) на практике.

## Анемичная модель

**Анемичная модель** (anemic domain model) — сущности из одних свойств, а правила лежат в службах. Любой код может записать в поле недопустимое значение, минуя службу. Сравните с агрегатом, который защищает инвариант ([11](../11-domain-driven-design/basics.ru.md)):
```csharp
// Anti-pattern: a bag of data, rules live in a service and can be bypassed
public class AnemicAccount { public decimal Balance { get; set; } }

public class AccountService
{
    public void Withdraw(AnemicAccount a, decimal amount)
    {
        if (amount > a.Balance) throw new InvalidOperationException("insufficient funds");
        a.Balance -= amount;
    }
}

// Better: the object guards its own invariant
public class Account(decimal balance)
{
    public decimal Balance { get; private set; } = balance;
    public void Withdraw(decimal amount)
    {
        if (amount > Balance) throw new InvalidOperationException("insufficient funds");
        Balance -= amount;
    }
}

public static class Demo
{
    public static void Run()
    {
        var a = new AnemicAccount { Balance = 10 };
        a.Balance -= 50;                                              // nothing stops this
        Console.WriteLine($"anemic balance after bypass: {a.Balance}");
        var rich = new Account(10);
        try { rich.Withdraw(50); }
        catch (InvalidOperationException e) { Console.WriteLine($"rich account: {e.Message}, balance {rich.Balance}"); }
    }
}
```

```python
# Anti-pattern: a bag of data, rules live in a service and can be bypassed
class AnemicAccount:
    def __init__(self, balance): self.balance = balance

# Better: the object guards its own invariant
class Account:
    def __init__(self, balance): self._balance = balance
    @property
    def balance(self): return self._balance
    def withdraw(self, amount):
        if amount > self._balance:
            raise ValueError("insufficient funds")
        self._balance -= amount

a = AnemicAccount(10)
a.balance -= 50                                   # nothing stops this
print(f"anemic balance after bypass: {a.balance}")
rich = Account(10)
try:
    rich.withdraw(50)
except ValueError as e:
    print(f"rich account: {e}, balance {rich.balance}")
```

```text
anemic balance after bypass: -40
rich account: insufficient funds, balance 10
```

Баланс ушёл в минус, потому что инвариант жил вне данных. Богатая модель отвергает операцию и сохраняет состояние. Для простых данных без правил анемичная модель допустима: проблема только там, где правила есть.

## Наследование ради повторного использования

Если наследовать `List`, чтобы быстро получить стек, класс отдаёт наружу все операции списка, включая те, что ломают контракт стека. Наследование выражает отношение «является», а не «хочу переиспользовать код» ([Composition over Inheritance](../02-core-principles/basics.ru.md)):
```csharp
// Anti-pattern: inheriting to reuse code breaks the contract
public class BadStack<T> : List<T>
{
    public void Push(T x) => Add(x);
    public T Pop() { var x = this[^1]; RemoveAt(Count - 1); return x; }
}

// Better: compose and expose only what a stack allows
public class Stack2<T>
{
    private readonly List<T> _items = new();
    public int Count => _items.Count;
    public void Push(T x) => _items.Add(x);
    public T Pop() { var x = _items[^1]; _items.RemoveAt(_items.Count - 1); return x; }
}

public static class Demo
{
    public static void Run()
    {
        var bad = new BadStack<int>();
        bad.Push(1); bad.Push(2); bad.Push(3);
        bad.Insert(0, 99);                                            // not a stack operation, but allowed
        Console.WriteLine($"bad stack: {string.Join(",", bad)}");
        var good = new Stack2<int>();
        good.Push(1); good.Push(2);
        Console.WriteLine($"good stack pop: {good.Pop()}, count {good.Count}");
    }
}
```

```python
# Anti-pattern: inheriting to reuse code breaks the contract
class BadStack(list):
    def push(self, x): self.append(x)

# Better: compose and expose only what a stack allows
class Stack:
    def __init__(self): self._items = []
    def __len__(self): return len(self._items)
    def push(self, x): self._items.append(x)
    def pop(self): return self._items.pop()

bad = BadStack()
bad.push(1); bad.push(2); bad.push(3)
bad.insert(0, 99)                                 # not a stack operation, but allowed
print(f"bad stack: {','.join(map(str, bad))}")
good = Stack()
good.push(1); good.push(2)
print(f"good stack pop: {good.pop()}, count {len(good)}")
```

```text
bad stack: 99,1,2,3
good stack pop: 2, count 1
```

`Insert(0, 99)` вставил элемент «под» стек — это не операция стека. Композиция показывает только `Push`, `Pop` и `Count`.

## Проглоченные исключения

Пустой `catch` скрывает ошибку: вызывающий код не отличит настоящий ноль от сбоя. Либо обработайте ошибку осмысленно, либо пробросьте её с контекстом:
```csharp
// Anti-pattern: an empty catch hides the failure
public static class Demo
{
    static int ParseSwallow(string s)
    {
        try { return int.Parse(s); }
        catch { return 0; }                                           // "0" is now ambiguous: real zero or failure?
    }

    static int ParseSafe(string s) =>
        int.TryParse(s, out var n) ? n : throw new ArgumentException($"not a number: '{s}'");

    public static void Run()
    {
        Console.WriteLine($"swallowed: {ParseSwallow("abc")}, real zero: {ParseSwallow("0")}");
        try { ParseSafe("abc"); }
        catch (ArgumentException e) { Console.WriteLine($"explicit: {e.Message}"); }
    }
}
```

```python
# Anti-pattern: a bare except hides the failure
def parse_swallow(s):
    try:
        return int(s)
    except Exception:
        return 0                                  # 0 is now ambiguous: real zero or failure?

def parse_safe(s):
    try:
        return int(s)
    except ValueError as e:
        raise ValueError(f"not a number: '{s}'") from e

print(f"swallowed: {parse_swallow('abc')}, real zero: {parse_swallow('0')}")
try:
    parse_safe("abc")
except ValueError as e:
    print(f"explicit: {e}")
```

```text
swallowed: 0, real zero: 0
explicit: not a number: 'abc'
```

`ParseSwallow("abc")` и `ParseSwallow("0")` вернули одно и то же. Явная ошибка делает сбой видимым.

## Типичные ошибки новичков

- ❌ «Менеджер» или «Утилиты» на все случаи → ✅ классы с одной причиной изменения.
- ❌ Все правила в `*Service`, сущность — набор свойств → ✅ правила у данных.
- ❌ Наследование от коллекции ради нескольких методов → ✅ поле-коллекция внутри.
- ❌ `catch { }` или `except Exception: pass` → ✅ конкретное исключение и осмысленная реакция.

## Аналогия: дом с трещиной

Трещину в стене можно закрасить, и дом выглядит целым — так выглядит проглоченное исключение. «Универсальный» ящик, куда складывают всё, быстро становится свалкой (божественный объект). Дверь, приклеенная к стене потому, что «так проще», сначала удобна, а при ремонте мешает (наследование ради повторного использования). Антипаттерн подобен краске на трещине: проблема не исчезла, она стала невидимой.

```mermaid
flowchart TD
    A[code works] --> B{hides a problem?}
    B -->|catch Exception, return 0| C[swallowed error]
    B -->|one class does everything| D[God Object]
    B -->|data without behavior| E[anemic model]
    B -->|extends for convenience| F[leaky inheritance]
```

## Сценарий: четыре антипаттерна рядом с исправлением

Скрипт показывает пары «плохо — хорошо». `BadStack` наследует `list`, а `Stack` содержит список внутри. `parse_bad` глотает любое исключение, `parse_good` заменяет его понятной ошибкой с причиной. `anemic_pay` меняет статус заказа без проверки суммы, `RichOrder.pay` защищает правило. `GodOrder` считает свои обязанности. Скрипт `anti.py` использует только стандартную библиотеку (Python 3.13):

```python
import logging

# 1. Inheritance for reuse: a Stack that "is a" list leaks the whole list API.
class BadStack(list):
    def push(self, x): self.append(x)
    def pop_top(self): return self.pop()
class Stack:
    def __init__(self): self._items = []
    def push(self, x): self._items.append(x)
    def pop(self): return self._items.pop()
    def __len__(self): return len(self._items)
bad, good = BadStack(), Stack()
for s in (bad, good): s.push(1); s.push(2)
bad.insert(0, 99)                              # breaks the stack discipline
print("bad stack sees:", list(bad), "| good has insert:", hasattr(good, "insert"))

# 2. Swallowed exceptions.
def parse_bad(s):
    try: return int(s)
    except Exception: return 0                 # hides the problem
def parse_good(s):
    try: return int(s)
    except ValueError as e:
        raise ValueError(f"bad quantity {s!r}") from e
print("swallowed:", parse_bad("abc"), "(looks like a real zero)")
try: parse_good("abc")
except ValueError as e: print("explicit:", e, "| cause:", type(e.__cause__).__name__)

# 3. Anemic model vs rich model.
class AnemicOrder:
    def __init__(self): self.lines, self.status = [], "new"
def anemic_pay(o, amount, total):              # rule lives outside, can be skipped
    o.status = "paid"
class RichOrder:
    def __init__(self, total): self.total, self.status = total, "new"
    def pay(self, amount):
        if amount < self.total: raise ValueError("underpayment")
        self.status = "paid"
a = AnemicOrder(); anemic_pay(a, 1, 100)
r = RichOrder(100)
try: r.pay(1)
except ValueError: pass
print("anemic status:", a.status, "| rich status:", r.status)

# 4. God object: one class with many reasons to change (counted).
class GodOrder:
    def calc_total(self): ...
    def send_email(self): ...
    def save_to_db(self): ...
    def render_pdf(self): ...
    def audit(self): ...
reasons = [m for m in vars(GodOrder) if not m.startswith("__")]
print("god object responsibilities:", len(reasons), reasons)
```

```text
bad stack sees: [99, 1, 2] | good has insert: False
swallowed: 0 (looks like a real zero)
explicit: bad quantity 'abc' | cause: ValueError
anemic status: paid | rich status: new
god object responsibilities: 5 ['calc_total', 'send_email', 'save_to_db', 'render_pdf', 'audit']
```

### Разбор

- Наследование: `BadStack` унаследовал `insert`, и вставка в начало сломала дисциплину стека (`[99, 1, 2]`). `Stack` с композицией открывает только `push`, `pop` и `len`, лишнего интерфейса нет (`good has insert: False`). Наследовать стоит при отношении «является» с сохранением всех свойств родителя (принцип Лисков из [модуля 01](../01-solid/basics.ru.md)).
- Исключения: `parse_bad("abc")` вернул `0`, и ошибку не отличить от настоящего нуля. `parse_good` создаёт понятное сообщение и сохраняет исходную причину (`cause: ValueError`) через `raise ... from e`.
- Анемичная модель: `anemic_pay` пометил заказ оплаченным при оплате 1 вместо 100 (`anemic status: paid`), потому что правило лежит снаружи и его можно не вызвать; `RichOrder` отверг недоплату, и статус остался `new`.
- Божественный объект: пять методов — расчёт, почта, база, PDF и аудит — это пять причин для изменения одного класса. Каждую обязанность выносят в отдельный класс, а исходный остаётся координатором или исчезает.

## Когда что использовать

| Антипаттерн | Исправление | Когда допустимо |
|---|---|---|
| божественный объект | разделить по ответственности | короткий скрипт |
| анемичная модель | перенести правила в объект | простая передача данных (DTO) |
| наследование ради повторного использования | композиция | настоящее отношение «является» |
| проглоченное исключение | обработать, записать в журнал или перевыбросить | осознанное «не критично», записанное в журнал |

Сравнение: антипаттерн — не запрещённый приём, а решение с плохими последствиями в типичном контексте. Анемичная модель допустима для DTO ([модуль 09](../09-data-access-patterns/basics.ru.md)), короткий скрипт может быть «божественным» без вреда. Запахи кода из [модуля 08](../08-code-smells-and-refactoring/basics.ru.md) — симптомы, антипаттерны — устойчивые причины.

## Попробуйте сами

1. Проверьте `bad[::-1]` у `BadStack`. Что это показывает об интерфейсе?
2. В `except` запишите ошибку через `logging.exception` и сделайте `raise`. Достаточно ли записи в журнал без `raise`?
3. Всегда ли анемичная модель плоха?

<details>
<summary>Ответы</summary>

1. Срез работает и вернул `[3, 2, 1]` на экземпляре, который должен быть стеком: через наследование наружу вышли десятки методов списка, которые не относятся к стеку.
2. Исключение будет перевыброшено (`reraised`), и вызывающий узнает о сбое. Запись в журнал без `raise` оставит программу в продолжении работы с неверным состоянием; записи недостаточно, если дальше нельзя продолжать.
3. Нет: для передачи данных между слоями (DTO) логика не нужна. Проблема возникает, когда правила предметной области вынесены в сервисы и их можно обойти.

</details>

## Итоги

- Антипаттерн работает, но прячет проблему: поэтому его опасность в незаметности.
- Наследование ради повторного использования раскрывает лишний интерфейс: берите композицию.
- Проглоченное исключение превращает сбой в ложный результат; ошибку обрабатывают или перевыбрасывают.
- Правила предметной области держат в объекте, а не в сервисах рядом с данными.

**Дальше:** плохие решения названы; как использовать паттерны с учётом возможностей конкретного языка, не повторяя их дословно, — в модуле [«Паттерны и идиомы языка»](../13-patterns-and-language-idioms/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Service Locator, золотой молоток, избыточность
- Раньше: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/basics.ru.md), [11 · DDD](../11-domain-driven-design/basics.ru.md)

## Источники

- [Anti-pattern (Wikipedia)](https://en.wikipedia.org/wiki/Anti-pattern)
- [God object (Wikipedia)](https://en.wikipedia.org/wiki/God_object)
- [AnemicDomainModel (Fowler)](https://martinfowler.com/bliki/AnemicDomainModel.html)
- [Exception handling best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions)

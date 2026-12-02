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
status: verified
updated: 2026-12-02
---

# Антипаттерны: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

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

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Service Locator, золотой молоток, избыточность
- Раньше: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/basics.ru.md), [11 · DDD](../11-domain-driven-design/basics.ru.md)

## Источники

- [Anti-pattern (Wikipedia)](https://en.wikipedia.org/wiki/Anti-pattern)
- [God object (Wikipedia)](https://en.wikipedia.org/wiki/God_object)
- [AnemicDomainModel (Fowler)](https://martinfowler.com/bliki/AnemicDomainModel.html)
- [Exception handling best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions)

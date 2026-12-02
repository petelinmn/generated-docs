---
title: "Базовые принципы: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 02-core-principles
part: 1
tags: [dry,kiss,yagni,law-of-demeter,tell-dont-ask,composition-over-inheritance,coupling,cohesion,grasp]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Базовые принципы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков. Для каждого принципа — плохой вариант с симптомом и хороший вариант.

## DRY — не повторяй знание

Формулировка Эндрю Ханта и Дэйва Томаса (1999): «Каждое знание должно иметь единственное, недвусмысленное, авторитетное представление в системе». Речь о **знании** (правило, формула, константа), а не о совпадающих строках. Здесь правило о длине имени записано дважды — и уже разошлось:
```csharp
public static class Registration
{
    // The same rule ("a user name is 3-12 letters") is written in two places and already disagrees.
    public static bool CanRegister(string name) => name.Length >= 3 && name.Length <= 12 && name.All(char.IsLetter);

    public static bool CanRename(string name) => name.Length >= 3 && name.Length <= 20 && name.All(char.IsLetter);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"register 'AnnaMariaOlsen': {Registration.CanRegister("AnnaMariaOlsen")}");
        Console.WriteLine($"rename   'AnnaMariaOlsen': {Registration.CanRename("AnnaMariaOlsen")}");
    }
}
```

```python
def can_register(name: str) -> bool:
    # The same rule ("a user name is 3-12 letters") is written in two places and already disagrees.
    return 3 <= len(name) <= 12 and name.isalpha()


def can_rename(name: str) -> bool:
    return 3 <= len(name) <= 20 and name.isalpha()


print("register 'AnnaMariaOlsen':", can_register("AnnaMariaOlsen"))
print("rename   'AnnaMariaOlsen':", can_rename("AnnaMariaOlsen"))
```

```text
register 'AnnaMariaOlsen': False
rename   'AnnaMariaOlsen': True
```

Одно правило — одно место:
```csharp
public static class UserName
{
    public const int MinLength = 3, MaxLength = 12;          // one place that knows the rule

    public static bool IsValid(string name) =>
        name.Length is >= MinLength and <= MaxLength && name.All(char.IsLetter);
}

public static class Registration
{
    public static bool CanRegister(string name) => UserName.IsValid(name);
    public static bool CanRename(string name) => UserName.IsValid(name);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"register 'AnnaMariaOlsen': {Registration.CanRegister("AnnaMariaOlsen")}");
        Console.WriteLine($"rename   'AnnaMariaOlsen': {Registration.CanRename("AnnaMariaOlsen")}");
    }
}
```

```python
MIN_LENGTH, MAX_LENGTH = 3, 12                            # one place that knows the rule


def is_valid_user_name(name: str) -> bool:
    return MIN_LENGTH <= len(name) <= MAX_LENGTH and name.isalpha()


def can_register(name: str) -> bool:
    return is_valid_user_name(name)


def can_rename(name: str) -> bool:
    return is_valid_user_name(name)


print("register 'AnnaMariaOlsen':", can_register("AnnaMariaOlsen"))
print("rename   'AnnaMariaOlsen':", can_rename("AnnaMariaOlsen"))
```

```text
register 'AnnaMariaOlsen': False
rename   'AnnaMariaOlsen': False
```

Теперь оба сценария дают одинаковый ответ. Но **случайное сходство — не дублирование**: если правило регистрации и правило переименования могут измениться независимо (разные заинтересованные стороны), объединять их рано. Практическая мера — «правило трёх»: терпеть две копии и выделять общее на третьей, когда видно, что именно меняется вместе.

## KISS — делай проще

Принцип «Keep it simple» известен в инженерии с 1960 года (в приписывании Келли Джонсону из Lockheed Skunk Works). В коде это значит: выбирайте самое простое решение, которое работает, а сложность — только под доказанную потребность. Простота — свойство читаемости и числа сущностей, а не числа строк.

## YAGNI — не пиши, пока не нужно

«You aren't gonna need it» пришёл из экстремального программирования: реализовывать функциональность нужно, когда она **нужна**, а не когда её предвидят (Рон Джеффрис, 1998). Здесь для одной настройки написана подключаемая инфраструктура «на вырост»:
```csharp
// "We might need other formats and plugins one day" - for a single setting.
public interface ISettingSource<T> { T Read(string key); }
public interface ISettingParser<T> { T Parse(string raw); }

public class PluggableSettingProvider<T>
{
    private readonly ISettingSource<string> _source;
    private readonly ISettingParser<T> _parser;
    public PluggableSettingProvider(ISettingSource<string> source, ISettingParser<T> parser)
        => (_source, _parser) = (source, parser);

    public T Get(string key) => _parser.Parse(_source.Read(key));
}

public class EnvSource : ISettingSource<string> { public string Read(string key) => "30"; }
public class IntParser : ISettingParser<int> { public int Parse(string raw) => int.Parse(raw); }

public static class Demo
{
    public static void Run()
    {
        var timeout = new PluggableSettingProvider<int>(new EnvSource(), new IntParser()).Get("TIMEOUT");
        Console.WriteLine($"timeout = {timeout}");
    }
}
```

```python
from abc import ABC, abstractmethod


class SettingSource(ABC):                                 # "we might need other formats one day"
    @abstractmethod
    def read(self, key): ...


class SettingParser(ABC):
    @abstractmethod
    def parse(self, raw): ...


class PluggableSettingProvider:
    def __init__(self, source: SettingSource, parser: SettingParser):
        self._source, self._parser = source, parser

    def get(self, key):
        return self._parser.parse(self._source.read(key))


class EnvSource(SettingSource):
    def read(self, key):
        return "30"


class IntParser(SettingParser):
    def parse(self, raw):
        return int(raw)


print("timeout =", PluggableSettingProvider(EnvSource(), IntParser()).get("TIMEOUT"))
```

```text
timeout = 30
```

Всё то же поведение проще:
```csharp
public static class Settings
{
    // The only need today: an integer from the environment. Extend when a second need appears.
    public static int Timeout => int.TryParse(Environment.GetEnvironmentVariable("TIMEOUT"), out var v) ? v : 30;
}

public static class Demo
{
    public static void Run() => Console.WriteLine($"timeout = {Settings.Timeout}");
}
```

```python
import os

# The only need today: an integer from the environment. Extend when a second need appears.
timeout = int(os.environ.get("TIMEOUT", "30"))
print("timeout =", timeout)
```

```text
timeout = 30
```

Когда понадобится второй источник настроек, абстракция появится — с реальным примером, который покажет, что именно меняется. Это не отказ от гибкости: это перенос её оплаты на момент, когда она нужна.

## Закон Деметры — говори с соседями

Закон Деметры предложили в 1987 году в проекте Demeter (Северо-Восточный университет): «каждый модуль должен общаться только со своими друзьями, не с посторонними». Метод объекта может вызывать методы самого объекта, своих параметров, созданных в нём объектов и своих полей. Цепочка `order.Customer.Address.City.Name` нарушает это: вызывающий знает всю структуру:
```csharp
public record City(string Name);
public record Address(City City);
public record Customer(Address Address);
public record Order(Customer Customer);

public static class Demo
{
    public static void Run()
    {
        var order = new Order(new Customer(new Address(new City("Riga"))));
        // The caller knows the whole chain: Order -> Customer -> Address -> City -> Name.
        Console.WriteLine($"ship to {order.Customer.Address.City.Name}");
    }
}
```

```python
from dataclasses import dataclass


@dataclass
class City:
    name: str


@dataclass
class Address:
    city: City


@dataclass
class Customer:
    address: Address


@dataclass
class Order:
    customer: Customer


order = Order(Customer(Address(City("Riga"))))
# The caller knows the whole chain: order -> customer -> address -> city -> name.
print("ship to", order.customer.address.city.name)
```

```text
ship to Riga
```

Каждый объект раскрывает только то, что нужно соседу, а внутреннее устройство остаётся внутри:
```csharp
public record City(string Name);
public record Address(City City) { public string CityName => City.Name; }
public record Customer(Address Address) { public string CityName => Address.CityName; }

public record Order(Customer Customer)
{
    public string ShippingCity => Customer.CityName;       // each class talks only to its neighbour
}

public static class Demo
{
    public static void Run()
    {
        var order = new Order(new Customer(new Address(new City("Riga"))));
        Console.WriteLine($"ship to {order.ShippingCity}");
    }
}
```

```python
from dataclasses import dataclass


@dataclass
class City:
    name: str


@dataclass
class Address:
    city: City

    @property
    def city_name(self) -> str:
        return self.city.name


@dataclass
class Customer:
    address: Address

    @property
    def city_name(self) -> str:
        return self.address.city_name


@dataclass
class Order:
    customer: Customer

    @property
    def shipping_city(self) -> str:                       # each class talks only to its neighbour
        return self.customer.city_name


print("ship to", Order(Customer(Address(City("Riga")))).shipping_city)
```

```text
ship to Riga
```

Если структура адреса изменится, правка останется внутри `Address` и `Customer`, а вызывающий код не заметит. Цена — «делегирующие» методы; их разумное число — компромисс (см. [продвинутую теорию](advanced.ru.md#исключения-из-закона-деметры)).

## Tell, Don't Ask — приказывай, а не спрашивай

Если вызывающий код читает состояние объекта, принимает решение и меняет состояние обратно, логика «украдена» у объекта. Правило «нельзя уйти в минус» ниже живёт в вызывающем коде — и второй вызывающий забыл о нём:
```csharp
public class Account
{
    public decimal Balance { get; set; }                   // anyone can read and change the state
}

public static class Demo
{
    public static void Run()
    {
        var account = new Account { Balance = 100m };
        // The rule "no overdraft" lives in the caller; every caller must repeat it.
        if (account.Balance >= 150m) account.Balance -= 150m;
        else Console.WriteLine("caller refused the withdrawal");

        account.Balance -= 150m;                             // another caller forgot the check
        Console.WriteLine($"balance = {account.Balance}");
    }
}
```

```python
class Account:
    def __init__(self, balance):
        self.balance = balance                            # anyone can read and change the state


account = Account(100)
# The rule "no overdraft" lives in the caller; every caller must repeat it.
if account.balance >= 150:
    account.balance -= 150
else:
    print("caller refused the withdrawal")

account.balance -= 150                                    # another caller forgot the check
print("balance =", account.balance)
```

```text
caller refused the withdrawal
balance = -50
```

Объект сам охраняет свой инвариант, а изменение состояния закрыто:
```csharp
public class Account
{
    public decimal Balance { get; private set; }
    public Account(decimal opening) => Balance = opening;

    public bool TryWithdraw(decimal amount)                 // the object protects its own invariant
    {
        if (amount > Balance) return false;
        Balance -= amount;
        return true;
    }
}

public static class Demo
{
    public static void Run()
    {
        var account = new Account(100m);
        Console.WriteLine($"withdraw 150: {account.TryWithdraw(150m)}");
        Console.WriteLine($"withdraw  60: {account.TryWithdraw(60m)}");
        Console.WriteLine($"balance = {account.Balance}");
    }
}
```

```python
class Account:
    def __init__(self, opening):
        self._balance = opening

    @property
    def balance(self):
        return self._balance

    def try_withdraw(self, amount) -> bool:               # the object protects its own invariant
        if amount > self._balance:
            return False
        self._balance -= amount
        return True


account = Account(100)
print("withdraw 150:", account.try_withdraw(150))
print("withdraw  60:", account.try_withdraw(60))
print("balance =", account.balance)
```

```text
withdraw 150: False
withdraw  60: True
balance = 40
```

Баланс уже нельзя «забыть проверить»: правило находится в одном месте и действует для всех вызывающих.

## Композиция вместо наследования

Книга GoF советует: предпочитайте композицию объектов наследованию классов. Наследование связывает наследника с предком навсегда и растёт комбинаторно: каждая новая комбинация поведений — новый подкласс:
```csharp
// Inheritance: every combination of behaviours needs a new subclass.
public abstract class Duck { public abstract string Fly(); public abstract string Quack(); }
public class MallardDuck : Duck { public override string Fly() => "flaps"; public override string Quack() => "quack"; }
public class RubberDuck : Duck { public override string Fly() => "cannot fly"; public override string Quack() => "squeak"; }
public class RocketDuck : Duck { public override string Fly() => "rocket"; public override string Quack() => "quack"; }
// ...and a "rocket rubber duck" is a fourth class, a "silent rocket duck" a fifth.

public static class Demo
{
    public static void Run()
    {
        foreach (Duck d in new Duck[] { new MallardDuck(), new RubberDuck(), new RocketDuck() })
            Console.WriteLine($"{d.GetType().Name}: {d.Fly()}, {d.Quack()}");
    }
}
```

```python
class Duck:
    def fly(self): raise NotImplementedError
    def quack(self): raise NotImplementedError


class MallardDuck(Duck):
    def fly(self): return "flaps"
    def quack(self): return "quack"


class RubberDuck(Duck):
    def fly(self): return "cannot fly"
    def quack(self): return "squeak"


class RocketDuck(Duck):
    def fly(self): return "rocket"
    def quack(self): return "quack"


# ...and a "rocket rubber duck" is a fourth class, a "silent rocket duck" a fifth.
for d in (MallardDuck(), RubberDuck(), RocketDuck()):
    print(f"{type(d).__name__}: {d.fly()}, {d.quack()}")
```

```text
MallardDuck: flaps, quack
RubberDuck: cannot fly, squeak
RocketDuck: rocket, quack
```

Композиция собирает поведение из частей, которые можно менять независимо и во время выполнения:
```csharp
public delegate string FlyBehavior();
public delegate string QuackBehavior();

public class Duck
{
    private readonly FlyBehavior _fly;
    private readonly QuackBehavior _quack;
    public Duck(FlyBehavior fly, QuackBehavior quack) => (_fly, _quack) = (fly, quack);
    public string Describe() => $"{_fly()}, {_quack()}";
}

public static class Demo
{
    public static void Run()
    {
        FlyBehavior flaps = () => "flaps", none = () => "cannot fly", rocket = () => "rocket";
        QuackBehavior quack = () => "quack", squeak = () => "squeak", silent = () => "...";

        Console.WriteLine($"mallard:        {new Duck(flaps, quack).Describe()}");
        Console.WriteLine($"rubber:         {new Duck(none, squeak).Describe()}");
        Console.WriteLine($"silent rocket:  {new Duck(rocket, silent).Describe()}");   // a new mix, no new class
    }
}
```

```python
from typing import Callable


class Duck:
    def __init__(self, fly: Callable[[], str], quack: Callable[[], str]):
        self._fly, self._quack = fly, quack

    def describe(self) -> str:
        return f"{self._fly()}, {self._quack()}"


flaps, cannot_fly, rocket = (lambda: "flaps"), (lambda: "cannot fly"), (lambda: "rocket")
quack, squeak, silent = (lambda: "quack"), (lambda: "squeak"), (lambda: "...")

print("mallard:       ", Duck(flaps, quack).describe())
print("rubber:        ", Duck(cannot_fly, squeak).describe())
print("silent rocket: ", Duck(rocket, silent).describe())  # a new mix, no new class
```

```text
mallard:        flaps, quack
rubber:         cannot fly, squeak
silent rocket:  rocket, ...
```

«Тихая уточка-ракета» получилась без нового класса. Это не запрет наследования: оно уместно для настоящего отношения «является» с сохранением контракта ([LSP](../01-solid/basics.ru.md#l--наследник-заменяет-предка)); композиция — выбор по умолчанию.

## Типичные ошибки новичков

- ❌ Объединять любой похожий код в одну функцию → ✅ объединять одно и то же **знание**.
- ❌ Добавлять расширяемость «на всякий случай» → ✅ дождаться второго реального случая.
- ❌ Читать цепочки `a.b.c.d` в бизнес-логике → ✅ добавить метод у соседа.
- ❌ Проверять инвариант в каждом вызывающем коде → ✅ метод объекта, который его охраняет.
- ❌ Наследоваться ради повторного использования кода → ✅ композиция и делегирование.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — связанность, связность, GRASP
- Раньше: [01 · SOLID](../01-solid/basics.ru.md)
- Следующий модуль: [03 · Порождающие паттерны GoF](../03-creational-patterns/overview.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/basics.ru.md)

## Источники

- [Don't repeat yourself (Wikipedia)](https://en.wikipedia.org/wiki/Don%27t_repeat_yourself)
- [You aren't gonna need it (Wikipedia)](https://en.wikipedia.org/wiki/You_aren%27t_gonna_need_it)
- [Law of Demeter (Wikipedia)](https://en.wikipedia.org/wiki/Law_of_Demeter)
- [Composition over inheritance (Wikipedia)](https://en.wikipedia.org/wiki/Composition_over_inheritance)

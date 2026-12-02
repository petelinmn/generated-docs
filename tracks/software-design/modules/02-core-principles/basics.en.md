---
title: "Core principles: basics"
lang: en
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

# Core principles: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# on .NET 11 (C# 15), Python on 3.15; the outputs are copied from the runs. Each principle shows a bad version with its symptom and a good version.

## DRY — do not repeat knowledge

The formulation by Andrew Hunt and Dave Thomas (1999): "Every piece of knowledge must have a single, unambiguous, authoritative representation within a system". It is about **knowledge** (a rule, a formula, a constant), not about identical lines. Here the rule about name length is written twice and has already diverged:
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

One rule, one place:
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

Now both scenarios give the same answer. But **accidental similarity is not duplication**: if the registration rule and the renaming rule can change independently (different stakeholders), merging them is premature. A practical measure is the "rule of three": tolerate two copies and extract the common part at the third, when it is clear what changes together.

## KISS — keep it simple

"Keep it simple" has been known in engineering since 1960 (the acronym is attributed to Kelly Johnson of Lockheed Skunk Works). In code it means: choose the simplest solution that works, and add complexity only for a proven need. Simplicity is a property of readability and of the number of entities, not of the number of lines.

## YAGNI — do not write until needed

"You aren't gonna need it" comes from extreme programming: implement functionality when it is **needed**, not when it is foreseen (Ron Jeffries, 1998). Here a pluggable infrastructure "for growth" is written for a single setting:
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

The same behaviour is simpler:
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

When the second source of settings is needed, the abstraction will appear, with a real example showing what exactly varies. This is not a rejection of flexibility: it moves the payment for it to the moment it is needed.

## The Law of Demeter — talk to your neighbours

The Law of Demeter was proposed in 1987 in the Demeter project (Northeastern University): "each unit should only talk to its friends; don't talk to strangers". A method of an object may call methods of the object itself, of its parameters, of objects created in it and of its fields. The chain `order.Customer.Address.City.Name` violates this: the caller knows the whole structure:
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

Each object exposes only what its neighbour needs, and the internal structure stays inside:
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

If the structure of the address changes, the edit stays inside `Address` and `Customer`, and the calling code will not notice. The price is "delegating" methods; their reasonable number is a compromise (see the [advanced theory](advanced.en.md#exceptions-to-the-law-of-demeter)).

## Tell, Don't Ask — command, do not query

If the code reads an object's state, makes a decision and changes the state back, the logic is "stolen" from the object. The rule "no overdraft" below lives in the caller, and a second caller forgot it:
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

The object guards its own invariant, and changing the state is closed:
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

The balance can no longer be "forgotten to check": the rule lives in one place and applies to every caller.

## Composition over inheritance

The GoF book advises: favour object composition over class inheritance. Inheritance ties a subclass to its parent forever and grows combinatorially: every new combination of behaviours is a new subclass:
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

Composition assembles behaviour from parts that can be changed independently and at run time:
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

The "silent rocket duck" appeared without a new class. This is not a ban on inheritance: it is right for a true "is a" relation that keeps the contract ([LSP](../01-solid/basics.en.md#l--a-subclass-replaces-its-parent)); composition is the default choice.

## Common beginner mistakes

- ❌ Merging any similar code into one function → ✅ merge the same **knowledge**.
- ❌ Adding extensibility "just in case" → ✅ wait for the second real case.
- ❌ Reading `a.b.c.d` chains in business logic → ✅ add a method to the neighbour.
- ❌ Checking an invariant in every caller → ✅ a method of the object that guards it.
- ❌ Inheriting to reuse code → ✅ composition and delegation.

## Related materials

- Next: [advanced theory](advanced.en.md) — coupling, cohesion, GRASP
- Before: [01 · SOLID](../01-solid/basics.en.md)
- Next module: [03 · Creational GoF patterns](../03-creational-patterns/overview.en.md)
- In C#: [OOP basics](../../../csharp/modules/04-oop-basics/basics.en.md)

## Sources

- [Don't repeat yourself (Wikipedia)](https://en.wikipedia.org/wiki/Don%27t_repeat_yourself)
- [You aren't gonna need it (Wikipedia)](https://en.wikipedia.org/wiki/You_aren%27t_gonna_need_it)
- [Law of Demeter (Wikipedia)](https://en.wikipedia.org/wiki/Law_of_Demeter)
- [Composition over inheritance (Wikipedia)](https://en.wikipedia.org/wiki/Composition_over_inheritance)

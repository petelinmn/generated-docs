---
title: "SOLID: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# SOLID: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The code was run on C# (.NET 11) and Python 3.15.

## LSP: the contract matters more than inheritance

The Liskov substitution principle is stated through a **contract**: a subtype may weaken preconditions and strengthen postconditions, but not the other way round, and must preserve invariants. The simplest violation is a strengthened precondition: the base class accepts any name, the subclass only `*.pdf`:
```csharp
public class Storage
{
    public virtual void Save(string name, string data)      // contract: any non-empty name is accepted
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentException("name is required");
        Console.WriteLine($"saved {name}");
    }
}

public class PdfStorage : Storage
{
    public override void Save(string name, string data)      // a stronger precondition: only *.pdf names
    {
        if (!name.EndsWith(".pdf")) throw new ArgumentException("only .pdf names");
        base.Save(name, data);
    }
}

public static class Demo
{
    static void Archive(Storage storage) => storage.Save("report.txt", "...");   // fine for any Storage

    public static void Run()
    {
        Archive(new Storage());
        try { Archive(new PdfStorage()); }
        catch (ArgumentException e) { Console.WriteLine($"PdfStorage broke the caller: {e.Message}"); }
    }
}
```

```python
class Storage:
    def save(self, name: str, data: str) -> None:        # contract: any non-empty name is accepted
        if not name:
            raise ValueError("name is required")
        print("saved", name)


class PdfStorage(Storage):
    def save(self, name: str, data: str) -> None:        # a stronger precondition: only *.pdf names
        if not name.endswith(".pdf"):
            raise ValueError("only .pdf names")
        super().save(name, data)


def archive(storage: Storage) -> None:                    # fine for any Storage
    storage.save("report.txt", "...")


archive(Storage())
try:
    archive(PdfStorage())
except ValueError as e:
    print("PdfStorage broke the caller:", e)
```

```text
saved report.txt
PdfStorage broke the caller: only .pdf names
```

`Archive` is correct for any `Storage` but breaks on `PdfStorage`. The rules for a subtype (Liskov and Wing, 1994):

| Part of the contract | What a subclass may do |
|---|---|
| preconditions | not strengthen (accept at least as many inputs) |
| postconditions | not weaken (promise at least as much) |
| invariants | preserve |
| exceptions | not throw new types that are not subtypes of known ones |
| "history" | not add state changes the parent does not have (a mutable point is not a subtype of an immutable one) |

## Covariance and type safety

Covariance is acceptable where data is only read. Arrays in C# are covariant, which gives an error at run time, while `IReadOnlyList<T>` is safe covariance:
```csharp
public class Animal { }
public class Cat : Animal { }
public class Dog : Animal { }

public static class Demo
{
    public static void Run()
    {
        Animal[] animals = new Cat[2];                       // arrays are covariant: this compiles
        try { animals[0] = new Dog(); }                      // ...but a Dog is not a Cat
        catch (ArrayTypeMismatchException) { Console.WriteLine("ArrayTypeMismatchException at run time"); }

        IReadOnlyList<Animal> safe = new List<Cat>();        // covariant and read-only: safe by construction
        Console.WriteLine($"IReadOnlyList<Animal> from List<Cat>: {safe.Count} items");
        // List<Animal> bad = new List<Cat>();               // does not compile: List<T> is invariant
    }
}
```

```text
ArrayTypeMismatchException at run time
IReadOnlyList<Animal> from List<Cat>: 0 items
```

`List<T>` is invariant (a `List<Cat>` cannot be assigned to a `List<Animal>` variable), while `IReadOnlyList<out T>` is covariant: reading a `Cat` as an `Animal` is safe, writing is not. It is the same LSP idea at the type level.

## SOLID in Python: protocols, ABCs and duck typing

In Python the principles are realised differently than in C# because interfaces are **not required**:

| Approach | What it gives | When |
|---|---|---|
| duck typing | any object with the needed methods fits | scripts, small modules |
| `abc.ABC` with `@abstractmethod` | an error on creating an object without the required methods | a hierarchy with shared code in the base |
| `typing.Protocol` | structural typing: checked by a static checker | a "role" interface (ISP), dependency injection (DIP) |

An abstract class will not let you create an object if a method is not implemented:
```python
from abc import ABC, abstractmethod


class Shape(ABC):
    @abstractmethod
    def area(self) -> float: ...


class Square(Shape):
    pass                                                  # forgot to implement area()


try:
    Square()
except TypeError as e:
    print("TypeError:", e)

# Duck typing needs no base class at all; a Protocol only describes the shape for type checkers.
class Circle:
    def area(self) -> float:
        return 3.14

print(Circle().area())
```

```text
TypeError: Can't instantiate abstract class Square without an implementation for abstract method 'area'
3.14
```

A protocol is checked statically. If in the ISP example the call `archive(CheapPrinter(), "x")` is uncommented, the `mypy` 2.4 static checker reports:
```text
isp_check.py:33: error: Argument 1 to "archive" has incompatible type "CheapPrinter"; expected "Scanner"  [arg-type]
Found 1 error in 1 file (checked 1 source file)
```

At run time Python will not notice such an error until the object is actually used: so for Protocol static analysis in CI matters ([link to tests](../../../python/overview.en.md)).

## DIP in practice

- **Where to assemble dependencies.** In one place at application start (the composition root): `new` is called there, the rest of the code receives ready objects.
- **Who owns the interface.** The abstraction lies next to the one who **uses** it (`IMessageSender` in the orders module), not next to the implementation; otherwise the dependency is not inverted, only hidden.
- **A DI container** is a convenience, not a principle. Constructor injection works without it (as in the examples above). In C# a container is built in ([Dependency injection](../../../csharp/modules/13-di-config-logging/basics.en.md)).
- **Doubles in tests.** A fake implementation (`FakeSender`) is simpler and more reliable than patching methods at run time.

## How the principles relate

| Link | Idea |
|---|---|
| S → O | when responsibilities are split, new behaviour is added in one place |
| O → D | "closedness" is achieved by depending on an abstraction |
| L → O | extension through subtypes is safe only if the subtypes are honest |
| I → D | a narrow interface is a convenient abstraction for injection |
| D → S | dependencies passed from outside do not make a class create them |

## When principles do harm

- **Premature abstraction.** An interface with one implementation and no reason to change adds indirection and does not improve readability.
- **Fragmentation.** Dozens of one-method micro-classes: finding where things happen is harder than in one clear class.
- **Brittle expectations.** "One actor" is defined by the business, not by class size: if requirements change together, there is no reason to separate them.
- **Principles as dogma.** The criterion is one: pain from change. No pain, no reason to complicate.

## Best practices

- Start simple, split on the fact of a second reason to change (the "rule of three", [module 02](../02-core-principles/basics.en.md)).
- Watch for symptoms: a `switch` on type, `is`/`isinstance` checks, "not supported" exceptions, `new` in business logic.
- Pin contracts (comments, types, tests for subtypes): LSP is checked by behaviour, not by the compiler.
- Assemble dependencies in one place; pass them through the constructor.
- Choose the minimal interface a client needs.

## Common mistakes

- ❌ Inheriting to "reuse code" → ✅ composition ([module 02](../02-core-principles/basics.en.md)).
- ❌ Throwing `NotImplementedError`/`NotSupportedException` in a subclass → ✅ narrow the interface (ISP) or rethink the hierarchy (LSP).
- ❌ Putting the interface next to the implementation → ✅ next to the consumer.
- ❌ Splitting a class by the number of methods → ✅ by reasons to change.
- ❌ Solving LSP with `if (x is PdfStorage)` → ✅ move the difference into the contract.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [02 · Core design principles](../02-core-principles/overview.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/overview.en.md)

## Sources

- [Liskov substitution principle (Wikipedia)](https://en.wikipedia.org/wiki/Liskov_substitution_principle)
- [Covariance and contravariance — C#](https://learn.microsoft.com/en-us/dotnet/standard/generics/covariance-and-contravariance)
- [abc — Abstract Base Classes](https://docs.python.org/3/library/abc.html)
- [Static typing with protocols — mypy](https://mypy.readthedocs.io/en/stable/protocols.html)

---
title: "Designing for testability: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Designing for testability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## What makes code untestable

A test must be fast and repeatable. Code that reads `DateTime.Now`, a random number, the network or a file gives a different result on every run. Such a dependency is **hidden**: it is not visible in the signature. A test cannot control it.

| Hidden dependency | Why it hinders | How to expose it |
|---|---|---|
| The current time | the result depends on the hour | pass a clock |
| Randomness | an unpredictable result | pass a generator |
| Network, database, files | slow, unstable | an interface or a function |
| Global state | tests affect each other | pass the dependency |

## A seam: the clock as a parameter

A **seam** is a point where behavior can be replaced without changing code. The simplest seam is a parameter. The `Greeter` class depends on the current hour in a hidden way; `TestableGreeter` receives the clock from outside, and the test sets the needed time:
```csharp
// Hidden dependency on the clock: the result depends on when the test runs
public class Greeter
{
    public string Hello() => DateTime.Now.Hour < 12 ? "good morning" : "good afternoon";
}

// A seam: the clock is passed in, so a test controls it
public class TestableGreeter(Func<DateTime> now)
{
    public string Hello() => now().Hour < 12 ? "good morning" : "good afternoon";
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new TestableGreeter(() => new DateTime(2026, 1, 1, 9, 0, 0)).Hello());
        Console.WriteLine(new TestableGreeter(() => new DateTime(2026, 1, 1, 15, 0, 0)).Hello());
    }
}
```

```python
from datetime import datetime

# Hidden dependency on the clock: the result depends on when the test runs
class Greeter:
    def hello(self): return "good morning" if datetime.now().hour < 12 else "good afternoon"

# A seam: the clock is passed in, so a test controls it
class TestableGreeter:
    def __init__(self, now): self.now = now
    def hello(self): return "good morning" if self.now().hour < 12 else "good afternoon"

print(TestableGreeter(lambda: datetime(2026, 1, 1, 9)).hello())
print(TestableGreeter(lambda: datetime(2026, 1, 1, 15)).hello())
```

```text
good morning
good afternoon
```

The same code is checked for morning and afternoon regardless of when it runs. .NET has a ready abstraction for this, `TimeProvider`; the idea is the same.

## Test doubles

A **test double** is a substitute for a dependency in a test. The main kinds:

| Kind | What it does | When |
|---|---|---|
| Stub | returns a predefined answer | you need to feed in a result |
| Spy | records calls so they can be checked | it matters what was called |
| Fake | a simplified working implementation (for example a dictionary instead of a DB) | you need a working but light analog |
| Mock | a double with predefined expectations of calls | checking the interaction protocol |

An example with a stub and a spy for sending mail:
```csharp
public interface IMailer { bool Send(string to, string text); }

public class Signup(IMailer mailer)
{
    public string Register(string email)
    {
        if (!email.Contains('@')) return "invalid";
        return mailer.Send(email, "welcome") ? "registered" : "mail failed";
    }
}

public class StubMailer(bool ok) : IMailer              // stub: returns a canned answer
{ public bool Send(string to, string text) => ok; }

public class SpyMailer : IMailer                        // spy: records the calls
{
    public List<string> Sent = new();
    public bool Send(string to, string text) { Sent.Add(to); return true; }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new Signup(new StubMailer(false)).Register("a@x.io"));
        var spy = new SpyMailer();
        Console.WriteLine(new Signup(spy).Register("b@x.io"));
        new Signup(spy).Register("oops");
        Console.WriteLine($"spy saw: {string.Join(",", spy.Sent)}");
    }
}
```

```python
class Signup:
    def __init__(self, mailer): self.mailer = mailer
    def register(self, email):
        if "@" not in email: return "invalid"
        return "registered" if self.mailer.send(email, "welcome") else "mail failed"

class StubMailer:                                   # stub: returns a canned answer
    def __init__(self, ok): self.ok = ok
    def send(self, to, text): return self.ok

class SpyMailer:                                    # spy: records the calls
    def __init__(self): self.sent = []
    def send(self, to, text): self.sent.append(to); return True

print(Signup(StubMailer(False)).register("a@x.io"))
spy = SpyMailer()
print(Signup(spy).register("b@x.io"))
Signup(spy).register("oops")
print(f"spy saw: {','.join(spy.sent)}")
```

```text
mail failed
registered
spy saw: b@x.io
```

The stub `StubMailer(false)` checks the "mail did not go out" branch. The spy sees that mail went only to a valid address: nothing was sent to `"oops"`. The test checks **behavior** (to whom it was sent), not the insides of `Signup`.

## Common beginner mistakes

- ❌ `DateTime.Now` and `random` directly in logic → ✅ pass a clock and a generator.
- ❌ A double for every dependency, even a simple one → ✅ a double where the dependency is slow or nondeterministic.
- ❌ Checking how private methods are called → ✅ checking the result and observable effects.
- ❌ Global state between tests → ✅ a fresh environment for each test.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [07 · Dependency injection](../07-dependency-injection/basics.en.md)
- In C#: [Unit testing](../../../csharp/modules/16-testing-unit/basics.en.md)

## Sources

- [TimeProvider Class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider)
- [Unit testing best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
- [TestDouble (Fowler)](https://martinfowler.com/bliki/TestDouble.html)
- [Mocks Aren't Stubs (Fowler)](https://martinfowler.com/articles/mocksArentStubs.html)

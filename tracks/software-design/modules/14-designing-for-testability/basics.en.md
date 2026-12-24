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
status: draft
updated: 2026-12-24
---

# Designing for testability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A test must be fast and repeatable. Code that reads the current time, a random number, the network or a file gives a different result on each run and its dependency is hidden in the function body. The module shows how to make such dependencies visible — through seams, parameters and interfaces — and how to replace real objects with test doubles; the through scenario on a greeting by the time of day, coupons and a payment gateway shows a stub, a spy and a simulated failure. It builds on dependency injection from [module 07](../07-dependency-injection/basics.en.md) (a parameter or a constructor as a seam) and on refactoring from [module 08](../08-code-smells-and-refactoring/basics.en.md); tests with pytest themselves are described in [testing in Python](../../../python/modules/12-testing-pytest/basics.en.md).

By the end of the module the reader can:

- find a hidden dependency that hinders a test;
- make a seam: pass a clock or a generator as a parameter;
- choose a stub, a spy or a simulated failure;
- understand when a test uses a real dependency by mistake.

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

## An analogy: a simulator instead of an airplane

A pilot is trained on a simulator: the time of day, weather and an engine failure can be set at will and nothing will crash. A real airplane is a real network and real money; a simulator is a test double. A seam is the place where the levers of a simulator are connected instead of the levers of a real airplane.

```mermaid
flowchart LR
    T[test] --> C[checkout]
    C --> G{gateway}
    G --> S[Stub: canned answer]
    G --> Y[Spy: records calls]
    G --> F[Failing: simulates error]
    G -.production.-> R[real gateway]
```

## A scenario: time, randomness and a payment gateway

`greet_hidden` reads the clock directly and `greet` accepts a function `now` with a real default value. `pick_coupon` accepts a random number generator. `StubGateway`, `SpyGateway` and `FailingGateway` replace the real `Gateway` which goes to the network. The script `testable.py` uses only the standard library (Python 3.13):

```python
import random
from datetime import datetime

# Hidden dependency: result depends on when the test runs.
def greet_hidden():
    return "morning" if datetime.now().hour < 12 else "afternoon"

# Seam: the clock is a parameter with a production default.
def greet(now=datetime.now):
    return "morning" if now().hour < 12 else "afternoon"
print("test 9h:", greet(lambda: datetime(2030, 1, 1, 9)), "| 15h:", greet(lambda: datetime(2030, 1, 1, 15)))

# Randomness behind a seam.
def pick_coupon(rng): return f"SAVE{rng.randint(10, 99)}"
print("seeded:", pick_coupon(random.Random(1)), pick_coupon(random.Random(1)))

# Test doubles for a payment gateway.
class Gateway:
    def charge(self, cents): raise RuntimeError("real network")
class StubGateway:                 # returns canned answers
    def charge(self, cents): return "ok"
class SpyGateway:                  # records calls
    def __init__(self): self.calls = []
    def charge(self, cents): self.calls.append(cents); return "ok"
class FailingGateway:              # simulates a failure
    def charge(self, cents): raise ConnectionError("down")

def checkout(gateway, cents):
    try:
        return gateway.charge(cents)
    except ConnectionError:
        return "retry later"
print("stub:", checkout(StubGateway(), 500))
spy = SpyGateway(); checkout(spy, 500); checkout(spy, 700)
print("spy:", spy.calls)
print("failure path:", checkout(FailingGateway(), 500))
try: checkout(Gateway(), 500)
except RuntimeError as e: print("real one in a test:", e)
```

```text
test 9h: morning | 15h: afternoon
seeded: SAVE27 SAVE27
stub: ok
spy: [500, 700]
failure path: retry later
real one in a test: real network
```

### Walkthrough

- The seam with a clock: the parameter `now` allows substituting any time in a test so `9` o'clock gives `morning` and `15` gives `afternoon` regardless of when the test is run. In production code the parameter is not passed and `datetime.now` is used.
- Randomness: two generators with the same seed (`random.Random(1)`) give the same coupon `SAVE27` so the result is reproducible. This is a general technique for anything nondeterministic.
- The doubles: a stub returns a canned answer (`stub: ok`), a spy remembers calls (`spy: [500, 700]`) and allows checking what exactly was sent and `FailingGateway` triggers the error path that is hard to reproduce with a real network (`failure path: retry later`).
- The last line (`real one in a test: real network`) shows the price of a mistake: if a real gateway gets into a test the test fails or, worse, goes to a real system. That is why a dependency should be passed explicitly and not created inside.

## When to use what

| Double | What it does | When to take |
|---|---|---|
| a stub | returns canned answers | the result of the dependency is needed |
| a spy | remembers calls | it is needed to check what was sent |
| a failure simulation | throws an error | checking error handling |
| a fake | a simplified working implementation, e.g. an in-memory database | behavior is needed but without infrastructure |
| a real dependency | a real system | an integration test separate from unit tests |

Comparison: ready mocking libraries (`unittest.mock`, `freezegun` for time) are convenient but hide the seam: an explicit parameter is visible to the reader and works without magic. Integration tests with a real database and network are still needed but are run separately and marked.

## Try it yourself

1. Call `greet` with hour `12`. What is returned and why is it important to check?
2. Create `random.Random(2)` instead of `Random(1)`. Will the coupon change?
3. How does a spy differ from a stub in a check of `checkout`?

<details>
<summary>Answers</summary>

1. `afternoon` is returned: the condition `hour < 12` is false on the boundary. Boundary values are the first thing to check and a seam allows setting them exactly.
2. Yes, `SAVE17` will result: another seed gives another sequence. A seed fixes the result and does not switch randomness off.
3. A stub answers but remembers nothing: the returned value is checked through it. A spy records calls and allows checking that the sum `500` went to the gateway exactly once.

</details>

## Summary

- A hidden dependency — time, randomness, network, files, global state — hinders a test.
- A seam is a parameter, a constructor or an interface through which behavior is replaced without editing code.
- A stub answers, a spy remembers and a failure simulation checks the error path.
- A test must not accidentally go to a real system.

**Next:** code is designed to be checkable; how to design the interface of a program for other programs — resources, methods and status codes — is in the module [REST architecture](../15-rest-architecture/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [07 · Dependency injection](../07-dependency-injection/basics.en.md)
- In C#: [Unit testing](../../../csharp/modules/16-testing-unit/basics.en.md)

## Sources

- [TimeProvider Class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider)
- [Unit testing best practices — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
- [TestDouble (Fowler)](https://martinfowler.com/bliki/TestDouble.html)
- [Mocks Aren't Stubs (Fowler)](https://martinfowler.com/articles/mocksArentStubs.html)

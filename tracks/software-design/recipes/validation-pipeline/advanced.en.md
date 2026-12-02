---
title: "A validation pipeline: production-ready"
lang: en
track: software-design
kind: recipe
doc: advanced
slug: validation-pipeline
part: 2
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# A validation pipeline: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md).

## A chain with stopping

Sometimes rules depend on each other: without a customer it is pointless to check the amount. Then a link may **stop** the chain. This is the classic form of the pattern: each link knows the next one:
```csharp
public record Order(string Customer, decimal Amount, string Country);

public record Failure(string Field, string Message);

// Chain of Responsibility: each link checks one thing and decides whether to pass on
public abstract class Handler
{
    private Handler? _next;
    public Handler Then(Handler next) { _next = next; return next; }

    public List<Failure> Handle(Order o)
    {
        var failures = Check(o);
        if (failures.Count > 0 && StopOnFailure) return failures;          // later links assume this one passed
        var rest = _next?.Handle(o) ?? new List<Failure>();
        return failures.Concat(rest).ToList();
    }

    protected virtual bool StopOnFailure => false;
    protected abstract List<Failure> Check(Order o);
}

public class RequiredCustomer : Handler
{
    protected override bool StopOnFailure => true;                         // no customer: other checks are meaningless
    protected override List<Failure> Check(Order o) =>
        string.IsNullOrWhiteSpace(o.Customer) ? new() { new("Customer", "is required") } : new();
}

public class PositiveAmount : Handler
{
    protected override List<Failure> Check(Order o) =>
        o.Amount > 0 ? new() : new() { new("Amount", "must be positive") };
}

public class SupportedCountry : Handler
{
    protected override List<Failure> Check(Order o) =>
        new[] { "DE", "FR" }.Contains(o.Country) ? new() : new() { new("Country", $"'{o.Country}' is not supported") };
}

public static class Demo
{
    public static void Run()
    {
        var first = new RequiredCustomer();
        first.Then(new PositiveAmount()).Then(new SupportedCountry());

        foreach (var o in new[] { new Order("", -1, "US"), new Order("Ann", -1, "US"), new Order("Ann", 10, "DE") })
        {
            var f = first.Handle(o);
            Console.WriteLine(f.Count == 0 ? "ok" : string.Join("; ", f.Select(x => $"{x.Field}: {x.Message}")));
        }
    }
}
```

```python
from dataclasses import dataclass

@dataclass
class Order:
    customer: str
    amount: float
    country: str

# Chain of Responsibility: each link checks one thing and decides whether to pass on
class Handler:
    stop_on_failure = False
    next = None

    def then(self, nxt):
        self.next = nxt
        return nxt

    def handle(self, order):
        failures = self.check(order)
        if failures and self.stop_on_failure:                      # later links assume this one passed
            return failures
        return failures + (self.next.handle(order) if self.next else [])

class RequiredCustomer(Handler):
    stop_on_failure = True                                         # no customer: other checks are meaningless
    def check(self, o): return [] if o.customer.strip() else [("Customer", "is required")]

class PositiveAmount(Handler):
    def check(self, o): return [] if o.amount > 0 else [("Amount", "must be positive")]

class SupportedCountry(Handler):
    def check(self, o): return [] if o.country in ("DE", "FR") else [("Country", f"'{o.country}' is not supported")]

first = RequiredCustomer()
first.then(PositiveAmount()).then(SupportedCountry())

for o in (Order("", -1, "US"), Order("Ann", -1, "US"), Order("Ann", 10, "DE")):
    f = first.handle(o)
    print("; ".join(f"{field}: {msg}" for field, msg in f) if f else "ok")
```

```text
Customer: is required
Amount: must be positive; Country: 'US' is not supported
ok
```

- First order: no customer, the link stopped the chain, and there are no messages about the amount and the country.
- Second: the customer exists, the other links ran and gave two issues.
- Third: all is well.

## Severity, dependencies and a generic pipeline

A working version differs in three ways. **Severity:** a warning is shown but does not block. **Dependencies:** the uniqueness check goes to the database through an interface, not directly. **A generic pipeline:** it accepts any rules for one data type:
```csharp
public record Registration(string Email, string Password);

public enum Severity { Error, Warning }

public record Issue(string Field, string Message, Severity Severity);

public interface IRule<T> { IEnumerable<Issue> Check(T value); }

// A rule with an external dependency: the uniqueness check goes through a port, so tests can fake it
public interface IUserDirectory { bool EmailTaken(string email); }

public class EmailFormat : IRule<Registration>
{
    public IEnumerable<Issue> Check(Registration r)
    {
        if (!r.Email.Contains('@')) yield return new("Email", "must contain '@'", Severity.Error);
    }
}

public class EmailUnique(IUserDirectory directory) : IRule<Registration>
{
    public IEnumerable<Issue> Check(Registration r)
    {
        if (r.Email.Contains('@') && directory.EmailTaken(r.Email)) yield return new("Email", "is already registered", Severity.Error);
    }
}

public class PasswordStrength : IRule<Registration>
{
    public IEnumerable<Issue> Check(Registration r)
    {
        if (r.Password.Length < 8) yield return new("Password", "must be at least 8 characters", Severity.Error);
        else if (!r.Password.Any(char.IsDigit)) yield return new("Password", "should contain a digit", Severity.Warning);
    }
}

public class Pipeline<T>(IEnumerable<IRule<T>> rules)
{
    public (bool Valid, List<Issue> Issues) Validate(T value)
    {
        var issues = rules.SelectMany(r => r.Check(value)).ToList();
        return (!issues.Any(i => i.Severity == Severity.Error), issues);       // warnings do not block
    }
}

public class FakeDirectory : IUserDirectory { public bool EmailTaken(string e) => e == "taken@x.io"; }

public static class Demo
{
    public static void Run()
    {
        var pipeline = new Pipeline<Registration>(new IRule<Registration>[]
            { new EmailFormat(), new EmailUnique(new FakeDirectory()), new PasswordStrength() });

        foreach (var r in new[] { new Registration("taken@x.io", "abcdefgh"), new Registration("new@x.io", "abcdefgh"), new Registration("new@x.io", "abc1defgh") })
        {
            var (valid, issues) = pipeline.Validate(r);
            Console.WriteLine($"{r.Email} / {r.Password}: valid={valid}; " + (issues.Count == 0 ? "no issues" : string.Join(", ", issues.Select(i => $"{i.Severity} {i.Field}: {i.Message}"))));
        }
    }
}
```

```python
from dataclasses import dataclass
from enum import Enum
from typing import Protocol

class Severity(Enum):
    ERROR = "error"
    WARNING = "warning"

@dataclass(frozen=True)
class Issue:
    field: str
    message: str
    severity: Severity = Severity.ERROR

@dataclass
class Registration:
    email: str
    password: str

class UserDirectory(Protocol):                                    # a port, so tests can fake it
    def email_taken(self, email: str) -> bool: ...

def email_format(r):
    if "@" not in r.email: yield Issue("Email", "must contain '@'")

def email_unique(directory: UserDirectory):                      # a rule with an external dependency
    def rule(r):
        if "@" in r.email and directory.email_taken(r.email): yield Issue("Email", "is already registered")
    return rule

def password_strength(r):
    if len(r.password) < 8: yield Issue("Password", "must be at least 8 characters")
    elif not any(c.isdigit() for c in r.password): yield Issue("Password", "should contain a digit", Severity.WARNING)

class Pipeline:
    def __init__(self, rules): self.rules = list(rules)
    def validate(self, value):
        issues = [i for rule in self.rules for i in rule(value)]
        return not any(i.severity is Severity.ERROR for i in issues), issues   # warnings do not block

class FakeDirectory:
    def email_taken(self, email): return email == "taken@x.io"

pipeline = Pipeline([email_format, email_unique(FakeDirectory()), password_strength])
for r in (Registration("taken@x.io", "abcdefgh"), Registration("new@x.io", "abcdefgh"), Registration("new@x.io", "abc1defgh")):
    valid, issues = pipeline.validate(r)
    text = ", ".join(f"{i.severity.name.capitalize()} {i.field}: {i.message}" for i in issues) or "no issues"
    print(f"{r.email} / {r.password}: valid={valid}; {text}")
```

```text
taken@x.io / abcdefgh: valid=False; Error Email: is already registered, Warning Password: should contain a digit
new@x.io / abcdefgh: valid=True; Warning Password: should contain a digit
new@x.io / abc1defgh: valid=True; no issues
```

- First registration: the email is taken — an error, so `valid=False`; the warning about a digit is also shown.
- Second: only a warning, so `valid=True`.
- The uniqueness rule uses `IUserDirectory`; the test substitutes the fake `FakeDirectory`.

## How to choose

| Criterion | A list of rules | A chain of links |
|---|---|---|
| The rules are independent | fits | excessive |
| Stopping on failure is needed | awkward | natural |
| Order matters | the list order | the order of links |
| Extension | add an element | add a link |

## Best practices

- A rule checks one thing and does not change data.
- An issue contains a field, a message and a severity.
- External checks go through an interface.
- Put expensive rules (database, network) after cheap ones.
- Test each rule separately and the pipeline as a whole.

## Common mistakes

- ❌ A rule calls the database directly → ✅ an interface and a fake in the test.
- ❌ A warning blocks the operation → ✅ only errors block.
- ❌ Rules depend on a hidden order → ✅ explicit stopping in the link.
- ❌ Duplicate messages about one error → ✅ a rule reports once.

## Related materials

- Before: [the minimal solution](basics.en.md)
- Next: [scale and edge cases](expert.en.md)
- In C#: [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)

## Sources

- [Chain of Responsibility (Refactoring.Guru)](https://refactoring.guru/design-patterns/chain-of-responsibility)
- [Iterators — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/iterators)
- [Generators — Python documentation](https://docs.python.org/3/howto/functional.html#generators)

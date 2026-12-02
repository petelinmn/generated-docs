---
title: "A validation pipeline: the minimal solution"
lang: en
track: software-design
kind: recipe
doc: basics
slug: validation-pipeline
part: 2
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# A validation pipeline: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs.

## The task

Validate a registration: the email contains `@`, the password is at least eight characters, the age is at least 18. Show the user all errors at once.

## Rules as functions

A rule is a function that returns an error message or nothing. A list of rules is the pipeline. You can collect all errors or stop at the first:
```csharp
public record SignUp(string Email, string Password, int Age);

public static class Demo
{
    // A rule is a function: it returns an error message or null
    static readonly List<Func<SignUp, string?>> Rules = new()
    {
        s => s.Email.Contains('@') ? null : "email must contain '@'",
        s => s.Password.Length >= 8 ? null : "password must be at least 8 characters",
        s => s.Age >= 18 ? null : "age must be 18 or more",
    };

    static List<string> Validate(SignUp s) =>
        Rules.Select(r => r(s)).Where(e => e is not null).Select(e => e!).ToList();      // collect all errors

    static string? FirstError(SignUp s) => Rules.Select(r => r(s)).FirstOrDefault(e => e is not null);   // fail fast

    public static void Run()
    {
        var bad = new SignUp("ann.example.com", "123", 16);
        Console.WriteLine($"all errors:  {string.Join(" | ", Validate(bad))}");
        Console.WriteLine($"first error: {FirstError(bad)}");
        Console.WriteLine($"valid input: {Validate(new SignUp("a@x.io", "longenough", 30)).Count} errors");
    }
}
```

```python
from dataclasses import dataclass

@dataclass
class SignUp:
    email: str
    password: str
    age: int

# A rule is a function: it returns an error message or None
rules = [
    lambda s: None if "@" in s.email else "email must contain '@'",
    lambda s: None if len(s.password) >= 8 else "password must be at least 8 characters",
    lambda s: None if s.age >= 18 else "age must be 18 or more",
]

def validate(s):                                                  # collect all errors
    return [e for e in (r(s) for r in rules) if e]

def first_error(s):                                               # fail fast
    return next((e for e in (r(s) for r in rules) if e), None)

bad = SignUp("ann.example.com", "123", 16)
print(f"all errors:  {' | '.join(validate(bad))}")
print(f"first error: {first_error(bad)}")
print(f"valid input: {len(validate(SignUp('a@x.io', 'longenough', 30)))} errors")
```

```text
all errors:  email must contain '@' | password must be at least 8 characters | age must be 18 or more
first error: email must contain '@'
valid input: 0 errors
```

- Invalid input gave three errors at once (`Validate`) or one (`FirstError`).
- Adding a rule means adding a function to the list; existing rules do not change ([OCP](../../modules/01-solid/basics.en.md)).
- Valid input gave zero errors.

## Common beginner mistakes

- ❌ Throwing an exception on the first error when a full list is needed → ✅ return a list of issues.
- ❌ One big rule for everything → ✅ small independent ones.
- ❌ Rules that modify data → ✅ rules only read.
- ❌ Messages without a field → ✅ an issue knows its field (see the [next level](advanced.en.md)).

## Related materials

- Next: [production-ready](advanced.en.md)
- Pattern: [06 · Chain of Responsibility](../../modules/06-behavioral-patterns-2/basics.en.md)

## Sources

- [Chain of Responsibility (Refactoring.Guru)](https://refactoring.guru/design-patterns/chain-of-responsibility)
- [Func delegates — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)
- [Defining functions — Python tutorial](https://docs.python.org/3/tutorial/controlflow.html#defining-functions)

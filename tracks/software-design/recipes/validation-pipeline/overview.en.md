---
title: "A validation pipeline with Chain of Responsibility"
lang: en
track: software-design
kind: recipe
doc: overview
slug: validation-pipeline
part: 2
levels: [1, 2, 3, 4]
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# A validation pipeline with Chain of Responsibility

🌐 [Русский](overview.ru.md) · **English**

> A recipe: checking input as a chain of independent rules — from a list of functions to a pipeline with severity, dependencies and stopping on failure.

## In short

Data validation quickly turns into a long method with nested `if`s. It is better to extract **rules**: each checks one thing and returns a list of issues. Rules are assembled into a **pipeline** (a chain) that either collects all errors or stops at the first. This is [Chain of Responsibility](../../modules/06-behavioral-patterns-2/overview.en.md): a link checks its own part and decides whether to pass on. A working solution distinguishes **errors and warnings**, puts external checks (uniqueness in a database) behind an interface and allows stopping the chain if the following rules make no sense.

## Key ideas

- **A rule is a small independent check** of one property.
- **The result is a list of issues,** not an exception: the user needs all errors at once.
- **Collect all errors or stop at the first:** the choice depends on the cost and meaning of the rules.
- **A link can stop the chain** if later rules assume its success.
- **Severity:** warnings do not block, errors do.
- **External dependencies of rules** (a database, a service) are exposed through an interface so the rule can be tested.
- **For the typical case** there are libraries ([FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)): knowing the internals helps to use them.

## Minimal example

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

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [minimal solution](basics.en.md).

## When to use and when not

| Situation | What to take |
|---|---|
| Many independent rules for one object | a rule pipeline |
| Rules depend on each other | a chain with stopping |
| Two or three simple checks | plain `if`s |
| Typical web form rules | a validation library |
| A business invariant of an entity | inside the entity, not in an outer pipeline |

- ❌ Do not replace domain invariants with outer validation: an entity must protect itself ([DDD](../../modules/11-domain-driven-design/overview.en.md)).
- ❌ Do not throw an exception on the first error if the user needs the full list.

## Material levels

| Level | What is inside |
|---|---|
| [1. The minimal solution](basics.en.md) | rule functions, collecting all errors, stopping at the first |
| [2. Production-ready](advanced.en.md) | severity, rules with dependencies, a generic pipeline |
| [3. Scale and edge cases](expert.en.md) | order and stopping, asynchronous rules, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design validation-pipeline level 5` |
| 6. Tests | not created yet — `/learn software-design validation-pipeline level 6` |

## Related materials

- Pattern: [06 · Chain of Responsibility](../../modules/06-behavioral-patterns-2/overview.en.md)
- Nearby: [11 · DDD](../../modules/11-domain-driven-design/overview.en.md), [12 · Anti-patterns](../../modules/12-anti-patterns/overview.en.md)
- Other recipes: [Undo/redo](../undo-redo/overview.en.md), [Plugin architecture](../plugin-architecture/overview.en.md)
- In C#: [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)

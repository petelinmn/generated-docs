---
title: "Business logic and races: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Business logic and races: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** a web app with a database · **Time:** ~1.5 h

## Why it matters

An online shop checks sign-in and escapes output but takes the price from the form. The attacker buys a laptop for one coin without breaking a single "technical" rule.

## Typical abuse

| What | Example | Defence |
|---|---|---|
| trusting the price | price in the request | take it from the database |
| negative values | `qty = -2` | range check |
| skipping a step | calling "ship" without payment | check the order state |
| repetition | one coupon many times | record usage |
| mass use | a bot buying up tickets | limits and rules |

## States

Describe the allowed transitions and reject the rest:

```python
NEXT = {"new": {"paid", "cancelled"}, "paid": {"shipped"}, "shipped": set(), "cancelled": set()}

def can(current, target):
    return target in NEXT.get(current, set())

print(can("new", "paid"), can("new", "shipped"), can("shipped", "paid"))
```

```text
True False False
```

## Beginner mistakes

- ❌ Computing the total in the browser and sending it → ✅ compute on the server.
- ❌ Checking only "it is a number" → ✅ the range too.
- ❌ Relying on the order of pages → ✅ check the state in every request.

## Related materials

- [Basics: input validation](../01-security-basics/basics.en.md)

## Sources

- [OWASP: Business Logic Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Business_Logic_Security_Cheat_Sheet.html)
- [MITRE: CWE-840 Business Logic Errors](https://cwe.mitre.org/data/definitions/840.html)

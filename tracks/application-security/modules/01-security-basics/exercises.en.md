---
title: "Exercises: security basics and threat modelling"
lang: en
track: application-security
kind: module
doc: exercises
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: security basics and threat modelling

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Parsing a quantity

**Task:** accept a string with a product quantity: only an integer from 1 to 100, no spaces and no signs.

**Expected result:**

```text
'3' -> True 3
'0' -> False 0
'101' -> False 0
' 5 ' -> False 0
'+5' -> False 0
'5e2' -> False 0
'١' -> False 0
'-1' -> False 0
```

<details><summary>Hint</summary>

The format with an allowing expression first, then the range.

</details>

<details><summary>Solution</summary>

```csharp
using System.Text.RegularExpressions;

foreach (var input in new[] { "3", "0", "101", " 5 ", "+5", "5e2", "١", "-1" })
    Console.WriteLine($"'{input}' -> {Quantity.TryParse(input, out var q)} {q}");

static partial class Quantity
{
    [GeneratedRegex(@"\A[0-9]{1,3}\z")]
    private static partial Regex Digits();

    public static bool TryParse(string input, out int value)
    {
        value = 0;
        if (!Digits().IsMatch(input)) return false;
        var parsed = int.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
        if (parsed is < 1 or > 100) return false;
        value = parsed;
        return true;
    }
}
```

The expression limits both the alphabet and the length, so `int.Parse` cannot overflow.

</details>

## 2. 🟡 A permission check that denies by default

**Task:** the function `can_delete(user_id, document_id, load_owner)` allows deletion only to the owner. A missing document and an unavailable store mean a refusal.

**Expected result:**

```text
True False False False
```

<details><summary>Hint</summary>

Handle `ConnectionError` and a `None` result.

</details>

<details><summary>Solution</summary>

```python
def can_delete(user_id, document_id, load_owner):
    try:
        owner = load_owner(document_id)
    except ConnectionError:
        return False  # fail closed
    return owner is not None and owner == user_id

def broken(_):
    raise ConnectionError

print(can_delete("alice", 1, lambda _: "alice"), can_delete("bob", 1, lambda _: "alice"),
      can_delete("bob", 2, lambda _: None), can_delete("alice", 1, broken))
```

The only way to `True` is a successful load and a matching owner.

</details>

## 3. 🔴 A webhook threat model

**Task:** your service receives an "order paid" notification from a payment system. Write one threat for every STRIDE letter with a mitigation.

**Expected result:**

```text
6 rows: letter, threat, mitigation
```

<details><summary>Hint</summary>

What happens if the notification is forged, changed or sent twice?

</details>

<details><summary>Solution</summary>

| STRIDE | Threat | Mitigation |
|---|---|---|
| S | a forged notification | verify the sender's signature |
| T | a changed amount | sign the body, compare the amount with the order |
| R | a dispute about receipt | a log with the event identifier |
| I | order data in logs | do not write extra fields |
| D | a flood of requests | limits, a fast response, a queue |
| E | paying for someone else's order | check that the payment belongs to the order |

Repeated delivery is covered by idempotency: an event with an already processed identifier is not executed again.

</details>

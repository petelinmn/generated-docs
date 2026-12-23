---
title: "Exercises: Event-driven architecture"
lang: en
track: microservices
kind: module
doc: exercises
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Event-driven architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 State from events

**Task:** Implement a fold over an event log for an account: events `Deposited(amount)` and `Withdrawn(amount)`. Print the balance.

**Expected result:**

balance = 70

<details><summary>Hint</summary>

Start from zero and apply events in order.

</details>

<details><summary>Solution</summary>

```python
events = [("Deposited", 100), ("Withdrawn", 30)]

def apply(balance, event):
    kind, amount = event
    return balance + amount if kind == "Deposited" else balance - amount

balance = 0
for e in events:
    balance = apply(balance, e)
print("balance =", balance)
```

```text
balance = 70
```

The balance is not stored but computed from the log.

</details>

## 2. 🟡 Optimistic locking

**Task:** Implement appending an event with an expected-version check: raise an error when the version does not match.

**Expected result:**

ok, rejected: expected version 0, actual 1

<details><summary>Hint</summary>

The version is the log length; compare it with the expected one before appending.

</details>

<details><summary>Solution</summary>

```python
log = []

def append(event, expected_version):
    if len(log) != expected_version:
        raise ValueError(f"expected version {expected_version}, actual {len(log)}")
    log.append(event)

append("OrderPlaced", 0)
print("ok", end=", ")
try:
    append("OrderPlaced", 0)          # a concurrent writer with a stale version
except ValueError as e:
    print("rejected:", e)
```

```text
ok, rejected: expected version 0, actual 1
```

The second write used a stale version and was rejected: the concurrent change is not lost.

</details>

## 3. 🔴 Choosing an approach

**Task:** For a country reference table that changes once a year and for a payment account, choose a storage approach (CRUD or event sourcing) and justify it.

<details><summary>Hint</summary>

Think about whether history and audit are needed.

</details>

<details><summary>Solution</summary>

Country reference: **plain CRUD**: no history is needed, changes are rare, the complexity of event sourcing does not pay off. Payment account: **event sourcing** is justified: a full audit of operations is needed, the ability to restore the balance at any moment and to build new reports retroactively.

</details>

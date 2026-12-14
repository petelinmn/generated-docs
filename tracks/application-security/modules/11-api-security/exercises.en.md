---
title: "Exercises: API security"
lang: en
track: application-security
kind: module
doc: exercises
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Exercises: API security

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Fields by role

**Task:** return a profile: `id` and `name` for everyone, plus `email` for an admin.

**Expected result:**

```text
{'id': 1, 'name': 'a'}
{'id': 1, 'name': 'a', 'email': 'a@b.c'}
```

<details><summary>Hint</summary>

A list of allowed fields per role.

</details>

<details><summary>Solution</summary>

```python
FIELDS = {"user": ("id", "name"), "admin": ("id", "name", "email")}
row = {"id": 1, "name": "a", "email": "a@b.c", "password_hash": "x"}

def view(data, role):
    return {k: data[k] for k in FIELDS.get(role, ())}

print(view(row, "user"))
print(view(row, "admin"))
```

An unknown role gets nothing.

</details>

## 2. 🟡 A request limit

**Task:** write a fixed window: at most 3 requests per 60 seconds per key; time is passed as a parameter.

**Expected result:**

```text
[True, True, True, False, True]
```

<details><summary>Hint</summary>

The window number is `now // 60`.

</details>

<details><summary>Solution</summary>

```python
class Limiter:
    def __init__(self, limit, window):
        self.limit, self.window, self.counts = limit, window, {}

    def allow(self, key, now):
        slot = (key, now // self.window)
        self.counts[slot] = self.counts.get(slot, 0) + 1
        return self.counts[slot] <= self.limit

l = Limiter(3, 60)
print([l.allow("a", t) for t in (0, 1, 2, 3, 60)])
```

At a window boundary twice the quota is possible; a sliding window fixes this. Real code must delete old keys.

</details>

## 3. 🟡 Query cost

**Task:** for a query tree of the form `{field: {nested}}` compute the depth and reject queries deeper than 3.

**Expected result:**

```text
2 True
4 False
```

<details><summary>Hint</summary>

Recursion: the depth is 1 plus the maximum over children.

</details>

<details><summary>Solution</summary>

```python
def depth(node):
    return max((1 + depth(child) for child in node.values()), default=0)

for query in [{"user": {"name": {}}}, {"user": {"friends": {"friends": {"name": {}}}}}]:
    print(depth(query), depth(query) <= 3)
```

Real servers count cost too: a field returning a list of 100 items is dearer than a single one.

</details>

## 4. 🔴 Webhook replay protection

**Task:** accept an event once by its identifier and only within 300 seconds.

**Expected result:**

```text
accepted
duplicate
expired
```

<details><summary>Hint</summary>

Check the time first, then the set of seen identifiers.

</details>

<details><summary>Solution</summary>

```python
seen = set()

def accept(event_id, timestamp, now):
    if abs(now - timestamp) > 300:
        return "expired"
    if event_id in seen:
        return "duplicate"
    seen.add(event_id)
    return "accepted"

print(accept("e1", 1000, 1010))
print(accept("e1", 1000, 1020))
print(accept("e2", 1000, 2000))
```

With several instances identifiers are kept in a shared database with a unique index. The signature is verified before all of this.

</details>

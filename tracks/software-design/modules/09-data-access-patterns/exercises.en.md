---
title: "Exercises: data access patterns"
lang: en
track: software-design
kind: module
doc: exercises
slug: 09-data-access-patterns
part: 2
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: data access patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 An in-memory repository

**Task:** write a `UserRepository` with methods `add(user)` and `get(id)` on a dictionary. A business function `greet(repo, id)` must accept the repository as a parameter.

**Expected result:** `greet(repo, 1)` returns `"Hello, Ann"`.

<details><summary>Hint</summary>

Keep users in a dictionary `{id: user}`.

</details>

<details><summary>Solution</summary>

```python
class UserRepository:
    def __init__(self): self._users = {}
    def add(self, user): self._users[user["id"]] = user
    def get(self, id): return self._users.get(id)

def greet(repo, id):
    return f"Hello, {repo.get(id)['name']}"

repo = UserRepository()
repo.add({"id": 1, "name": "Ann"})
print(greet(repo, 1))   # Hello, Ann
```

</details>

## 2. 🟢 A DTO without secrets

**Task:** there is an entity `Customer(id, name, card_number)`. Create a DTO for the API that does not contain the card number.

**Expected result:** the DTO's JSON contains only `id` and `name`.

<details><summary>Hint</summary>

A separate `dataclass` with two fields and a converter function.

</details>

<details><summary>Solution</summary>

```python
import json
from dataclasses import dataclass, asdict

@dataclass
class Customer:
    id: int
    name: str
    card_number: str

@dataclass
class CustomerDto:
    id: int
    name: str

def to_dto(c): return CustomerDto(c.id, c.name)

print(json.dumps(asdict(to_dto(Customer(1, "Ann", "4111...")))))   # {"id": 1, "name": "Ann"}
```

</details>

## 3. 🟡 A Unit of Work with rollback

**Task:** implement a `UnitOfWork` that accumulates `add(key, value)` operations and applies them on `commit`. If a key already exists, roll everything back.

**Expected result:** after a failed `commit` the store is unchanged.

<details><summary>Hint</summary>

Work on a copy of the dictionary and publish it only on success.

</details>

<details><summary>Solution</summary>

```python
class UnitOfWork:
    def __init__(self, store): self.store, self.ops = store, []
    def add(self, key, value): self.ops.append((key, value))
    def commit(self):
        copy = dict(self.store)
        for key, value in self.ops:
            if key in copy:
                raise ValueError(f"duplicate {key}")
            copy[key] = value
        self.store.clear(); self.store.update(copy)

store = {"a": 1}
uow = UnitOfWork(store)
uow.add("b", 2); uow.add("a", 9)
try:
    uow.commit()
except ValueError:
    pass
print(store)   # {'a': 1}
```

</details>

## 4. 🟡 A Specification with negation

**Task:** implement specifications `Adult` (age ≥ 18) and `Member`, combinable with `&` and `~`. Find adults who are not club members.

**Expected result:** for people `[("Ann", 20, True), ("Bob", 17, False), ("Cid", 30, False)]` the result is `["Cid"]`.

<details><summary>Hint</summary>

Override `__and__` and `__invert__`.

</details>

<details><summary>Solution</summary>

```python
class Spec:
    def __and__(self, other): return AndSpec(self, other)
    def __invert__(self): return NotSpec(self)

class AndSpec(Spec):
    def __init__(self, a, b): self.a, self.b = a, b
    def ok(self, p): return self.a.ok(p) and self.b.ok(p)

class NotSpec(Spec):
    def __init__(self, a): self.a = a
    def ok(self, p): return not self.a.ok(p)

class Adult(Spec):
    def ok(self, p): return p[1] >= 18

class Member(Spec):
    def ok(self, p): return p[2]

people = [("Ann", 20, True), ("Bob", 17, False), ("Cid", 30, False)]
rule = Adult() & ~Member()
print([p[0] for p in people if rule.ok(p)])   # ['Cid']
```

</details>

## 5. 🔴 Fix N+1

**Task:** a function fetches orders and for each order calls `db.customer(order.customer_id)`. Rewrite it so that there are two queries to the database.

**Expected result:** `db.orders()` is called once and `db.customers(ids)` once.

<details><summary>Hint</summary>

Collect a set of customer identifiers and load them all at once.

</details>

<details><summary>Solution</summary>

```python
def report(db):
    orders = db.orders()                                        # 1 query
    customers = db.customers({o["customer_id"] for o in orders})   # 1 query
    return [(o["id"], customers[o["customer_id"]]) for o in orders]

class Db:
    def __init__(self): self.calls = 0
    def orders(self): self.calls += 1; return [{"id": 1, "customer_id": 1}, {"id": 2, "customer_id": 1}, {"id": 3, "customer_id": 2}]
    def customers(self, ids): self.calls += 1; return {i: f"customer-{i}" for i in ids}

db = Db()
print(report(db), db.calls)   # [(1, 'customer-1'), (2, 'customer-1'), (3, 'customer-2')] 2
```

</details>

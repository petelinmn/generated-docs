---
title: "Exercises: domain-driven design"
lang: en
track: software-design
kind: module
doc: exercises
slug: 11-domain-driven-design
part: 3
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: domain-driven design

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 An "Email" value object

**Task:** implement an immutable value object `Email` that checks for `@`; two equal addresses must be equal.

**Expected result:** `Email("a@x.io") == Email("a@x.io")` is true, `Email("oops")` is an error.

<details><summary>Hint</summary>

`@dataclass(frozen=True)` and a check in `__post_init__`.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Email:
    value: str
    def __post_init__(self):
        if "@" not in self.value:
            raise ValueError(f"not an email: {self.value}")

print(Email("a@x.io") == Email("a@x.io"))   # True
try:
    Email("oops")
except ValueError as e:
    print(e)   # not an email: oops
```

</details>

## 2. 🟢 An entity with identity

**Task:** implement `Customer(id, name)` so that two objects with the same `id` are equal even if the name differs.

**Expected result:** `Customer(1, "A") == Customer(1, "B")` is true.

<details><summary>Hint</summary>

Override `__eq__` and `__hash__`.

</details>

<details><summary>Solution</summary>

```python
class Customer:
    def __init__(self, id, name): self.id, self.name = id, name
    def __eq__(self, o): return isinstance(o, Customer) and o.id == self.id
    def __hash__(self): return hash(self.id)

print(Customer(1, "A") == Customer(1, "B"), len({Customer(1, "A"), Customer(1, "B")}))   # True 1
```

</details>

## 3. 🟡 An aggregate with an invariant

**Task:** a `Cart` must not contain more than three items. Implement a method `add(item)`; the list of items is read-only from outside.

**Expected result:** the fourth addition raises an error.

<details><summary>Hint</summary>

Keep the list inside and expose a `tuple` outside.

</details>

<details><summary>Solution</summary>

```python
class Cart:
    MAX = 3
    def __init__(self): self._items = []
    @property
    def items(self): return tuple(self._items)
    def add(self, item):
        if len(self._items) >= self.MAX:
            raise ValueError("cart is full")
        self._items.append(item)

cart = Cart()
for item in "abc":
    cart.add(item)
try:
    cart.add("d")
except ValueError as e:
    print(e, cart.items)   # cart is full ('a', 'b', 'c')
```

</details>

## 4. 🟡 A domain event

**Task:** when `Account.close()` is called, the aggregate must record an `AccountClosed(id)` event, and a subscriber that receives it prints a message.

**Expected result:** one line with the account identifier.

<details><summary>Hint</summary>

The aggregate keeps a list of events; after "saving" they are passed to a dispatcher.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class AccountClosed:
    id: int

class Account:
    def __init__(self, id): self.id, self.events = id, []
    def close(self): self.events.append(AccountClosed(self.id))

def dispatch(events, handlers):
    for e in events:
        for h in handlers:
            h(e)

acc = Account(42)
acc.close()
dispatch(acc.events, [lambda e: print(f"account {e.id} closed")])   # account 42 closed
```

</details>

## 5. 🔴 Two contexts

**Task:** in the "Sales" context a customer is `{id, name, discount}`, in the "Mailing" context — `{email, subscribed}`. Write an anti-corruption layer that creates a mailing subscriber from a customer and their email.

**Expected result:** the contexts do not import each other's classes; the translation is in one place.

<details><summary>Hint</summary>

A translator function takes the customer and the email and returns a mailing object.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass

@dataclass
class SalesCustomer:        # context "Sales"
    id: int
    name: str
    discount: float

@dataclass
class Subscriber:           # context "Mailing"
    email: str
    subscribed: bool

def to_subscriber(customer: SalesCustomer, email: str) -> Subscriber:   # the anti-corruption layer
    return Subscriber(email=email, subscribed=customer.discount > 0)

print(to_subscriber(SalesCustomer(1, "Ann", 0.1), "ann@x.io"))   # Subscriber(email='ann@x.io', subscribed=True)
```

</details>

---
title: "Exercises: architectural patterns"
lang: en
track: software-design
kind: module
doc: exercises
slug: 10-architectural-patterns
part: 2
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: architectural patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 Define a port

**Task:** a scenario `register(email)` must save a user and send an email. Define two ports (protocols) and implement the scenario without knowing concrete technologies.

**Expected result:** the scenario works with any implementations of the ports.

<details><summary>Hint</summary>

The ports are `UserStore.save(email)` and `Mailer.send(email)`; the scenario takes them in the constructor.

</details>

<details><summary>Solution</summary>

```python
from typing import Protocol

class UserStore(Protocol):
    def save(self, email: str) -> None: ...

class Mailer(Protocol):
    def send(self, email: str) -> None: ...

class Register:
    def __init__(self, store: UserStore, mailer: Mailer):
        self.store, self.mailer = store, mailer
    def execute(self, email: str):
        self.store.save(email)
        self.mailer.send(email)

class Store:
    def __init__(self): self.items = []
    def save(self, email): self.items.append(email)

class Outbox:
    def __init__(self): self.sent = []
    def send(self, email): self.sent.append(email)

store, outbox = Store(), Outbox()
Register(store, outbox).execute("a@x.io")
print(store.items, outbox.sent)   # ['a@x.io'] ['a@x.io']
```

</details>

## 2. 🟢 A test adapter

**Task:** write a test that substitutes a recording adapter for the mail service and check that exactly one email was sent.

**Expected result:** `len(outbox.sent) == 1`.

<details><summary>Hint</summary>

Use the classes from the previous exercise.

</details>

<details><summary>Solution</summary>

```python
class Register:
    def __init__(self, store, mailer): self.store, self.mailer = store, mailer
    def execute(self, email):
        self.store.save(email); self.mailer.send(email)

class Store:
    def save(self, email): pass

class Outbox:
    def __init__(self): self.sent = []
    def send(self, email): self.sent.append(email)

outbox = Outbox()
Register(Store(), outbox).execute("a@x.io")
assert len(outbox.sent) == 1
print("ok")   # ok
```

</details>

## 3. 🟡 Checking the dependency rule

**Task:** there is a dictionary "module → source code". Write a function that returns the domain modules that import `infrastructure`.

**Expected result:** for two modules, one of which breaks the rule — a list of one module.

<details><summary>Hint</summary>

Parse the source with the `ast` module and look at `Import` and `ImportFrom` nodes.

</details>

<details><summary>Solution</summary>

```python
import ast

def violations(sources):
    result = []
    for name, code in sources.items():
        if not name.startswith("domain."):
            continue
        for node in ast.walk(ast.parse(code)):
            module = node.module if isinstance(node, ast.ImportFrom) else None
            names = [a.name for a in node.names] if isinstance(node, ast.Import) else []
            if (module and module.startswith("infrastructure")) or any(n.startswith("infrastructure") for n in names):
                result.append(name)
                break
    return result

sources = {"domain.order": "import infrastructure.sql\n", "domain.item": "x = 1\n", "app.main": "import infrastructure.sql\n"}
print(violations(sources))   # ['domain.order']
```

</details>

## 4. 🟡 Layers without pass-throughs

**Task:** the code is `Controller → Service → Repo`, where `Service.get(id)` simply returns `repo.get(id)`. What should be changed?

**Expected result:** a reasoned decision.

<details><summary>Hint</summary>

Does the service have any logic of its own?

</details>

<details><summary>Solution</summary>

A service without logic is a pass-through layer. Either remove it and call the repository from the controller (for a simple read), or fill the service with meaning (permission checks, rules, transactions). Do not keep a layer "just in case".

</details>

## 5. 🔴 Migrate a dependency

**Task:** a business class creates `SqlRepo()` inside itself. Show the minimal steps to make it depend on a port and how to substitute a stub in a test.

**Expected result:** the class takes a port in the constructor; the test passes a stub.

<details><summary>Hint</summary>

Define a protocol in the business layer and pass the implementation from outside.

</details>

<details><summary>Solution</summary>

```python
from typing import Protocol

class Orders(Protocol):                          # the port lives next to the business class
    def total(self) -> float: ...

class Report:
    def __init__(self, orders: Orders): self.orders = orders   # was: self.orders = SqlRepo()
    def line(self): return f"total: {self.orders.total()}"

class FakeOrders:
    def total(self): return 42.0

print(Report(FakeOrders()).line())   # total: 42.0
```

</details>

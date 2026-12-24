---
title: "Exercises: Testing microservices"
lang: en
track: microservices
kind: module
doc: exercises
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Testing microservices

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A contract on fields

**Task:** Write `verify(response, needs)` returning a list of violations: missing fields and fields of the wrong type.

**Expected result:**

[] ['missing field name']

<details><summary>Hint</summary>

Walk over the needs dict and check the field exists and isinstance.

</details>

<details><summary>Solution</summary>

```python
def verify(response, needs):
    problems = []
    for field, typ in needs.items():
        if field not in response:
            problems.append(f"missing field {field}")
        elif not isinstance(response[field], typ):
            problems.append(f"wrong type {field}")
    return problems

needs = {"id": int, "name": str}
print(verify({"id": 1, "name": "Ada", "extra": 1}, needs), verify({"id": 1, "full_name": "Ada"}, needs))
```

```text
[] ['missing field name']
```

An extra field does not violate the contract, a missing needed one does.

</details>

## 2. 🟡 A fake instead of a stub

**Task:** Implement an in-memory fake customer repository and use it in the greeting function.

**Expected result:**

Hello, Ada

<details><summary>Hint</summary>

Keep the customers in a dict and implement a `get` method.

</details>

<details><summary>Solution</summary>

```python
class FakeCustomers:
    def __init__(self):
        self._data = {}
    def add(self, cid, name):
        self._data[cid] = {"id": cid, "name": name}
    def get(self, cid):
        return self._data[cid]

def greeting(customers, cid):
    return "Hello, " + customers.get(cid)["name"]

repo = FakeCustomers()
repo.add(1, "Ada")
print(greeting(repo, 1))
```

```text
Hello, Ada
```

The fake works as a real simplified implementation rather than returning a hard-coded value.

</details>

## 3. 🔴 A testing strategy

**Task:** A team releases 12 services independently and checks everything with end-to-end tests on a shared environment: 40 minutes, unstable. Propose a plan.

<details><summary>Hint</summary>

Pyramid, contracts, safe release.

</details>

<details><summary>Solution</summary>

Shift the weight into the pyramid: unit and component tests on every service. At the seams introduce consumer-driven contract tests with provider verification in its build and a "can I deploy" check. Keep a few end-to-end tests for the main scenarios, creating data inside the test. Add synthetic checks and a canary release with fast rollback ([12 · Deployment and releases](../12-deployment/overview.en.md)) and monitoring ([09 · Observability](../09-observability/overview.en.md)).

</details>

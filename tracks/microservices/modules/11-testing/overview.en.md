---
title: "Testing microservices"
lang: en
track: microservices
kind: module
doc: overview
slug: 11-testing
part: 2
levels: [1, 2, 3, 4]
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Testing microservices

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In microservices the main risk is not a bug inside a service but incompatibility at the seams. The test pyramid remains the foundation: many fast unit tests, fewer integration tests, a few end-to-end ones. For boundaries between services, contract tests are added: the consumer records what it needs from the provider, and the provider is verified against that contract without running the whole system.

## Key ideas

- The test pyramid: many unit tests, fewer integration, very few end-to-end.
- A test with a hand-written stub ages: the provider changed, while the stub keeps "passing".
- A contract test records the consumer's expectations and verifies the provider separately.
- A component test runs one service entirely with its neighbours stubbed.
- End-to-end tests are slow and brittle: keep few, only for the main scenarios.
- Testing in production (canary releases, synthetic checks) complements pre-release testing.
- Changing a provider is safe if the consumers' contracts pass.

## Minimal example

```python
# Why mocks drift: a hand-written fake keeps passing after the real provider changes.
class RealCustomers:                      # provider v2: field renamed to full_name
    def get(self, cid):
        return {"id": cid, "full_name": "Ada Lovelace"}

class FakeCustomers:                      # consumer's stale assumption
    def get(self, cid):
        return {"id": cid, "name": "Ada Lovelace"}

def greeting(customers, cid):
    return "Hello, " + customers.get(cid)["name"]

print("with fake:", greeting(FakeCustomers(), 1))
try:
    print("with real:", greeting(RealCustomers(), 1))
except KeyError as e:
    print("with real: KeyError", e)
```

Output:

```text
with fake: Hello, Ada Lovelace
with real: KeyError 'name'
```

## When to use and when not

- ✅ Services deploy independently: contract tests at the seams are needed.
- ✅ Fast feedback is needed: unit and component tests.
- ❌ Do not replace everything with end-to-end tests: slow and unstable.
- ❌ Do not rely on stubs that are not verified against the real provider.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | pyramid, stub drift, a contract test on models |
| [2. Advanced](advanced.en.md) | component tests, kinds of contracts, test doubles, tests in production |
| [3. Expert](expert.en.md) | end-to-end brittleness, data, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: security](../10-security/overview.en.md)
- Next module: [12 · Deployment and releases](../12-deployment/overview.en.md)
- [Software design: testing](../../../software-design/overview.en.md)
- [Observability](../09-observability/overview.en.md)
- [Track glossary](../../glossary.en.md)

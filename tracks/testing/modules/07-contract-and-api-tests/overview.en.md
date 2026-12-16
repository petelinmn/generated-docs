---
title: "Contract and API tests"
lang: en
track: testing
kind: module
doc: overview
slug: 07-contract-and-api-tests
part: 2
levels: [1, 2, 3, 4]
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
versions: "Python 3.15, FastAPI 0.168, jsonschema 4.26"
status: draft
updated: 2026-12-16
---

# Contract and API tests

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Two services can pass their own tests and break together. A **contract** describes what the consumer expects from the provider. The provider checks the contract in its CI and learns about a breakage before the release.

## Key ideas

- Check the seam without the whole system
- A contract holds only what is used
- Adding is safe, removing is dangerous
- The provider verifies in CI
- A schema is a shared source

## Minimal example

```python
from fastapi.testclient import TestClient
from jsonschema import validate

from contract import ORDER_V1
from provider import app


def test_provider_keeps_the_consumer_contract():
    response = TestClient(app).get("/orders/7")
    assert response.status_code == 200
    validate(response.json(), ORDER_V1)  # extra fields such as "note" are allowed
```

```text
.                                                                        [100%]
1 passed in 1.05s
```

## When you need this

- **Needed:** several services and teams, independent releases.
- **Excessive:** one service with a client released together.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a contract and provider verification |
| [2. Advanced](advanced.en.md) | Pact, OpenAPI, comparing versions |
| [3. Expert](expert.en.md) | compatibility rules |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: property-based testing](../08-property-based-testing/overview.en.md)
- [gRPC and Protobuf](../../../grpc-and-protobuf/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Schema validation and evolution](../../../mongodb/modules/10-schema-validation/overview.en.md)

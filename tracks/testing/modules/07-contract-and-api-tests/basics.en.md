---
title: "Contract and API tests: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
versions: "Python 3.15, FastAPI 0.168, jsonschema 4.26"
status: draft
updated: 2026-12-16
---

# Contract and API tests: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Integration tests](../06-integration-tests/overview.en.md) · **Time:** ~2 h

The module is about checking service compatibility without running the whole system. The output is copied from a run: Python 3.15. Pact and Schemathesis were not run.

## A provider and a contract

`provider.py`:

```python
from fastapi import FastAPI

app = FastAPI()


@app.get("/orders/{order_id}")
def get_order(order_id: int):
    return {"id": order_id, "status": "paid", "total": 30, "note": "gift"}
```

`contract.py` — only the fields the consumer really reads:

```python
# What the consumer really uses; agreed between the two teams
ORDER_V1 = {
    "type": "object",
    "required": ["id", "status", "total"],
    "properties": {
        "id": {"type": "integer"},
        "status": {"enum": ["new", "paid", "cancelled"]},
        "total": {"type": "integer"},
    },
}
```

## Verification on the provider side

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

The extra `note` field does no harm: adding fields is a compatible change.

## A breakage

```python
from jsonschema import validate

from contract import ORDER_V1


def test_renamed_field_breaks_the_consumer():
    new_response = {"id": 7, "state": "paid", "total": 30}  # "status" was renamed
    validate(new_response, ORDER_V1)
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
___________________ test_renamed_field_breaks_the_consumer ____________________
test_broken_contract.py:8: in test_renamed_field_breaks_the_consumer
    validate(new_response, ORDER_V1)
..\..\venv\Lib\site-packages\jsonschema\validators.py:1332: in validate
    raise error
E   jsonschema.exceptions.ValidationError: 'status' is a required property
E
E   Failed validating 'required' in schema:
E       {'type': 'object',
E        'required': ['id', 'status', 'total'],
E        'properties': {'id': {'type': 'integer'},
E                       'status': {'enum': ['new', 'paid', 'cancelled']},
E                       'total': {'type': 'integer'}}}
E
E   On instance:
E       {'id': 7, 'state': 'paid', 'total': 30}
=========================== short test summary info ===========================
FAILED test_broken_contract.py::test_renamed_field_breaks_the_consumer - json...
1 failed in 0.66s
```

## What to remember

- Check the seam without the whole system
- A contract holds only what is used
- Adding is safe, removing is dangerous
- The provider verifies in CI
- A schema is a shared source

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Pact: How Pact works](https://docs.pact.io/getting_started/how_pact_works)
- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
- [jsonschema](https://python-jsonschema.readthedocs.io/en/stable/)
- [Schemathesis](https://schemathesis.readthedocs.io/)

---
title: "Contract and API tests: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
versions: "Python 3.15, FastAPI 0.168, jsonschema 4.26"
status: draft
updated: 2026-12-16
---

# Contract and API tests: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Consumer-driven contracts

In Pact the consumer writes a test against a mock server; the interactions produce a contract file; the provider replays those requests against itself. The **Pact Broker** stores contracts and results, and `can-i-deploy` tells whether a version may be rolled out.

```python
# Pact idea, simplified pseudo-code
(pact.upon_receiving("a paid order")
     .given("order 7 exists")
     .with_request("GET", "/orders/7")
     .will_respond_with(200)
     .with_body({"id": 7, "status": "paid"}))
```

> ⚠️ Verify: this fragment was not run; exact method names depend on the `pact-python` version.

## OpenAPI

FastAPI builds the description from the code:

```python
from provider import app

schema = app.openapi()
print(schema["openapi"])
for path, operations in schema["paths"].items():
    print(path, list(operations))
```

```text
3.1.0
/orders/{order_id} ['get']
```

Clients are generated and responses checked against the schema. Schemathesis creates requests from OpenAPI by itself.

## Comparing schema versions

```python
def breaking_changes(old: dict, new: dict) -> list[str]:
    problems = []
    for name in old["required"]:
        if name not in new["properties"]:
            problems.append(f"removed field: {name}")
        elif new["properties"][name] != old["properties"][name]:
            problems.append(f"changed type: {name}")
    return problems


old = {"required": ["id", "total"], "properties": {"id": "integer", "total": "integer"}}
new = {"properties": {"id": "string", "amount": "integer"}}
print(breaking_changes(old, new))
```

```text
['changed type: id', 'removed field: total']
```

In CI this check is done with ready tools: `oasdiff` for OpenAPI, `buf breaking` for protobuf.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Pact: How Pact works](https://docs.pact.io/getting_started/how_pact_works)
- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
- [jsonschema](https://python-jsonschema.readthedocs.io/en/stable/)
- [Schemathesis](https://schemathesis.readthedocs.io/)

---
title: "09 · Testing: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 09 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Checking the contract

A handler can be changed so that the tests pass but the clients break. Let us compare the OpenAPI schema with the one saved at the last release:

```python
from main import app

before = {"/orders": {"post": {"count", "tea"}}, "/reviews": {"get": set()}}  # saved at the last release

schema = app.openapi()
now = {}
for path, operations in schema["paths"].items():
    for method, operation in operations.items():
        body = operation.get("requestBody")
        fields = set()
        if body:
            name = body["content"]["application/json"]["schema"]["$ref"].split("/")[-1]
            fields = set(schema["components"]["schemas"][name].get("required", []))
        now.setdefault(path, {})[method] = fields

for path, operations in before.items():
    for method, required in operations.items():
        if method not in now.get(path, {}):
            print("removed:", method.upper(), path)
        elif new := now[path][method] - required:
            print("new required fields:", path, new)
```

```bash
python contract.py
```

```text
removed: GET /reviews
```

The script found a removed address. It would show a new required field in the same way. For a full check there is a ready `oasdiff`, and `schemathesis` generates requests from the schema by itself and looks for `500` responses.

> ⚠️ Verify: `oasdiff`, `schemathesis` and `testcontainers` were not run in the module.

## What at which level

| Level | How many | Example |
|---|---|---|
| functions and rules | many | computing a discount |
| an API with replacements | a medium number | statuses, rights, schemas |
| an API with a real database | fewer | queries, constraints |
| a running system | a few | a login and an order after a release |

## Gotchas

- `dependency_overrides` takes the **function object itself**. If a module is imported under two names, the replacement does not work.
- A replacement does not call the dependencies of the real function: the checks inside them disappear too.
- FastAPI parses the parameters of a replacement function as request parameters: `lambda x: ...` demands `?x=`. So values are passed with a closure without arguments.
- Settings read at import are too late to replace: read them through a dependency.
- Background tasks run before `TestClient` returns the response: the test does not show that a client does not wait for them.
- A SQLAlchemy session shared by the test and the handler returns objects from memory: call `expire_all()` before checking.
- Cookies are kept in the client between requests: another user needs a new client.

## Interview questions

<details>
<summary>Is a server needed to test FastAPI?</summary>


No, `TestClient` calls the ASGI application directly.


</details>

<details>
<summary>How to replace the database?</summary>


`dependency_overrides[get_session]` with a test session.


</details>

<details>
<summary>Why `with` for `TestClient`?</summary>


To run `lifespan`.


</details>

<details>
<summary>How to isolate tests with `commit`?</summary>


An outer transaction and savepoints, a rollback at the end.


</details>

<details>
<summary>When is `AsyncClient` needed?</summary>


When the test and the application share asynchronous resources.


</details>

<details>
<summary>How to check code calling someone else's API?</summary>


A fake transport plus a test of a failure and a timeout.


</details>

<details>
<summary>Why is SQLite instead of PostgreSQL dangerous?</summary>


Other types, locks and dialect: the test is green, production is not.


</details>

<details>
<summary>What to check in a refusal?</summary>


The status, the body and the absence of changes.


</details>

<details>
<summary>How to catch an incompatible API change?</summary>


Compare the OpenAPI schema with the previous one in CI.


</details>

<details>
<summary>Is it worth checking that Pydantic rejects a string instead of a number?</summary>


No, that is someone else's work; your own rules and borders are checked.


</details>

## Code review checklist

- Replacements are removed after a test.
- There are tests of rights and of others' objects.
- External services are checked in failure too.
- Tests do not depend on the order.
- A schema change is noticed in CI.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [The database](../07-database/overview.en.md)
- [Advanced testing in Python](../../../python/modules/13-testing-advanced/overview.en.md)
- [Testing in Django](../../../django/modules/08-testing/overview.en.md)

## Sources

- [FastAPI: testing events](https://fastapi.tiangolo.com/advanced/testing-events/)
- [Starlette: test client](https://www.starlette.io/testclient/)

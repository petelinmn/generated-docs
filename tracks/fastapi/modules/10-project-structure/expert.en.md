---
title: "10 · Application structure: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Application structure: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## `include_router` and `mount`

`mount` connects a **separate** application. Let us check whether the protection of the main one acts on it:

```python
from fastapi import Depends, FastAPI, HTTPException
from fastapi.testclient import TestClient


def closed():
    raise HTTPException(401, "log in")


app = FastAPI(dependencies=[Depends(closed)])
partners = FastAPI(title="For partners")


@app.get("/orders")
def orders(): ...


@partners.get("/stock")
def stock():
    return {"Sencha": 5}


app.mount("/partners", partners)
client = TestClient(app)
print("main:", client.get("/orders").status_code)
print("mounted:", client.get("/partners/stock").status_code, client.get("/partners/stock").json())
print("in the main schema:", list(app.openapi()["paths"]))
print("own schema:", list(client.get("/partners/openapi.json").json()["paths"]))
```

```text
main: 401
mounted: 200 {'Sencha': 5}
in the main schema: ['/orders']
own schema: ['/stock']
```

The dependencies of the main application do **not act** on the mounted one: the address stayed open. The mounted one has its own schema, its own error handlers, and its `lifespan` is not run. The middleware of the main application works: it is outside.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources of settings

In descending order of importance: constructor arguments, environment variables, `.env`, a folder of secrets (`secrets_dir`), default values. Nested settings are read through a delimiter: `env_nested_delimiter="__"` turns `DB__HOST` into `settings.db.host`. A list is passed in JSON: `SHOP_HOSTS='["a","b"]'`.

## Order and borders

- Routes are matched in the order of connecting: `/teas/new` must stand before `/teas/{id}`.
- A circular import between features means a wrong border: the shared part is moved out, or they are linked with events.
- `import-linter` automates checking the directions of imports.

## Gotchas

- `lru_cache` on `get_settings` hinders tests: `get_settings.cache_clear()` or `dependency_overrides`.
- `.env` is looked for in the **current** folder and not next to the code.
- `lifespan` runs in every worker process: migrations and a schedule must not be started there.
- `@app.on_event` is deprecated and is not called if `lifespan` is given.
- Equal function names in different routers give different `operationId`s, but in generated clients the names are long: set `generate_unique_id_function`.
- `redirect_slashes` redirects `/orders/` to `/orders` with a `307`: behind a proxy without the needed headers the address may turn out to be `http`.

## Interview questions

<details>
<summary>Why `create_app`?</summary>


Separate instances for tests and settings, nothing happens at import.


</details>

<details>
<summary>How does `APIRouter` differ from `mount`?</summary>


The former is a part of the same application, the latter an independent ASGI application.


</details>

<details>
<summary>Where to open a connection pool?</summary>


In `lifespan`.


</details>

<details>
<summary>Why do rules not raise `HTTPException`?</summary>


They are also called from tasks and commands where there is no HTTP.


</details>

<details>
<summary>By layers or by features?</summary>


By features with growth: the changes of one topic lie together.


</details>

<details>
<summary>How to keep secrets?</summary>


In the environment or a secret store, in code as `SecretStr`.


</details>

<details>
<summary>When is a new API version needed?</summary>


With an incompatible change.


</details>

<details>
<summary>What does not belong in `lifespan`?</summary>


What must run once for the whole system.


</details>

<details>
<summary>Is a dependency injection container needed?</summary>


Usually `Depends` is enough; a container is useful when the same objects are needed outside HTTP.


</details>

<details>
<summary>When to divide into services?</summary>


When different releases, load or teams are needed and the borders are already clear.


</details>

## Code review checklist

- Rules do not import FastAPI.
- New settings have a type and a check.
- Resources are closed in `lifespan`.
- Protection stands on a group of addresses, `mount` has its own.
- There are no layers without decisions.

## Sources

- [FastAPI: sub applications](https://fastapi.tiangolo.com/advanced/sub-applications/)
- [Starlette: lifespan](https://www.starlette.io/lifespan/)

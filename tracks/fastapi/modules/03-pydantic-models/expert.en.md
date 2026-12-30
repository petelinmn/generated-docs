---
title: "03 · Models and responses: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 03-pydantic-models
part: 1
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Models and responses: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The response pipeline

```mermaid
flowchart LR
  R["return value"] --> C{"Response?"}
  C -->|yes| O["sent as is"]
  C -->|no| V["validate against response model"] --> S["serialize to JSON"] --> O
```

## Gotcha: a Response bypasses the model

```python
from fastapi import FastAPI
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class UserOut(BaseModel):
    email: str


RECORD = {"email": "ann@example.com", "password_hash": "x1"}


@app.get("/filtered", response_model=UserOut)
def filtered():
    return RECORD


@app.get("/direct", response_model=UserOut)
def direct():
    return JSONResponse(RECORD)  # a Response object is returned as is


client = TestClient(app)
print(client.get("/filtered").json())
print(client.get("/direct").json())
```

```text
{'email': 'ann@example.com'}
{'email': 'ann@example.com', 'password_hash': 'x1'}
```

The secret leaked in the second case: a response object is neither validated nor filtered. The same holds for `RedirectResponse`, `StreamingResponse`, `FileResponse`.

## Subclasses and computed fields

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel, computed_field

app = FastAPI()


class UserOut(BaseModel):
    email: str

    @computed_field
    @property
    def domain(self) -> str:
        return self.email.split("@")[1]


class UserInDB(UserOut):
    password_hash: str


@app.get("/user")
def user() -> UserOut:
    return UserInDB(email="ann@example.com", password_hash="x1")


print(TestClient(app).get("/user").json())
```

```text
{'email': 'ann@example.com', 'domain': 'example.com'}
```

The subclass field was filtered out: the declared type is serialized. A `computed_field` gets into the response and the schema.

## ORM objects and aliases

```python
from dataclasses import dataclass

from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel, ConfigDict, Field

app = FastAPI()


@dataclass
class Row:  # stands for an ORM object
    id: int
    title: str
    secret: str


class ProductOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id: int
    name: str = Field(validation_alias="title", serialization_alias="productName")


@app.get("/product", response_model=ProductOut)
def product():
    return Row(1, "Sencha", "s3cr3t")


print(TestClient(app).get("/product").json())
```

```text
{'id': 1, 'productName': 'Sencha'}
```

- `from_attributes=True` reads object attributes, not dictionary keys.
- `validation_alias` is where to read from, `serialization_alias` what to call it on the way out.
- The `secret` attribute was not carried over.

If an ORM object attribute is a lazy relation, serialization runs a query; in an asynchronous session that is an error (the SQLAlchemy track in the [roadmap](../../../sqlalchemy/overview.en.md)).

## Reference: response parameters

| Decorator parameter | Effect |
|---|---|
| `response_model` | response model; `None` disables inference from the annotation |
| `response_model_include`, `response_model_exclude` | selected fields |
| `response_model_exclude_unset` | explicitly set only |
| `response_model_exclude_defaults`, `response_model_exclude_none` | drop defaults or `null` |
| `response_model_by_alias` | names by alias, yes by default |
| `status_code` | success status |
| `response_class` | response class |
| `responses` | extra statuses in the schema |

`include` and `exclude` do not change the OpenAPI schema: a separate model is more reliable.

## Interview questions

<details>
<summary>Why separate input and output models?</summary>


So that a client cannot set service fields and cannot see secret ones.


</details>

<details>
<summary>What happens if the response does not match the model?</summary>


`ResponseValidationError`, 500 for the client.


</details>

<details>
<summary>Return annotation or `response_model`?</summary>


The annotation is simpler and checked by static analysis; `response_model` is needed when another type is returned.


</details>

<details>
<summary>Does the model filter a returned `JSONResponse`?</summary>


No.


</details>

<details>
<summary>How to tell an omitted field from `null`?</summary>


`model_dump(exclude_unset=True)` or `model_fields_set`.


</details>

<details>
<summary>`PUT` or `PATCH`?</summary>


`PUT` replaces the whole representation and is idempotent, `PATCH` changes a part.


</details>

<details>
<summary>401 or 403?</summary>


401 means no valid credentials, 403 means they exist but rights are insufficient.


</details>

<details>
<summary>How to return 201 only on creation?</summary>


A `response: Response` parameter and an assignment to `response.status_code`.


</details>

<details>
<summary>How to add a computed field to a response?</summary>


`computed_field`.


</details>

<details>
<summary>What does `from_attributes` do?</summary>


It allows building a model from object attributes.


</details>

## Code review checklist

- The handler has an output model.
- A directly returned `Response` holds no extra data.
- Status codes reflect the outcome.
- No internal details in `detail`.
- `PATCH` uses `exclude_unset`.

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [02 · Parameters and request bodies](../02-parameters-and-bodies/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Return Type and response_model](https://fastapi.tiangolo.com/tutorial/response-model/)
- [Response - Change Status Code](https://fastapi.tiangolo.com/advanced/response-change-status-code/)
- [Pydantic: serialization](https://docs.pydantic.dev/latest/concepts/serialization/)

---
title: "Exercises: 10 · Application structure"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Application structure

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A catalogue

**Task:** add a router `/api/teas` with a list of the stock without changing the `routes.py` of orders.

<details>
<summary>Solution</summary>


```python
# shop/catalog.py
router = APIRouter(prefix="/teas", tags=["catalog"])


@router.get("")
def stock(shop: Annotated[Shop, Depends(get_shop)]) -> dict[str, int]:
    return shop.stock
```

Add `app.include_router(catalog.router, prefix="/api")` to `create_app`. Move the shared dependency `get_shop` to `shop/deps.py`: the catalogue must not depend on orders.


</details>

## 2. Database settings

**Task:** read `SHOP_DB__HOST` and `SHOP_DB__PORT` into `settings.db`.

<details>
<summary>Hint</summary>


`env_nested_delimiter`.


</details>

<details>
<summary>Solution</summary>


```python
class Database(BaseModel):
    host: str = "127.0.0.1"
    port: int = Field(default=5432, ge=1, le=65535)


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="SHOP_", env_nested_delimiter="__")
    db: Database = Database()
```


</details>

## 3. The same rules from the command line

**Task:** a seller writes goods off with the command `python -m shop.cli Sencha 2`. What of the project is useful without changes?

<details>
<summary>Solution</summary>


`service.py` and `config.py`: they do not know about HTTP. The command catches `OutOfStock` and prints a message. If the rules raised `HTTPException`, FastAPI would have to be dragged into the command.


</details>

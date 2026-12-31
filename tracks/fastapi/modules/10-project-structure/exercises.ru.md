---
title: "Упражнения: 10 · Структура приложения"
lang: ru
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

# Упражнения: 10 · Структура приложения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Каталог

**Задача:** добавьте маршрутизатор `/api/teas` со списком остатков, не меняя `routes.py` заказов.

<details>
<summary>Решение</summary>


```python
# shop/catalog.py
router = APIRouter(prefix="/teas", tags=["catalog"])


@router.get("")
def stock(shop: Annotated[Shop, Depends(get_shop)]) -> dict[str, int]:
    return shop.stock
```

В `create_app` добавьте `app.include_router(catalog.router, prefix="/api")`. Общую зависимость `get_shop` перенесите в `shop/deps.py`: каталог не должен зависеть от заказов.


</details>

## 2. Настройки базы

**Задача:** прочитайте `SHOP_DB__HOST` и `SHOP_DB__PORT` в `settings.db`.

<details>
<summary>Подсказка</summary>


`env_nested_delimiter`.


</details>

<details>
<summary>Решение</summary>


```python
class Database(BaseModel):
    host: str = "127.0.0.1"
    port: int = Field(default=5432, ge=1, le=65535)


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="SHOP_", env_nested_delimiter="__")
    db: Database = Database()
```


</details>

## 3. Те же правила из командной строки

**Задача:** продавец списывает товар командой `python -m shop.cli Sencha 2`. Что из проекта пригодится без изменений?

<details>
<summary>Решение</summary>


`service.py` и `config.py`: они не знают об HTTP. Команда ловит `OutOfStock` и печатает сообщение. Если бы правила бросали `HTTPException`, пришлось бы тянуть FastAPI в команду.


</details>

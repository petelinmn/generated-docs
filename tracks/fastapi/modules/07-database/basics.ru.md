---
title: "07 · База данных: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 07-database
part: 2
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · База данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [зависимости](../04-dependencies/basics.ru.md), [сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Каталог «Лавки чая» до сих пор жил в списке Python и исчезал при перезапуске. К концу модуля читатель умеет:

- выдавать каждому запросу свою сессию базы;
- разделять модель таблицы и схему ответа;
- превращать ошибки базы в понятные ответы.

## Модель: рабочий стол архивариуса

**Движок** (engine) — архив с несколькими окнами: он один и держит открытые соединения. **Сессия** (session) — рабочий стол у окна. Посетитель раскладывает бумаги, вносит правки и говорит «сохранить» (`commit`). Когда он уходит, стол очищают, а несохранённое выбрасывают. Два посетителя за одним столом перепутали бы бумаги, поэтому у каждого запроса свой.

```mermaid
sequenceDiagram
  participant C as client
  participant F as FastAPI
  participant D as get_session
  participant B as database
  C->>F: POST /teas
  F->>D: open a session
  F->>B: INSERT, COMMIT
  F-->>C: 201
  F->>D: close the session
```

## Подготовка

```bash
python -m pip install fastapi httpx sqlalchemy
```

## Таблицы и сессия

Файл `db.py`:

```python
from collections.abc import Iterator
from typing import Annotated

from fastapi import Depends
from sqlalchemy import ForeignKey, String, create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship, sessionmaker

engine = create_engine("sqlite:///shop.db")  # one per application
SessionLocal = sessionmaker(engine)


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "teas"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(String(50), unique=True)
    price: Mapped[int]
    cost: Mapped[int] = mapped_column(default=0)  # the purchase price, a secret
    reviews: Mapped[list["Review"]] = relationship(order_by="Review.id")


class Review(Base):
    __tablename__ = "reviews"
    id: Mapped[int] = mapped_column(primary_key=True)
    tea_id: Mapped[int] = mapped_column(ForeignKey("teas.id"))
    stars: Mapped[int]


def get_session() -> Iterator[Session]:
    with SessionLocal() as session:  # closes and rolls back what was not committed
        yield session


Db = Annotated[Session, Depends(get_session)]
```

Зависимость с `yield` открывает сессию до обработчика и закрывает после. `with` откатывает всё, что не зафиксировано, даже при исключении.

## Обработчики

Файл `main.py`:

```python
from contextlib import asynccontextmanager

from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, ConfigDict, Field
from sqlalchemy import select
from sqlalchemy.exc import IntegrityError

from db import Base, Db, Tea, engine


@asynccontextmanager
async def lifespan(app):
    Base.metadata.create_all(engine)  # in a project: Alembic migrations
    yield
    engine.dispose()


app = FastAPI(lifespan=lifespan)


class TeaIn(BaseModel):
    name: str = Field(max_length=50)
    price: int = Field(gt=0)


class TeaOut(TeaIn):
    model_config = ConfigDict(from_attributes=True)
    id: int


@app.post("/teas", status_code=201)
def create_tea(data: TeaIn, db: Db) -> TeaOut:
    tea = Tea(**data.model_dump(), cost=data.price // 2)
    db.add(tea)
    try:
        db.commit()
    except IntegrityError:
        db.rollback()
        raise HTTPException(409, "this name is already taken")
    return tea


@app.get("/teas")
def list_teas(db: Db, max_price: int = 10_000, offset: int = 0, limit: int = 20) -> list[TeaOut]:
    query = select(Tea).where(Tea.price <= max_price).order_by(Tea.id).offset(offset).limit(limit)
    return db.scalars(query).all()


@app.get("/teas/{tea_id}")
def get_tea(tea_id: int, db: Db) -> TeaOut:
    tea = db.get(Tea, tea_id)
    if tea is None:
        raise HTTPException(404, "no such tea")
    return tea
```

Файл `calls.py`:

```python
from fastapi.testclient import TestClient

from main import app

with TestClient(app) as client:  # "with" runs lifespan
    for name, price in (("Sencha", 450), ("Assam", 390), ("Sencha", 500)):
        response = client.post("/teas", json={"name": name, "price": price})
        print(response.status_code, response.json())
    print(client.get("/teas", params={"max_price": 400}).json())
    print(client.get("/teas/7").status_code)
```

```bash
python calls.py
```

```text
201 {'name': 'Sencha', 'price': 450, 'id': 1}
201 {'name': 'Assam', 'price': 390, 'id': 2}
409 {'detail': 'this name is already taken'}
[{'name': 'Assam', 'price': 390, 'id': 2}]
404
```

Разбор:

- Два класса на одну сущность — не повтор. `Tea` описывает таблицу, `TeaOut` — ответ. Закупочная цена `cost` в ответ **не попала**: её нет в схеме.
- `from_attributes=True` разрешает схеме читать поля объекта, а не только словаря.
- После `commit` база выдала `id`, и он вернулся клиенту.
- Повтор имени поймала **база**, а не предварительная проверка: между проверкой и записью успел бы вклиниться другой запрос. Ответ — `409 Conflict`.
- Обработчики объявлены через `def`: синхронная сессия блокирует поток, и FastAPI выполняет их в [пуле потоков](../06-async-and-concurrency/basics.ru.md).

## Когда использовать

| Критерий | SQLAlchemy | SQLModel | Django ORM |
|---|---|---|---|
| модель и схема | раздельно | общий предок | сериализатор |
| сложные запросы | да | через SQLAlchemy | частично |
| связь с FastAPI | через зависимость | через зависимость | не предназначен |

## Попробуйте сами

<details>
<summary>Уберите `db.commit()`. Что вернёт `POST` и что потом покажет `GET`?</summary>


Ответ упадёт с `500`: `id` ещё пуст, и схема ответа не сойдётся. В базе ничего не появится.


</details>

<details>
<summary>Добавьте `cost` в `TeaOut`. Что изменится?</summary>


Закупочная цена станет видна всем: схема ответа — это решение о том, что публиковать.


</details>

## Ошибки новичка

- ❌ Одна глобальная сессия → ✅ зависимость с `yield`.
- ❌ `async def` с синхронной сессией → ✅ `def` или `AsyncSession`.
- ❌ Список без `limit` → ✅ страницы.

## Итоги

- Движок общий, сессия на запрос.
- Схема ответа защищает от утечки столбцов.
- Уникальность гарантирует база.

**Дальше:** кто имеет право менять каталог — [модуль 08](../08-security/overview.ru.md).

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md)
- [Стратегии загрузки](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [FastAPI: SQL databases](https://fastapi.tiangolo.com/tutorial/sql-databases/)
- [SQLAlchemy: session basics](https://docs.sqlalchemy.org/en/21/orm/session_basics.html)

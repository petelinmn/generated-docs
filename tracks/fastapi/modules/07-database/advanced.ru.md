---
title: "07 · База данных: продвинутая теория"
lang: ru
track: fastapi
kind: module
doc: advanced
slug: 07-database
part: 2
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · База данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Когда фиксировать

Хочется перенести `commit` в зависимость, после `yield`. Проверим, что увидит клиент, если фиксация не удалась:

```python
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient
from sqlalchemy import create_engine, text
from sqlalchemy.orm import Session
from sqlalchemy.pool import StaticPool

engine = create_engine("sqlite://", poolclass=StaticPool, connect_args={"check_same_thread": False})
with engine.begin() as connection:
    connection.execute(text("CREATE TABLE orders (id INTEGER PRIMARY KEY, total INTEGER)"))


def session_with_commit():
    with Session(engine) as session:
        yield session
        raise RuntimeError("the database refused to commit")  # stands for a failing commit()


app = FastAPI()


@app.post("/late")
def late(session: Annotated[Session, Depends(session_with_commit)]):
    return {"status": "saved"}


@app.post("/early")
def early(session: Annotated[Session, Depends(session_with_commit, scope="function")]):
    return {"status": "saved"}


client = TestClient(app, raise_server_exceptions=False)
for path in ("/late", "/early"):
    response = client.post(path)
    print(path, response.status_code, response.text)
```

```bash
python late_commit.py 2>/dev/null
```

```text
/late 200 {"status":"saved"}
/early 500 Internal Server Error
```

Код после `yield` по умолчанию выполняется, когда ответ **уже отправлен**: клиент получил «сохранено», а данных нет. Варианты:

- `commit` в обработчике или в функции, меняющей данные, — видно, где граница транзакции;
- `Depends(..., scope="function")` завершает зависимость до отправки ответа, и ошибка станет `500`.

## Скрытые запросы в ответе

Схема ответа читает связанные поля сама, поэтому N+1 возникает **после** `return`:

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel
from sqlalchemy import event, select
from sqlalchemy.orm import selectinload

from db import Base, Db, Review, SessionLocal, Tea, engine

Base.metadata.drop_all(engine)
Base.metadata.create_all(engine)
with SessionLocal.begin() as session:
    session.add_all(
        Tea(name=f"tea {n}", price=n * 100, reviews=[Review(stars=5), Review(stars=4)]) for n in range(1, 11)
    )


class ReviewOut(BaseModel):
    stars: int


class TeaWithReviews(BaseModel):
    name: str
    reviews: list[ReviewOut]


app = FastAPI()


@app.get("/slow")
def slow(db: Db) -> list[TeaWithReviews]:
    return db.scalars(select(Tea)).all()


@app.get("/fast")
def fast(db: Db) -> list[TeaWithReviews]:
    return db.scalars(select(Tea).options(selectinload(Tea.reviews))).all()


queries = []
event.listen(engine, "before_cursor_execute", lambda *args: queries.append(args[2]))
client = TestClient(app)
for path in ("/slow", "/fast"):
    queries.clear()
    body = client.get(path).json()
    print(path, len(body), "teas,", len(queries), "queries")
```

```bash
python lazy.py
```

```text
/slow 10 teas, 11 queries
/fast 10 teas, 2 queries
```

Чтобы такое не прошло незаметно, связь объявляют с `lazy="raise"`: обращение без явной загрузки даёт ошибку. Подробнее — [стратегии загрузки](../../../sqlalchemy/modules/06-loading-strategies/basics.ru.md).

## Асинхронный доступ

```python
import asyncio
from typing import Annotated

import httpx
from fastapi import Depends, FastAPI
from pydantic import BaseModel
from sqlalchemy import select
from sqlalchemy.ext.asyncio import AsyncSession, async_sessionmaker, create_async_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column

engine = create_async_engine("sqlite+aiosqlite:///async.db")
SessionLocal = async_sessionmaker(engine, expire_on_commit=False)


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "teas"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]


async def get_session():
    async with SessionLocal() as session:
        yield session


Db = Annotated[AsyncSession, Depends(get_session)]
app = FastAPI()


class TeaOut(BaseModel):
    id: int
    name: str


@app.post("/teas")
async def create(name: str, db: Db) -> TeaOut:
    tea = Tea(name=name)
    db.add(tea)
    await db.commit()
    return tea


@app.get("/teas")
async def teas(db: Db) -> list[TeaOut]:
    return (await db.scalars(select(Tea))).all()


async def main():
    async with engine.begin() as connection:
        await connection.run_sync(Base.metadata.create_all)
    async with httpx.AsyncClient(transport=httpx.ASGITransport(app), base_url="http://test") as client:
        print((await client.post("/teas", params={"name": "Sencha"})).json())
        print((await client.get("/teas")).json())
    await engine.dispose()


asyncio.run(main())
```

```bash
python async_app.py
```

```text
{'id': 1, 'name': 'Sencha'}
[{'id': 1, 'name': 'Sencha'}]
```

- `expire_on_commit=False` обязателен: иначе после фиксации поля помечаются устаревшими, и чтение `tea.id` потребует запроса там, где нельзя `await`.
- Ленивая загрузка связей не работает, нужны `selectinload` или `joinedload`.
- Одну `AsyncSession` нельзя использовать в параллельных задачах `gather`: каждой нужна своя.
- Сами запросы быстрее не станут. Выигрыш — при сотнях одновременных ожиданий.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md)
- [Стратегии загрузки](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [FastAPI: dependencies with yield](https://fastapi.tiangolo.com/tutorial/dependencies/dependencies-with-yield/)
- [SQLAlchemy: asyncio](https://docs.sqlalchemy.org/en/21/orm/extensions/asyncio.html)

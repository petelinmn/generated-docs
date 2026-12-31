---
title: "07 · База данных"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 07-database
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · База данных

🌐 **Русский** · [English](overview.en.md)

> Каждый запрос получает свою сессию SQLAlchemy из зависимости с `yield`, а таблицы и схемы ответа описываются отдельно, чтобы лишние столбцы не ушли наружу.

## Коротко

Модуль подключает к каталогу чая базу: сессия на запрос, запись с проверкой уникальности, чтение со страницами, асинхронный вариант и две ловушки — поздняя фиксация и скрытые запросы.

## Ключевые идеи

- Движок один на приложение, сессия — одна на запрос.
- Модель таблицы и схема Pydantic — разные классы.
- Фиксируют внутри обработчика, а не после ответа.
- Связанные данные загружают явно, иначе ответ порождает N+1.
- Нарушение уникальности — это `409`, а не `500`.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| обычный сервис | синхронная сессия и `def` |
| много одновременных ожиданий | `AsyncSession` и `async def` |
| пара готовых запросов | SQLAlchemy Core без ORM |
| нужна админка и всё сразу | Django |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сессия на запрос, модели таблиц и схемы, создание и чтение |
| [2. Продвинутая теория](advanced.ru.md) | момент фиксации, конфликты, N+1 в ответе, асинхронный доступ |
| [3. Экспертная теория](expert.ru.md) | пул и потоки, миграции, репозитории, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 07-database level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 07-database level 6` |

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md)
- [Стратегии загрузки](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [08 · Миграции Alembic (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
- [09 · Асинхронный доступ (SQLAlchemy)](../../../sqlalchemy/modules/09-asyncio/overview.ru.md)

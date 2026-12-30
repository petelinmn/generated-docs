---
title: "Работа с БД"
lang: ru
track: python
kind: module
doc: overview
slug: 20-databases
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-09
---

# Работа с БД

🌐 **Русский** · [English](overview.en.md)

> Работа с реляционными БД из Python: `sqlite3` и DB-API, SQLAlchemy 2.x (Core и ORM), миграции Alembic, асинхронный доступ и тесты.

## Коротко

Все драйверы БД в Python следуют **DB-API** (PEP 249): соединение, `execute` с параметрами, транзакции. Встроенный `sqlite3` — простейший пример. Для приложений обычно берут **SQLAlchemy**: Core строит SQL-выражения, ORM отображает таблицы на классы с типизированными атрибутами `Mapped[...]`, а сессия отслеживает изменения и записывает их в одной транзакции. Схему версионируют миграциями **Alembic**.

## Ключевые идеи

- Значения — только параметрами, никогда через форматирование строк.
- Транзакция: всё или ничего; `commit`/`rollback`.
- ORM 2.x: `DeclarativeBase`, `Mapped`, `mapped_column`, `select()`.
- Сессия — Unit of Work и identity map; одна на запрос.
- Ленивая загрузка связей рождает N+1 — используйте `selectinload`.
- Миграции — вместе с кодом, автогенерация — только черновик.

## Минимальный пример

```python
from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session

from models import Base, Post, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)

with Session(engine) as session:
    ann = User(email="ann@example.com", name="Ann")
    ann.posts.append(Post(title="Hello"))
    session.add_all([ann, User(email="bob@example.com")])
    session.commit()                                       # INSERTs for users and posts
    print(ann.id, ann.posts[0].author_id)

with Session(engine) as session:
    users = session.scalars(select(User).order_by(User.email)).all()
    print(users)
    bob = session.scalars(select(User).where(User.email == "bob@example.com")).one()
    bob.name = "Bob"                                       # change tracking: UPDATE on commit
    session.commit()
    print(session.get(User, 2).name)
```

```text
1 1
[User(id=1, email='ann@example.com'), User(id=2, email='bob@example.com')]
Bob
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Скрипт, локальное хранилище, тесты | `sqlite3` |
| Приложение с моделями и связями | SQLAlchemy ORM |
| Сложная аналитика, массовые операции | SQLAlchemy Core или чистый SQL |
| Асинхронный веб-сервис | SQLAlchemy asyncio + asyncpg |
| Таблицы для анализа данных | pandas/Polars (21) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | DB-API и `sqlite3`, параметры запросов, транзакции, SQLAlchemy Core и ORM: модели, сессия, запросы `select` |
| [2. Продвинутая теория](advanced.ru.md) | связи и загрузка (N+1), транзакции и сессия на запрос, миграции Alembic, асинхронный доступ, тестирование с БД |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [19 · Веб на FastAPI](../19-web-fastapi/overview.ru.md)
- Дальше: [21 · Анализ данных](../21-data-analysis/overview.ru.md)
- Связанные треки: [PostgreSQL](../../../postgresql/overview.ru.md), [MS SQL Server](../../../mssql/overview.ru.md)
- Аналоги: [C#: EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [03 · Модели и миграции (Django)](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [01 · Engine и соединения (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.ru.md)

---
title: "Работа с БД: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 20-databases
part: 3
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-04
---

# Работа с БД: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, SQLAlchemy 2.1.

## Справочник

| Конструкция `select` | Пример |
|---|---|
| фильтр | `.where(User.age > 18, User.name.ilike("a%"))` |
| `IN`, `IS NULL` | `User.id.in_([1, 2])`, `User.name.is_(None)` |
| соединение | `.join(User.posts)`, `.outerjoin(...)` |
| группировка | `.group_by(...)`, `.having(func.count() > 1)` |
| сортировка, страницы | `.order_by(User.id.desc()).limit(10).offset(20)` |
| подзапрос | `select(...).subquery()`, `.scalar_subquery()`, `exists()` |
| CTE | `.cte()` |

| Метод сессии | Назначение |
|---|---|
| `add`, `add_all`, `delete` | изменить состояние |
| `flush()` | отправить SQL, не завершая транзакцию |
| `commit()`, `rollback()` | завершить транзакцию |
| `get(Model, pk)` | по ключу, сначала из identity map |
| `execute`, `scalars`, `scalar` | выполнить запрос |
| `refresh(obj)`, `expire(obj)` | перечитать атрибуты |
| `merge(obj)` | скопировать состояние отсоединённого объекта |

| Строка подключения | Драйвер |
|---|---|
| `sqlite:///app.db`, `sqlite://` | `sqlite3` |
| `postgresql+psycopg://user:pass@host/db` | psycopg 3 |
| `postgresql+asyncpg://…` | asyncpg (async) |
| `mssql+pyodbc://…` | pyodbc |
| `mysql+pymysql://…` | PyMySQL |

## Внутреннее устройство

### Core и ORM

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, create_engine, insert, select, update

metadata = MetaData()
items = Table("items", metadata, Column("id", Integer, primary_key=True), Column("name", String), Column("qty", Integer))
engine = create_engine("sqlite://")
metadata.create_all(engine)

with engine.begin() as conn:                       # Core: SQL expressions without objects
    conn.execute(insert(items), [{"name": "pen", "qty": 3}, {"name": "cup", "qty": 0}])
    conn.execute(update(items).where(items.c.qty == 0).values(qty=10))
    print(conn.execute(select(items.c.name, items.c.qty).order_by(items.c.name)).all())
```

```text
[('cup', 10), ('pen', 3)]
```

Core — это `Table`, выражения и `Connection`; ORM надстраивается над ним. Для массовых операций и отчётов Core проще и быстрее, для бизнес-логики с объектами — ORM. Оба генерируют SQL под диалект конкретной БД:

```python
from sqlalchemy import create_engine, select
from sqlalchemy.dialects import postgresql

from models import User

stmt = select(User).where(User.email.ilike("%@x.io")).limit(10)
print(stmt.compile(dialect=postgresql.dialect()))
```

```text
SELECT users.id, users.email, users.name, users.created_at 
FROM users 
WHERE users.email ILIKE %(email_1)s::VARCHAR 
 LIMIT %(param_1)s::INTEGER
```

### Сессия изнутри

```python
from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session

from models import Base, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    s.add(User(email="ann@x.io"))
    s.commit()
    a = s.get(User, 1)
    b = s.scalars(select(User).where(User.email == "ann@x.io")).one()
    print(a is b)                                  # identity map: one object per row per session
    a.name = "Ann"
    print(s.dirty)                                 # pending change, not yet flushed
    print(s.scalar(select(User.name).where(User.id == 1)))   # autoflush before the query
```

```text
True
IdentitySet([User(id=1, email='ann@x.io')])
Ann
```

- **Identity map**: в пределах сессии одна строка = один объект.
- **Unit of Work**: изменения копятся (`new`, `dirty`, `deleted`) и записываются при `flush`, в правильном порядке с учётом внешних ключей.
- **Autoflush**: перед запросом сессия отправляет накопленные изменения, чтобы запрос их видел.
- **Пул соединений** движка (`QueuePool` по умолчанию для серверных БД): `pool_size`, `max_overflow`, `pool_pre_ping`, `pool_recycle`.

### Upsert

```python
from sqlalchemy import create_engine, select
from sqlalchemy.dialects.sqlite import insert
from sqlalchemy.orm import Session

from models import Base, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    for name in ["Ann", "Annie"]:
        stmt = insert(User).values(email="ann@x.io", name=name)
        stmt = stmt.on_conflict_do_update(index_elements=[User.email], set_={"name": stmt.excluded.name})
        s.execute(stmt)
    s.commit()
    print(s.execute(select(User.email, User.name)).all())
```

```text
[('ann@x.io', 'Annie')]
```

`INSERT … ON CONFLICT` — конструкция диалекта (`sqlalchemy.dialects.postgresql.insert`, `...sqlite.insert`); `excluded` — значения, которые пытались вставить.

## Подвохи

### expire_on_commit

```python
from sqlalchemy import create_engine
from sqlalchemy.orm import Session

from models import Base, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    user = User(email="ann@x.io")
    s.add(user)
    s.commit()                     # expire_on_commit=True: attributes are reloaded on access
try:
    print(user.email)              # the session is closed: nothing can reload it
except Exception as e:
    print(type(e).__name__)
```

```text
DetachedInstanceError
```

После `commit()` атрибуты помечаются устаревшими. Закрытая сессия перечитать их не может → `DetachedInstanceError`. Решения: `sessionmaker(expire_on_commit=False)`, чтение данных до закрытия, модель ответа, заполненная внутри сессии.

### Ещё

- **Изменение изменяемого JSON-поля на месте** (`obj.data["k"] = 1`) не отслеживается без `MutableDict`.
- **`session.query` и `Query`** — наследие 1.x; в 2.x — `select()` и `session.execute()`.
- **Неявные транзакции в `sqlite3` до 3.12** (`isolation_level`) ведут себя не так, как ожидают по PEP 249; используйте `autocommit=False`.
- **SQLite** не проверяет типы столбцов строго (без `STRICT`) и по умолчанию не проверяет внешние ключи (`PRAGMA foreign_keys = ON`).
- **Длинные транзакции** держат блокировки и соединения из пула — не делайте сетевых вызовов внутри транзакции.

## Компромиссы и альтернативы

- **ORM или SQL**: ORM ускоряет разработку CRUD и защищает от инъекций, но сложные запросы читаемее в SQL; SQLAlchemy позволяет смешивать (`text()`, Core).
- **SQLAlchemy / SQLModel / Django ORM / Tortoise / Peewee**: SQLModel объединяет модели SQLAlchemy и Pydantic; Django ORM — часть Django.
- **Синхронный или асинхронный доступ**: async полезен в асинхронном веб-сервисе с высокой конкуренцией; в скриптах и при CPU-нагрузке синхронный проще.
- **Миграции Alembic или SQL-файлы** (Flyway, sqitch): Alembic удобен вместе с моделями SQLAlchemy, SQL-миграции — для БД, общих для нескольких языков.

## Вопросы с собеседований

<details><summary>1. Как защититься от SQL-инъекций?</summary>

Всегда передавать значения параметрами (`?`, `:name`, параметры SQLAlchemy), никогда не подставлять ввод в строку SQL через f-строки или `%`.

→ [basics](basics.ru.md#параметры-и-sql-инъекции)

</details>

<details><summary>2. Что такое DB-API?</summary>

Стандарт PEP 249 для драйверов: `connect`, курсор, `execute`, `fetchall`, `commit`, `rollback`. Его реализуют `sqlite3`, psycopg, mysqlclient и другие.

→ [basics](basics.ru.md#sqlite3-и-db-api)

</details>

<details><summary>3. Чем SQLAlchemy Core отличается от ORM?</summary>

Core — построитель SQL-выражений и работа со строками результата; ORM поверх Core отображает строки на объекты классов, отслеживает изменения и связи (Unit of Work, identity map).

→ [expert](expert.ru.md#core-и-orm)

</details>

<details><summary>4. Что такое проблема N+1?</summary>

Один запрос за списком и ещё по запросу на каждый элемент при ленивой загрузке связи. Решение — жадная загрузка: `selectinload`, `joinedload`.

→ [advanced](advanced.ru.md#связи-и-проблема-n1)

</details>

<details><summary>5. Что делает сессия SQLAlchemy?</summary>

Unit of Work: копит изменения объектов и записывает их при `flush`/`commit` в одной транзакции; identity map гарантирует один объект на строку в пределах сессии.

→ [expert](expert.ru.md#сессия-изнутри)

</details>

<details><summary>6. Почему после `commit` и закрытия сессии атрибут объекта недоступен?</summary>

По умолчанию `expire_on_commit=True`: после коммита атрибуты помечаются устаревшими и перечитываются при доступе, а закрытая сессия этого сделать не может. Решения — `expire_on_commit=False` или чтение данных до закрытия.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>7. Как организовать сессию в веб-приложении?</summary>

Одна сессия на запрос через зависимость с `yield`; движок и `sessionmaker` — один на приложение.

→ [advanced](advanced.ru.md#сессия-на-запрос)

</details>

<details><summary>8. Зачем миграции?</summary>

Схема БД меняется вместе с кодом: миграции — версионированные скрипты `upgrade`/`downgrade`, которые воспроизводимо приводят любую БД к нужной версии. В Python — Alembic.

→ [advanced](advanced.ru.md#миграции-alembic)

</details>

<details><summary>9. Можно ли полагаться на автогенерацию миграций Alembic?</summary>

Как на черновик: она не видит переименований (видит удаление и создание), некоторых изменений типов и ограничений. Миграцию всегда читают и правят.

→ [advanced](advanced.ru.md#миграции-alembic)

</details>

<details><summary>10. Чем асинхронная сессия отличается в работе со связями?</summary>

Неявная ленивая загрузка — это ввод-вывод, недопустимый вне `await`: связи загружают жадно (`selectinload`) или через `awaitable_attrs`.

→ [advanced](advanced.ru.md#асинхронный-доступ)

</details>

<details><summary>11. Как изолировать тесты с БД?</summary>

Каждый тест — во внешней транзакции, которая откатывается в конце; сессия использует точки сохранения, поэтому `commit` в коде не мешает.

→ [advanced](advanced.ru.md#тестирование-с-бд)

</details>

<details><summary>12. Что такое upsert и как его сделать?</summary>

Вставка или обновление при конфликте ключа: `INSERT … ON CONFLICT DO UPDATE` (PostgreSQL, SQLite), в SQLAlchemy — `insert(...).on_conflict_do_update` из диалекта.

→ [expert](expert.ru.md#upsert)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [PostgreSQL-трек](../../../postgresql/overview.ru.md)
- [C#: EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)

## Источники

- [SQLAlchemy: SQL Expression Language (Core) tutorial](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html)
- [SQLAlchemy: State Management (identity map, expire)](https://docs.sqlalchemy.org/en/21/orm/session_state_management.html)
- [SQLAlchemy: Connection Pooling](https://docs.sqlalchemy.org/en/21/core/pooling.html)
- [SQLAlchemy: PostgreSQL INSERT…ON CONFLICT (Upsert)](https://docs.sqlalchemy.org/en/21/dialects/postgresql.html#insert-on-conflict-upsert)
- [SQLAlchemy: SQLite INSERT…ON CONFLICT (Upsert)](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#insert-on-conflict-upsert)
- [SQLAlchemy: Mutation Tracking](https://docs.sqlalchemy.org/en/21/orm/extensions/mutable.html)
- [SQLite: STRICT Tables](https://www.sqlite.org/stricttables.html)

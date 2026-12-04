---
title: "Работа с БД: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 20-databases
part: 3
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-04
---

# Работа с БД: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [11 · Файлы и ввод-вывод](../11-files-and-io/basics.ru.md). Примеры запускались на Python 3.15.2, SQLAlchemy 2.1; БД — SQLite в памяти, поэтому их можно запустить без сервера. Для PostgreSQL меняется только строка подключения.

## sqlite3 и DB-API

```python
import sqlite3

with sqlite3.connect(":memory:") as conn:          # the `with` block commits or rolls back
    conn.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT NOT NULL, age INTEGER)")
    conn.executemany("INSERT INTO users (name, age) VALUES (?, ?)", [("Ann", 31), ("Bob", 25), ("Eve", 40)])
    rows = conn.execute("SELECT name, age FROM users WHERE age > ? ORDER BY age", (30,)).fetchall()
    print(rows)
conn.close()                                       # `with` does not close the connection
```

```text
[('Ann', 31), ('Eve', 40)]
```

| Метод | Что делает |
|---|---|
| `connect(path)` | открыть соединение (`":memory:"` — БД в памяти) |
| `execute(sql, params)` | выполнить запрос, вернуть курсор |
| `executemany(sql, seq)` | выполнить для каждого набора параметров |
| `fetchone()`, `fetchall()`, итерация | читать строки |
| `commit()`, `rollback()` | завершить транзакцию |

`with conn:` фиксирует транзакцию при успехе и откатывает при исключении, но **не закрывает** соединение.

```python
import sqlite3

conn = sqlite3.connect(":memory:")
conn.row_factory = sqlite3.Row                     # rows accessible by column name
conn.execute("CREATE TABLE t (id INTEGER PRIMARY KEY, name TEXT)")
conn.execute("INSERT INTO t (name) VALUES (:name)", {"name": "Ann"})   # named parameters
row = conn.execute("SELECT * FROM t").fetchone()
print(row["name"], dict(row), row.keys())
conn.close()
```

```text
Ann {'id': 1, 'name': 'Ann'} ['id', 'name']
```

## Параметры и SQL-инъекции

```python
import sqlite3

conn = sqlite3.connect(":memory:")
conn.execute("CREATE TABLE users (name TEXT, is_admin INTEGER)")
conn.executemany("INSERT INTO users VALUES (?, ?)", [("ann", 0), ("root", 1)])

name = "x' OR '1'='1"                                         # user input
unsafe = conn.execute(f"SELECT name FROM users WHERE name = '{name}'").fetchall()
safe = conn.execute("SELECT name FROM users WHERE name = ?", (name,)).fetchall()
print("f-string:", unsafe)
print("parameter:", safe)
conn.close()
```

```text
f-string: [('ann',), ('root',)]
parameter: []
```

Подстановка ввода в строку SQL превратила условие в «всегда истинно» и вернула все строки. С параметром драйвер передаёт значение отдельно от текста запроса. Плейсхолдеры зависят от драйвера: `?` и `:name` в `sqlite3`, `%s` и `%(name)s` в psycopg.

## Транзакции

```python
import sqlite3

conn = sqlite3.connect(":memory:", autocommit=False)          # explicit transactions (3.12+)
conn.execute("CREATE TABLE accounts (name TEXT PRIMARY KEY, balance INTEGER CHECK (balance >= 0))")
conn.executemany("INSERT INTO accounts VALUES (?, ?)", [("ann", 100), ("bob", 0)])
conn.commit()


def transfer(src: str, dst: str, amount: int) -> None:
    try:
        conn.execute("UPDATE accounts SET balance = balance + ? WHERE name = ?", (amount, dst))
        conn.execute("UPDATE accounts SET balance = balance - ? WHERE name = ?", (amount, src))
        conn.commit()
    except sqlite3.IntegrityError as e:
        conn.rollback()                                      # both updates are undone
        print("rolled back:", e)


transfer("ann", "bob", 30)
transfer("ann", "bob", 500)
print(conn.execute("SELECT * FROM accounts ORDER BY name").fetchall())
conn.close()
```

```text
rolled back: CHECK constraint failed: balance >= 0
[('ann', 70), ('bob', 30)]
```

Транзакция — всё или ничего: при ошибке во втором `UPDATE` первый тоже отменён. Параметр `autocommit=False` (Python 3.12+) включает поведение по PEP 249: транзакция открыта всегда, завершается `commit()` или `rollback()`.

## SQLAlchemy ORM: модели

```python
from datetime import datetime

from sqlalchemy import ForeignKey, String, func
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class User(Base):
    __tablename__ = "users"

    id: Mapped[int] = mapped_column(primary_key=True)
    email: Mapped[str] = mapped_column(String(255), unique=True)
    name: Mapped[str | None]                                   # nullable because of `| None`
    created_at: Mapped[datetime] = mapped_column(server_default=func.now())
    posts: Mapped[list["Post"]] = relationship(back_populates="author")

    def __repr__(self) -> str:
        return f"User(id={self.id}, email={self.email!r})"


class Post(Base):
    __tablename__ = "posts"

    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str] = mapped_column(String(200))
    author_id: Mapped[int] = mapped_column(ForeignKey("users.id"))
    author: Mapped[User] = relationship(back_populates="posts")
```

- `Mapped[int]` — тип атрибута и столбца; `Mapped[str | None]` — допускает NULL.
- `mapped_column(...)` — параметры столбца: ключи, индексы, значения по умолчанию.
- `relationship()` — связь между объектами; `ForeignKey` — внешний ключ в таблице.

```python
from sqlalchemy import create_engine
from sqlalchemy.schema import CreateTable

from models import Base, User

engine = create_engine("sqlite://")                # in-memory SQLite; e.g. "postgresql+psycopg://..."
Base.metadata.create_all(engine)
print(CreateTable(User.__table__).compile(engine))
```

```text

CREATE TABLE users (
	id INTEGER NOT NULL, 
	email VARCHAR(255) NOT NULL, 
	name VARCHAR, 
	created_at DATETIME DEFAULT CURRENT_TIMESTAMP NOT NULL, 
	PRIMARY KEY (id), 
	UNIQUE (email)
)
```

## Сессия и запросы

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

- `Session` копит изменения (`add`, изменение атрибутов) и записывает их при `commit()`.
- `session.scalars(select(...))` — объекты; `.all()`, `.one()`, `.first()`.
- `session.get(Model, pk)` — по первичному ключу.

```python
from sqlalchemy import create_engine, func, select
from sqlalchemy.orm import Session

from models import Base, Post, User

engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    s.add_all([User(email="ann@x.io", posts=[Post(title="a"), Post(title="b")]),
               User(email="bob@x.io", posts=[Post(title="c")]), User(email="eve@x.io")])
    s.commit()

    stmt = (select(User.email, func.count(Post.id).label("n"))
            .outerjoin(User.posts)
            .group_by(User.id)
            .order_by(func.count(Post.id).desc()))
    print(stmt)
    print(s.execute(stmt).all())
    print(s.scalars(select(Post.title).where(Post.title.in_(["a", "c"]))).all())
    print(s.scalar(select(func.count()).select_from(User)))
```

```text
SELECT users.email, count(posts.id) AS n 
FROM users LEFT OUTER JOIN posts ON users.id = posts.author_id GROUP BY users.id ORDER BY count(posts.id) DESC
[('ann@x.io', 2), ('bob@x.io', 1), ('eve@x.io', 0)]
['a', 'c']
3
```

`select()` строит SQL из выражений Python: `where`, `join`, `group_by`, `order_by`, функции `func.*`. Печать выражения показывает итоговый SQL.

## Частые ошибки

- Подстановка значений в SQL через f-строки.
- Забыть `commit()` — изменения пропадают.
- Одно соединение `sqlite3` из нескольких потоков (по умолчанию запрещено `check_same_thread`).
- Стиль SQLAlchemy 1.x (`session.query(...)`) в новом коде — в 2.x используется `select()`.
- Создавать движок (`create_engine`) на каждый запрос: он держит пул соединений и создаётся один раз.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): связи, миграции, async, тесты
- [PostgreSQL-трек](../../../postgresql/overview.ru.md)

## Источники

- [sqlite3](https://docs.python.org/3/library/sqlite3.html)
- [sqlite3: How to use placeholders to bind values](https://docs.python.org/3/library/sqlite3.html#sqlite3-placeholders)
- [sqlite3: Transaction control](https://docs.python.org/3/library/sqlite3.html#sqlite3-transaction-control)
- [PEP 249: Python Database API Specification v2.0](https://peps.python.org/pep-0249/)
- [SQLAlchemy Unified Tutorial: Working with ORM Related Objects](https://docs.sqlalchemy.org/en/21/tutorial/orm_related_objects.html)
- [SQLAlchemy: ORM Quick Start](https://docs.sqlalchemy.org/en/21/orm/quickstart.html)
- [SQLAlchemy: Declarative Mapping with mapped_column()](https://docs.sqlalchemy.org/en/21/orm/declarative_tables.html)

---
title: "Databases: basics"
lang: en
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

# Databases: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [11 · Files and I/O](../11-files-and-io/basics.en.md). The examples were run on Python 3.15.2, SQLAlchemy 2.1; the DB is in-memory SQLite, so they run without a server. For PostgreSQL only the connection string changes.

## sqlite3 and the DB-API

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

| Method | What it does |
|---|---|
| `connect(path)` | open a connection (`":memory:"` is an in-memory DB) |
| `execute(sql, params)` | run a query, return a cursor |
| `executemany(sql, seq)` | run for each set of parameters |
| `fetchone()`, `fetchall()`, iteration | read rows |
| `commit()`, `rollback()` | finish a transaction |

`with conn:` commits the transaction on success and rolls back on an exception, but does **not close** the connection.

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

## Parameters and SQL injection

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

Putting the input into the SQL string turned the condition into "always true" and returned all rows. With a parameter the driver sends the value separately from the query text. Placeholders depend on the driver: `?` and `:name` in `sqlite3`, `%s` and `%(name)s` in psycopg.

## Transactions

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

A transaction is all or nothing: on an error in the second `UPDATE` the first one is undone too. The `autocommit=False` parameter (Python 3.12+) enables the PEP 249 behavior: a transaction is always open and ends with `commit()` or `rollback()`.

## SQLAlchemy ORM: models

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

- `Mapped[int]` is the type of the attribute and the column; `Mapped[str | None]` allows NULL.
- `mapped_column(...)` sets column parameters: keys, indexes, defaults.
- `relationship()` is a link between objects; `ForeignKey` is a foreign key in the table.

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

## The session and queries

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

- `Session` accumulates changes (`add`, attribute changes) and writes them on `commit()`.
- `session.scalars(select(...))` returns objects; `.all()`, `.one()`, `.first()`.
- `session.get(Model, pk)` — by the primary key.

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

`select()` builds SQL from Python expressions: `where`, `join`, `group_by`, `order_by`, `func.*` functions. Printing the expression shows the resulting SQL.

## Common mistakes

- Putting values into SQL with f-strings.
- Forgetting `commit()` — the changes are lost.
- One `sqlite3` connection from several threads (forbidden by default with `check_same_thread`).
- SQLAlchemy 1.x style (`session.query(...)`) in new code — 2.x uses `select()`.
- Creating an engine (`create_engine`) per request: it holds a connection pool and is created once.

## Related materials

- [Advanced theory](advanced.en.md): relationships, migrations, async, tests
- [PostgreSQL track](../../../postgresql/overview.en.md)

## Sources

- [sqlite3](https://docs.python.org/3/library/sqlite3.html)
- [sqlite3: How to use placeholders to bind values](https://docs.python.org/3/library/sqlite3.html#sqlite3-placeholders)
- [sqlite3: Transaction control](https://docs.python.org/3/library/sqlite3.html#sqlite3-transaction-control)
- [PEP 249: Python Database API Specification v2.0](https://peps.python.org/pep-0249/)
- [SQLAlchemy Unified Tutorial: Working with ORM Related Objects](https://docs.sqlalchemy.org/en/21/tutorial/orm_related_objects.html)
- [SQLAlchemy: ORM Quick Start](https://docs.sqlalchemy.org/en/21/orm/quickstart.html)
- [SQLAlchemy: Declarative Mapping with mapped_column()](https://docs.sqlalchemy.org/en/21/orm/declarative_tables.html)

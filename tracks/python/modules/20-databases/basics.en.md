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
updated: 2026-12-24
---

# Databases: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [11 · Files and I/O](../11-files-and-io/basics.en.md), [06 · Exceptions](../06-exceptions-and-context-managers/basics.en.md) · **Time:** ~3 h

## What this module is about

The orders service from the [previous module](../19-web-fastapi/basics.en.md) keeps data in a dictionary: after a restart it disappears, and two processes cannot work with the same data. The module's task is persistent storage: tables with constraints, queries with parameters, "all or nothing" transactions and an ORM that links tables to Python classes. Files from [module 11](../11-files-and-io/basics.en.md) are poor for this: no queries, no simultaneous work, no integrity guarantees.

By the end of the module the reader can:

- create tables and run queries through `sqlite3`;
- pass values as parameters and understand how this protects against SQL injection;
- combine several changes into a transaction with a rollback on error;
- describe SQLAlchemy models and work through a session.

## How data storage works

An analogy: a warehouse with a storekeeper. Data lies on shelves (tables), each shelf has rules ("no more than N", "a label is required"). The storekeeper — the DBMS — accepts requests in the SQL language and fulfils them, not allowing the rules to be broken. A request of several operations is carried out entirely or not at all.

```mermaid
flowchart LR
    A["Python code"] -->|SQL + parameters| B["Driver (sqlite3, psycopg)"]
    B --> C[("DBMS: tables, constraints, transactions")]
    A -->|objects and select| D["SQLAlchemy ORM"]
    D -->|generates SQL| B
```

New terms:

- **DBMS** (database management system) — a program that stores data and runs queries; SQLite is built into Python and keeps the database in one file or in memory, PostgreSQL runs as a separate server.
- **SQL** — the query language of relational databases: `SELECT`, `INSERT`, `UPDATE`, `DELETE`. A detailed treatment is in the [SQL track](../../../sql/overview.en.md).
- **Primary key** — a column that uniquely identifies a row; **foreign key** — a reference to a row of another table.
- **Constraint** — an integrity rule in the database itself: `NOT NULL`, `UNIQUE`, `CHECK`.
- **Transaction** — a group of operations that is applied entirely (`commit`) or cancelled entirely (`rollback`).
- **ORM** (object-relational mapping) — a layer that maps tables to classes and rows to objects.
- **Driver** — a library implementing the DB-API standard (PEP 249) for a particular DBMS.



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

## A scenario: a warehouse and orders

Three tables: products with stock, orders and order lines. The stock is protected by the constraint `CHECK (stock >= 0)`, so the database will not allow selling more than there is. Placing an order is one transaction: create the order, add lines, write off stock.

```python
import sqlite3

conn = sqlite3.connect(":memory:", autocommit=False)
conn.row_factory = sqlite3.Row
conn.executescript("""
CREATE TABLE products (sku TEXT PRIMARY KEY, price REAL NOT NULL, stock INTEGER NOT NULL CHECK (stock >= 0));
CREATE TABLE orders (id INTEGER PRIMARY KEY, customer TEXT NOT NULL);
CREATE TABLE order_items (
    order_id INTEGER NOT NULL REFERENCES orders(id),
    sku TEXT NOT NULL REFERENCES products(sku),
    qty INTEGER NOT NULL CHECK (qty > 0),
    PRIMARY KEY (order_id, sku)
);
""")
conn.executemany("INSERT INTO products VALUES (?, ?, ?)", [("pen", 1.5, 10), ("book", 12.0, 2), ("ink", 3.0, 5)])
conn.commit()


def place_order(customer: str, lines: dict[str, int]) -> int:
    try:
        order_id = conn.execute("INSERT INTO orders (customer) VALUES (?)", (customer,)).lastrowid
        for sku, qty in lines.items():
            conn.execute("INSERT INTO order_items VALUES (?, ?, ?)", (order_id, sku, qty))
            conn.execute("UPDATE products SET stock = stock - ? WHERE sku = ?", (qty, sku))
        conn.commit()
        return order_id
    except sqlite3.IntegrityError as e:
        conn.rollback()
        print("rejected:", e)
        return -1


print(place_order("ann", {"pen": 4, "book": 1}))
print(place_order("bob", {"pen": 2, "book": 5}))
print(place_order("eve", {"ink": 1}))

print([tuple(r) for r in conn.execute("SELECT sku, stock FROM products ORDER BY sku")])
print([tuple(r) for r in conn.execute("SELECT id, customer FROM orders")])

report = conn.execute("""
    SELECT o.customer, SUM(i.qty * p.price) AS total
    FROM orders o JOIN order_items i ON i.order_id = o.id JOIN products p ON p.sku = i.sku
    GROUP BY o.id ORDER BY total DESC
""").fetchall()
print([(r["customer"], r["total"]) for r in report])
conn.close()
```

```text
1
rejected: CHECK constraint failed: stock >= 0
-1
2
[('book', 1), ('ink', 4), ('pen', 6)]
[(1, 'ann'), (2, 'eve')]
[('ann', 18.0), ('eve', 3.0)]
```

### Walkthrough

- The first order is accepted: `place_order` returned `1`, the stock of `pen` and `book` decreased (10 → 6 and 2 → 1).
- The order from `bob` asks for 5 books with 1 in stock. The second `UPDATE` violates `CHECK`, the database throws `IntegrityError` (the line `rejected: CHECK constraint failed: stock >= 0`), and `rollback` cancels **all** steps of the order, including the already executed order insertion and the write-off of two pens. So in the final stock `pen` is 6 (not 4), and there is no `bob` in the orders table.
- The next order gets number `2`: the identifier of the cancelled order came back with the rollback.
- The report is built by one query: `JOIN` joins three tables, `SUM(qty * price)` computes the sum, `GROUP BY` groups by order. The result arrives as `sqlite3.Row`, with fields accessible by name.
- The stock check is performed by the **database**, not Python code: it works even when another program changes the data or the check in code is forgotten.

## Schema and constraints: what to entrust to the database

Integrity rules are best declared in the schema itself. A check in Python code can be bypassed (another script, a manual edit, a bug in one of the branches), a constraint in the database cannot. A typical set for a shop: primary keys to identify rows, `NOT NULL` for required fields, `UNIQUE` for email or article, `CHECK` for value bounds (quantity above zero, stock non-negative), foreign keys for the "order line → product" links.

Constraints do not replace validating input in the [web layer](../19-web-fastapi/basics.en.md): Pydantic rejects an invalid request with a clear code `422` before the database is touched, and the constraint remains the last line of defence when an error slips through anyway. A constraint violation arrives as the exception `sqlite3.IntegrityError` (in drivers of other DBMSs, a similar class), which a handler turns into the code `409` or `422`.

SQLite has a peculiarity: foreign keys are **not checked** by default. The check is enabled by the command `PRAGMA foreign_keys = ON`, and it must be executed right after connecting, while no transaction is open. In PostgreSQL and other server DBMSs foreign keys always work.

## SQLAlchemy: when an ORM is needed

Plain `sqlite3` suits small scripts and a thin access layer: SQL is visible, there are no dependencies. As a project grows, repeated actions appear: building objects from rows by hand, tracking relationships, changing the DBMS. An ORM helps here: a model describes a table once, `select()` builds queries from Python expressions, a session itself tracks changes and writes them on `commit()`. The price is an additional abstraction and the need to understand which SQL is actually executed (it can be printed, as shown above). For reports with heavy aggregations it is sometimes simpler and faster to write SQL directly.

## When to use what

| Task | Approach | Why |
|---|---|---|
| one user's data, a script, a prototype | `sqlite3` | built in, one file, no server |
| settings and small structures | a JSON/TOML file ([module 11](../11-files-and-io/basics.en.md)) | simpler than a database, but no queries or transactions |
| a service with several processes and users | PostgreSQL ([track](../../../postgresql/overview.en.md)) | concurrent access, permissions, replication |
| a complex domain with relationships | SQLAlchemy ORM | models, relationships, a switchable DBMS |
| heavy analytics over large tables | direct SQL or [pandas](../21-data-analysis/basics.en.md) | an ORM adds overhead |
| a cache, queues, counters | Redis ([track](../../../redis/overview.en.md)) | in-memory storage, a different data model |

Comparison: in .NET the analogue of the SQLAlchemy ORM is Entity Framework Core ([track](../../../entity-framework-core/overview.en.md)); the idea is the same — classes describe tables, queries are built from language expressions, changes accumulate in a context and are sent at once. SQLAlchemy's `Session` corresponds to `DbContext`.

## Try it yourself

1. In the scenario, place an order for the product `ghost`, which is not in `products`. Does the database accept it? What changes after `PRAGMA foreign_keys = ON`?
2. Place an order with `qty = 0`. What happens and which constraint fires?
3. Open a second connection to a file database and read the table while the first connection has run `INSERT` but not `commit`. What will the second connection see? And after `commit`?

<details>
<summary>Answers</summary>

1. It accepts: by default SQLite does not check foreign keys, the `ghost` row lands in `order_items`. `PRAGMA foreign_keys = ON` must be executed right after connecting, before a transaction begins. Checked in the text: with `autocommit=False` a transaction is already open and the command has no effect (`PRAGMA foreign_keys` returns `0`, the row is accepted); with `autocommit=True` the insert is rejected with `FOREIGN KEY constraint failed`.
2. `CHECK (qty > 0)` fires: `rejected: CHECK constraint failed: qty > 0`, the result `-1`, a rollback.
3. While there is no `commit`, the second connection sees `0` rows (others' uncommitted changes are invisible). After `commit` — `1`.

</details>

## Common mistakes

- Putting values into SQL with f-strings.
- Forgetting `commit()` — the changes are lost.
- One `sqlite3` connection from several threads (forbidden by default with `check_same_thread`).
- SQLAlchemy 1.x style (`session.query(...)`) in new code — 2.x uses `select()`.
- Creating an engine (`create_engine`) per request: it holds a connection pool and is created once.

## Summary

- Persistent data is stored by a DBMS: SQLite is built into Python, PostgreSQL runs as a separate server; they are accessed through a driver of the DB-API standard.
- Values in SQL are passed only as parameters (`?`, `:name`), not by string substitution.
- A transaction makes a group of changes atomic: an error at any point rolls everything back.
- Integrity rules (`NOT NULL`, `UNIQUE`, `CHECK`, foreign keys) are declared in the schema: the database protects the data from the errors of any client.
- The SQLAlchemy ORM describes tables with classes, builds queries through `select()` and writes changes on the session's `commit()`.

**Next:** the service can now store orders. The [next module](../21-data-analysis/basics.en.md) uses the accumulated data for analysis: selections, groupings and aggregations with NumPy and pandas.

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

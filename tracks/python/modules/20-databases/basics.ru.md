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
updated: 2026-12-24
---

# Работа с БД: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [11 · Файлы и ввод-вывод](../11-files-and-io/basics.ru.md), [06 · Исключения](../06-exceptions-and-context-managers/basics.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Сервис заказов из [предыдущего модуля](../19-web-fastapi/basics.ru.md) хранит данные в словаре: после перезапуска они пропадают, а два процесса не могут работать с одними данными. Задача модуля — постоянное хранение: таблицы с ограничениями, запросы с параметрами, транзакции «всё или ничего» и ORM, который связывает таблицы с классами Python. Файлы из [модуля 11](../11-files-and-io/basics.ru.md) для этого плохи: нет запросов, нет одновременной работы, нет гарантий целостности.

К концу модуля читатель умеет:

- создавать таблицы и выполнять запросы через `sqlite3`;
- передавать значения параметрами и понимать, как это защищает от SQL-инъекций;
- объединять несколько изменений в транзакцию с откатом при ошибке;
- описывать модели SQLAlchemy и работать через сессию.

## Как устроено хранение данных

Аналогия: склад с кладовщиком. Данные лежат на стеллажах (таблицы), у каждой полки есть правила («не больше N», «обязательная этикетка»). Кладовщик — СУБД — принимает заявки на языке SQL и выполняет их, не позволяя нарушить правила. Заявка из нескольких операций выполняется целиком или не выполняется вовсе.

```mermaid
flowchart LR
    A["Код Python"] -->|SQL + параметры| B["Драйвер (sqlite3, psycopg)"]
    B --> C[("СУБД: таблицы, ограничения, транзакции")]
    A -->|объекты и select| D["SQLAlchemy ORM"]
    D -->|генерирует SQL| B
```

Новые термины:

- **СУБД** (система управления базами данных) — программа, хранящая данные и выполняющая запросы; SQLite встроена в Python и хранит базу в одном файле или в памяти, PostgreSQL работает отдельным сервером.
- **SQL** — язык запросов к реляционным базам: `SELECT`, `INSERT`, `UPDATE`, `DELETE`. Подробный разбор — в [треке SQL](../../../sql/overview.ru.md).
- **Первичный ключ** — столбец, однозначно определяющий строку; **внешний ключ** — ссылка на строку другой таблицы.
- **Ограничение (constraint)** — правило целостности в самой базе: `NOT NULL`, `UNIQUE`, `CHECK`.
- **Транзакция** — группа операций, которая применяется целиком (`commit`) или отменяется целиком (`rollback`).
- **ORM** (object-relational mapping) — слой, сопоставляющий таблицы классам, а строки — объектам.
- **Драйвер** — библиотека, реализующая стандарт DB-API (PEP 249) для конкретной СУБД.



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

## Сценарий: склад и заказы

Три таблицы: товары с остатком, заказы и строки заказов. Остаток защищён ограничением `CHECK (stock >= 0)`, поэтому продать больше, чем есть, база не даст. Размещение заказа — одна транзакция: создать заказ, добавить строки, списать остатки.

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

### Разбор

- Первый заказ принят: `place_order` вернул `1`, остатки `pen` и `book` уменьшились (10 → 6 и 2 → 1).
- Заказ `bob` просит 5 книг при остатке 1. Второй `UPDATE` нарушает `CHECK`, база бросает `IntegrityError` (строка `rejected: CHECK constraint failed: stock >= 0`), и `rollback` отменяет **все** шаги заказа, включая уже выполненные вставку заказа и списание двух ручек. Поэтому в итоговых остатках `pen` равен 6 (а не 4), а в таблице заказов нет `bob`.
- Следующий заказ получает номер `2`: идентификатор отменённого заказа вернулся вместе с откатом.
- Отчёт строится одним запросом: `JOIN` соединяет три таблицы, `SUM(qty * price)` считает сумму, `GROUP BY` группирует по заказу. Результат приходит как `sqlite3.Row`, поля доступны по имени.
- Проверку остатка выполняет **база**, а не Python-код: она сработает и тогда, когда данные меняет другая программа или забыта проверка в коде.

## Схема и ограничения: что поручить базе

Правила целостности лучше объявлять в самой схеме. Проверка в Python-коде обходится (другой скрипт, ручная правка, ошибка в одной из веток), ограничение в базе — нет. Типичный набор для магазина: первичные ключи для идентификации строк, `NOT NULL` для обязательных полей, `UNIQUE` для почты или артикула, `CHECK` для границ значений (количество больше нуля, остаток неотрицателен), внешние ключи для связей «строка заказа → товар».

Ограничения не заменяют проверку входных данных в [веб-слое](../19-web-fastapi/basics.ru.md): Pydantic отклонит неверный запрос с понятным кодом `422` до обращения к базе, а ограничение остаётся последним рубежом, когда ошибка всё-таки проскочила. Нарушение ограничения приходит исключением `sqlite3.IntegrityError` (в драйверах других СУБД — аналогичного класса), которое обработчик превращает в код `409` или `422`.

У SQLite есть особенность: внешние ключи по умолчанию **не проверяются**. Включает проверку команда `PRAGMA foreign_keys = ON`, и выполнять её нужно сразу после подключения, пока нет открытой транзакции. В PostgreSQL и других серверных СУБД внешние ключи работают всегда.

## SQLAlchemy: когда нужен ORM

Чистый `sqlite3` хорошо подходит для небольших скриптов и тонкого слоя доступа: SQL виден, зависимостей нет. С ростом проекта появляются повторяющиеся действия: вручную собирать объекты из строк, следить за связями, менять СУБД. Здесь помогает ORM: модель описывает таблицу один раз, `select()` строит запросы из выражений Python, сессия сама отслеживает изменения и пишет их при `commit()`. Платой за это служат дополнительная абстракция и необходимость понимать, какой SQL реально выполняется (его можно напечатать, как показано ниже). Для отчётов с тяжёлыми агрегациями иногда проще и быстрее написать SQL напрямую.

## Когда что использовать

| Задача | Подход | Почему |
|---|---|---|
| данные одного пользователя, скрипт, прототип | `sqlite3` | встроен, один файл, без сервера |
| настройки и небольшие структуры | JSON/TOML-файл ([модуль 11](../11-files-and-io/basics.ru.md)) | проще базы, но без запросов и транзакций |
| сервис с несколькими процессами и пользователями | PostgreSQL ([трек](../../../postgresql/overview.ru.md)) | параллельный доступ, права, репликация |
| сложная предметная область со связями | SQLAlchemy ORM | модели, связи, смена СУБД |
| тяжёлая аналитика по большим таблицам | SQL напрямую или [pandas](../21-data-analysis/basics.ru.md) | ORM добавляет накладные расходы |
| кэш, очереди, счётчики | Redis ([трек](../../../redis/overview.ru.md)) | хранение в памяти, другая модель данных |

Сравнение: в .NET аналог SQLAlchemy ORM — Entity Framework Core ([трек](../../../entity-framework-core/overview.ru.md)); идея та же — классы описывают таблицы, запросы строятся выражениями языка, изменения накапливаются в контексте и отправляются разом. `Session` в SQLAlchemy соответствует `DbContext`.

## Попробуйте сами

1. В сценарии оформите заказ на товар `ghost`, которого нет в `products`. Принимает ли его база? Что изменится после `PRAGMA foreign_keys = ON`?
2. Оформите заказ с `qty = 0`. Что произойдёт и какое ограничение сработает?
3. Откройте второе соединение к файловой базе и прочитайте таблицу, пока первое соединение выполнило `INSERT`, но не `commit`. Что увидит второе соединение? А после `commit`?

<details>
<summary>Ответы</summary>

1. Принимает: по умолчанию SQLite не проверяет внешние ключи, строка `ghost` попадает в `order_items`. `PRAGMA foreign_keys = ON` нужно выполнить сразу после подключения, до начала транзакции. Проверка в тексте: при `autocommit=False` транзакция уже открыта, и команда не действует (`PRAGMA foreign_keys` возвращает `0`, запись принимается); при `autocommit=True` вставка отклоняется с `FOREIGN KEY constraint failed`.
2. Сработает `CHECK (qty > 0)`: `rejected: CHECK constraint failed: qty > 0`, результат `-1`, откат.
3. Пока нет `commit`, второе соединение видит `0` строк (чужие незавершённые изменения невидимы). После `commit` — `1`.

</details>

## Частые ошибки

- Подстановка значений в SQL через f-строки.
- Забыть `commit()` — изменения пропадают.
- Одно соединение `sqlite3` из нескольких потоков (по умолчанию запрещено `check_same_thread`).
- Стиль SQLAlchemy 1.x (`session.query(...)`) в новом коде — в 2.x используется `select()`.
- Создавать движок (`create_engine`) на каждый запрос: он держит пул соединений и создаётся один раз.

## Итоги

- Постоянные данные хранит СУБД: SQLite встроена в Python, PostgreSQL работает отдельным сервером; обращаются к ним через драйвер стандарта DB-API.
- Значения в SQL передают только параметрами (`?`, `:name`), а не подстановкой строк.
- Транзакция делает группу изменений атомарной: ошибка в любой точке откатывает всё.
- Правила целостности (`NOT NULL`, `UNIQUE`, `CHECK`, внешние ключи) объявляют в схеме: база защитит данные от ошибок любого клиента.
- SQLAlchemy ORM описывает таблицы классами, строит запросы через `select()` и записывает изменения при `commit()` сессии.

**Дальше:** сервис теперь умеет хранить заказы. [Следующий модуль](../21-data-analysis/basics.ru.md) использует накопленные данные для анализа: выборки, группировки и агрегации с NumPy и pandas.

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

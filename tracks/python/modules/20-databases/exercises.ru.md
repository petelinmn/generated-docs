---
title: "Упражнения: Работа с БД"
lang: ru
track: python
kind: module
doc: exercises
slug: 20-databases
part: 3
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-04
---

# Упражнения: Работа с БД

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Записная книжка на sqlite3

**Задача:** функции `add(conn, name, phone)` и `find(conn, prefix)` (поиск по началу имени, без учёта регистра, с параметрами); таблица создаётся при старте.

**Ожидаемый результат:** `[('Anna', '222'), ('Ann', '111')]` и `[]`.

<details><summary>Подсказка</summary>

`WHERE name LIKE ? ` с параметром `prefix + "%"`; `LIKE` в SQLite не чувствителен к регистру для ASCII.

</details>

<details><summary>Решение</summary>

```python
import sqlite3


def init(conn: sqlite3.Connection) -> None:
    conn.execute("CREATE TABLE contacts (name TEXT NOT NULL, phone TEXT NOT NULL)")


def add(conn: sqlite3.Connection, name: str, phone: str) -> None:
    with conn:
        conn.execute("INSERT INTO contacts VALUES (?, ?)", (name, phone))


def find(conn: sqlite3.Connection, prefix: str) -> list[tuple[str, str]]:
    return conn.execute("SELECT name, phone FROM contacts WHERE name LIKE ? ORDER BY phone DESC",
                        (prefix + "%",)).fetchall()


conn = sqlite3.connect(":memory:")
init(conn)
for name, phone in [("Ann", "111"), ("Anna", "222"), ("Bob", "333")]:
    add(conn, name, phone)
print(find(conn, "an"))
print(find(conn, "x' OR '1'='1"))
conn.close()
```

```text
[('Anna', '222'), ('Ann', '111')]
[]
```

</details>

## 2. 🟡 Модели и отчёт

**Задача:** модели `Author` и `Book` (один-ко-многим); добавьте данные и одним запросом `select` выведите авторов с числом книг, отсортированных по убыванию; авторы без книг тоже в отчёте.

**Ожидаемый результат:** `[('Tolstoy', 2), ('Chekhov', 1), ('Unknown', 0)]`.

<details><summary>Подсказка</summary>

`outerjoin` + `func.count(Book.id)` + `group_by(Author.id)`.

</details>

<details><summary>Решение</summary>

```python
from sqlalchemy import ForeignKey, create_engine, func, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Author(Base):
    __tablename__ = "authors"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    books: Mapped[list["Book"]] = relationship(back_populates="author")


class Book(Base):
    __tablename__ = "books"
    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str]
    author_id: Mapped[int] = mapped_column(ForeignKey("authors.id"))
    author: Mapped[Author] = relationship(back_populates="books")


engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    s.add_all([
        Author(name="Tolstoy", books=[Book(title="War and Peace"), Book(title="Anna Karenina")]),
        Author(name="Chekhov", books=[Book(title="The Seagull")]),
        Author(name="Unknown"),
    ])
    s.commit()
    n = func.count(Book.id)
    stmt = select(Author.name, n).outerjoin(Author.books).group_by(Author.id).order_by(n.desc())
    print(s.execute(stmt).all())
```

```text
[('Tolstoy', 2), ('Chekhov', 1), ('Unknown', 0)]
```

</details>

## 3. 🟡 Без N+1

**Задача:** для моделей из предыдущего упражнения выведите «автор: книги» для всех авторов и докажите счётчиком запросов (`event.listen(engine, "before_cursor_execute", …)`), что запросов ровно 2.

**Ожидаемый результат:** три строки и `queries: 2`.

<details><summary>Подсказка</summary>

`select(Author).options(selectinload(Author.books))`.

</details>

<details><summary>Решение</summary>

```python
from sqlalchemy import ForeignKey, create_engine, event, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship, selectinload


class Base(DeclarativeBase):
    pass


class Author(Base):
    __tablename__ = "authors"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    books: Mapped[list["Book"]] = relationship()


class Book(Base):
    __tablename__ = "books"
    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str]
    author_id: Mapped[int] = mapped_column(ForeignKey("authors.id"))


engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
with Session(engine) as s:
    s.add_all([Author(name="Tolstoy", books=[Book(title="War and Peace"), Book(title="Anna Karenina")]),
               Author(name="Chekhov", books=[Book(title="The Seagull")]), Author(name="Unknown")])
    s.commit()

count = 0


def on_query(*args) -> None:
    global count
    count += 1


event.listen(engine, "before_cursor_execute", on_query)
with Session(engine) as s:
    for author in s.scalars(select(Author).options(selectinload(Author.books)).order_by(Author.id)):
        print(f"{author.name}: {', '.join(b.title for b in author.books) or '-'}")
print("queries:", count)
```

```text
Tolstoy: War and Peace, Anna Karenina
Chekhov: The Seagull
Unknown: -
queries: 2
```

</details>

## 4. 🔴 Перевод денег с проверками

**Задача:** модель `Account(id, owner, balance)` с ограничением `CHECK (balance >= 0)`; функция `transfer(SessionLocal, src, dst, amount)` в одной транзакции (`SessionLocal.begin()`), при нарушении ограничения или отсутствии счёта — откат и `ValueError` с понятным сообщением.

**Ожидаемый результат:** `[('ann', 70), ('bob', 30)]`, `insufficient funds`, `no account: zed`, баланс не изменился.

<details><summary>Подсказка</summary>

`CheckConstraint` в `__table_args__`; `IntegrityError` → `ValueError`; `session.get` возвращает `None` для отсутствующего ключа.

</details>

<details><summary>Решение</summary>

```python
from sqlalchemy import CheckConstraint, create_engine, select
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, sessionmaker


class Base(DeclarativeBase):
    pass


class Account(Base):
    __tablename__ = "accounts"
    __table_args__ = (CheckConstraint("balance >= 0", name="non_negative"),)
    id: Mapped[str] = mapped_column(primary_key=True)
    balance: Mapped[int]


engine = create_engine("sqlite://")
Base.metadata.create_all(engine)
SessionLocal = sessionmaker(engine)
with SessionLocal.begin() as s:
    s.add_all([Account(id="ann", balance=100), Account(id="bob", balance=0)])


def transfer(src: str, dst: str, amount: int) -> None:
    try:
        with SessionLocal.begin() as s:
            accounts = {name: s.get(Account, name) for name in (src, dst)}
            for name, acc in accounts.items():
                if acc is None:
                    raise ValueError(f"no account: {name}")
            accounts[dst].balance += amount
            accounts[src].balance -= amount
    except IntegrityError:
        raise ValueError("insufficient funds") from None


def balances() -> list[tuple[str, int]]:
    with SessionLocal() as s:
        return [tuple(r) for r in s.execute(select(Account.id, Account.balance).order_by(Account.id))]


transfer("ann", "bob", 30)
print(balances())
for args in [("ann", "bob", 500), ("ann", "zed", 1)]:
    try:
        transfer(*args)
    except ValueError as e:
        print(e)
print(balances())
```

```text
[('ann', 70), ('bob', 30)]
insufficient funds
no account: zed
[('ann', 70), ('bob', 30)]
```

</details>

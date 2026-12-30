---
title: "Упражнения: 01 · Engine и соединения"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Упражнения: 01 · Engine и соединения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Каталог

**Задача:** таблица `category`, вставьте три категории одним вызовом и выведите имена по алфавиту.

<details>
<summary>Подсказка</summary>


Список словарей и `scalars()`.


</details>

<details>
<summary>Решение</summary>


```python
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE category (name TEXT)"))
    conn.execute(text("INSERT INTO category VALUES (:n)"), [{"n": "green"}, {"n": "black"}, {"n": "white"}])
    print(conn.execute(text("SELECT name FROM category ORDER BY name")).scalars().all())
```


</details>

## 2. Оформление заказа

**Задача:** функция списывает остаток и создаёт заказ в одной транзакции; при нехватке не меняет ничего.

**Ожидаемый результат:** из 3 штук два заказа по 2: первый проходит, второй нет.

<details>
<summary>Подсказка</summary>


Условие `qty >= :q` и `rowcount`.


</details>

<details>
<summary>Решение</summary>


```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE stock (name TEXT PRIMARY KEY, qty INTEGER)"))
    conn.execute(text("CREATE TABLE orders (id INTEGER PRIMARY KEY, name TEXT, qty INTEGER)"))
    conn.execute(text("INSERT INTO stock VALUES ('Sencha', 3)"))


def order(name, qty):
    with engine.begin() as conn:
        updated = conn.execute(
            text("UPDATE stock SET qty = qty - :q WHERE name = :n AND qty >= :q"), {"n": name, "q": qty})
        if updated.rowcount == 0:
            return "out of stock"
        conn.execute(text("INSERT INTO orders (name, qty) VALUES (:n, :q)"), {"n": name, "q": qty})
        return "ok"


print(order("Sencha", 2), order("Sencha", 2))
with engine.connect() as conn:
    print(conn.execute(text("SELECT count(*) FROM orders")).scalar_one(),
          conn.execute(text("SELECT qty FROM stock")).scalar_one())
```

```text
ok out of stock
1 1
```


</details>

## 3. Безопасная сортировка

**Задача:** функция принимает имя столбца сортировки от пользователя и не допускает инъекции.

<details>
<summary>Подсказка</summary>


Имя столбца параметром не передать: белый список.


</details>

<details>
<summary>Решение</summary>


```python
ALLOWED = {"name": "name", "price": "price"}


def products(conn, sort):
    column = ALLOWED.get(sort)
    if column is None:
        raise ValueError("unknown sort column")
    return conn.execute(text(f"SELECT name, price FROM product ORDER BY {column}")).all()
```

В строку попадает только значение из словаря, заданного в коде.


</details>

## 4. Импорт с пропуском дубликатов

**Задача:** вставьте список имён с уникальным ограничением, пропуская повторы, без потери остальных.

<details>
<summary>Подсказка</summary>


`begin_nested()` на каждую строку и настройка SQLite из продвинутой теории — или `INSERT OR IGNORE`.


</details>

<details>
<summary>Решение</summary>


```python
with engine.begin() as conn:
    conn.execute(text("INSERT OR IGNORE INTO tag (name) VALUES (:name)"), [{"name": n} for n in names])
```

`INSERT OR IGNORE` — синтаксис SQLite; в PostgreSQL — `ON CONFLICT DO NOTHING`.


</details>

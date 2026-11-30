---
title: "Упражнения: psycopg"
lang: ru
track: postgresql
kind: library
doc: exercises
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Упражнения: psycopg

🌐 **Русский** · [English](exercises.en.md)

> Нужны таблица `items` из [базовой теории](basics.ru.md) и `DATABASE_URL`.

## 1. 🟢 Поиск по имени

**Задача:** функция `find(conn, name)` возвращает строку или `None`, безопасно для любого ввода.

<details><summary>Подсказка</summary>

Параметр и `fetchone`.

</details>

<details><summary>Решение</summary>

```python
def find(conn, name):
    return conn.execute("SELECT id, name FROM items WHERE name = %s", (name,)).fetchone()

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    print(find(conn, "pen"), find(conn, "x' OR '1'='1"))
```

Вторая попытка возвращает `None`: строка ищется как значение.

</details>

## 2. 🟡 Вставка без дубликатов

**Задача:** добавьте список товаров, пропуская существующие, и верните число вставленных.

<details><summary>Подсказка</summary>

`ON CONFLICT DO NOTHING` и `rowcount`.

</details>

<details><summary>Решение</summary>

```python
def add_all(conn, rows):
    with conn.cursor() as cur:
        cur.executemany(
            "INSERT INTO items (name, price) VALUES (%s, %s) ON CONFLICT (name) DO NOTHING", rows)
        return cur.rowcount

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    print(add_all(conn, [("pen", 1), ("cap", 2)]))
```

При первом запуске — `1`, при повторном — `0`.

</details>

## 3. 🔴 Повтор при конфликте сериализации

**Задача:** выполните функцию в транзакции `SERIALIZABLE` и повторите до трёх раз при `SerializationFailure`.

<details><summary>Подсказка</summary>

`conn.isolation_level` и `with conn.transaction()`.

</details>

<details><summary>Решение</summary>

```python
def run_serializable(dsn, work, attempts=3):
    with psycopg.connect(dsn) as conn:
        conn.isolation_level = psycopg.IsolationLevel.SERIALIZABLE
        for attempt in range(attempts):
            try:
                with conn.transaction():
                    return work(conn)
            except psycopg.errors.SerializationFailure:
                if attempt == attempts - 1:
                    raise

print(run_serializable(os.environ["DATABASE_URL"],
                       lambda c: c.execute("SELECT count(*) FROM items").fetchone()[0]))
```

Повторяется вся транзакция целиком, включая чтения; побочные эффекты вне базы внутри `work` недопустимы.

</details>

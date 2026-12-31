---
title: "Упражнения: 13 · Производительность и пул"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 13 · Производительность и пул

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Загрузка файла порциями

**Задача:** вставьте строки из CSV любого размера, не читая его целиком.

<details>
<summary>Подсказка</summary>


`itertools.batched` делит поток на порции.


</details>

<details>
<summary>Решение</summary>


```python
with open("sales.csv", newline="", encoding="utf-8") as file:
    for portion in batched(csv.DictReader(file), 5000):
        rows = [{"tea": row["tea"], "total": int(row["total"])} for row in portion]
        with Session(engine) as session, session.begin():
            session.execute(insert(Sale), rows)
```

Каждая порция — своя транзакция: при ошибке теряется только она, но загрузку нужно уметь продолжить.


</details>

## 2. Освободить соединение

**Задача:** функция читает заказ, две секунды ждёт платёжную систему и сохраняет результат. Соединение занято всё время. Исправьте.

<details>
<summary>Решение</summary>


```python
with Session(engine) as session:
    amount = session.scalar(select(Order.total).where(Order.id == order_id))

receipt = pay(amount)  # no connection is taken here

with Session(engine) as session, session.begin():
    session.execute(update(Order).where(Order.id == order_id, Order.status == "new").values(status="paid", receipt=receipt))
```

Между транзакциями заказ мог измениться, поэтому условие на статус обязательно, а платёж нужен с ключом идемпотентности.


</details>

## 3. Рассчитать пул

**Задача:** 3 сервера по 4 процесса, пик 600 запросов в секунду, база занята 25 мс на запрос, предел базы — 100 соединений. Подберите настройки.

<details>
<summary>Решение</summary>


В среднем занято 600 × 0,025 = 15 соединений, на процесс — 1,25. С запасом на всплески: `pool_size=4, max_overflow=3`. Наибольшее число — 12 × 7 = 84, и остаётся место для миграций и администратора.


</details>

---
title: "Упражнения: бизнес-логика и гонки"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: бизнес-логика и гонки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Проверка корзины

**Задача:** посчитай сумму по своим ценам; количество — целое от 1 до 10, товар должен существовать.

**Ожидаемый результат:**

```text
1000
invalid
invalid
```

<details><summary>Подсказка</summary>

Сначала проверки, потом сумма.

</details>

<details><summary>Решение</summary>

```python
PRICES = {"tea": 500}

def total(cart):
    for name, qty in cart:
        if name not in PRICES or type(qty) is not int or not 1 <= qty <= 10:
            return "invalid"
    return sum(PRICES[name] * qty for name, qty in cart)

print(total([("tea", 2)]))
print(total([("tea", -2)]))
print(total([("gold", 1)]))
```

Цена из запроса вообще не читается.

</details>

## 2. 🟡 Купон один раз

**Задача:** реализуй применение купона так, чтобы один пользователь не мог применить его дважды, средствами базы.

**Ожидаемый результат:**

```text
True False True
```

<details><summary>Подсказка</summary>

Составной первичный ключ и `INSERT OR IGNORE`.

</details>

<details><summary>Решение</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE used (coupon TEXT, user TEXT, PRIMARY KEY (coupon, user))")

def redeem(coupon, user):
    with db:
        return db.execute("INSERT OR IGNORE INTO used VALUES (?, ?)", (coupon, user)).rowcount == 1

print(redeem("SALE", "a"), redeem("SALE", "a"), redeem("SALE", "b"))
```

Отдельной проверки «уже использован?» нет, значит нет и окна для гонки.

</details>

## 3. 🟡 Оптимистичная блокировка

**Задача:** обнови запись, только если версия не изменилась.

**Ожидаемый результат:**

```text
True False
('B', 2)
```

<details><summary>Подсказка</summary>

`WHERE version = ?` и увеличение версии.

</details>

<details><summary>Решение</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE doc (id INTEGER PRIMARY KEY, text TEXT, version INTEGER)")
db.execute("INSERT INTO doc VALUES (1, 'A', 1)")

def save(text, version):
    cur = db.execute("UPDATE doc SET text = ?, version = version + 1 WHERE id = 1 AND version = ?", (text, version))
    return cur.rowcount == 1

print(save("B", 1), save("C", 1))
print(db.execute("SELECT text, version FROM doc").fetchone())
```

Второй автор узнаёт о конфликте вместо того, чтобы молча затереть чужую правку.

</details>

## 4. 🔴 Инвариант под нагрузкой

**Задача:** 50 потоков пытаются купить по одному билету из 10. Обеспечь, чтобы продано было ровно 10.

**Ожидаемый результат:**

```text
10 0
```

<details><summary>Подсказка</summary>

Условный `UPDATE`; подсчитай успехи по `rowcount`.

</details>

<details><summary>Решение</summary>

```python
import sqlite3, threading

db = sqlite3.connect(":memory:", check_same_thread=False, isolation_level=None)
db.execute("CREATE TABLE event (seats INTEGER CHECK (seats >= 0))")
db.execute("INSERT INTO event VALUES (10)")
sold = []

def buy():
    cur = db.execute("UPDATE event SET seats = seats - 1 WHERE seats > 0")
    if cur.rowcount == 1:
        sold.append(1)

threads = [threading.Thread(target=buy) for _ in range(50)]
for t in threads: t.start()
for t in threads: t.join()
print(len(sold), db.execute("SELECT seats FROM event").fetchone()[0])
```

`CHECK` — вторая линия защиты: даже ошибочный код не сделает остаток отрицательным.

</details>

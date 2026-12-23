---
title: "Упражнения: Саги и согласованность"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Саги и согласованность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Идемпотентная компенсация

**Задача:** Сделайте освобождение резерва идемпотентным: повторный вызов с тем же идентификатором резерва не должен увеличивать остаток.

**Ожидаемый результат:**

stock after two releases: 5

<details><summary>Подсказка</summary>

Храните множество уже освобождённых резервов.

</details>

<details><summary>Решение</summary>

```python
stock = 4
reservations = {"r1"}     # active reservations
released = set()

def release(reservation_id):
    global stock
    if reservation_id in released or reservation_id not in reservations:
        return
    released.add(reservation_id)
    stock += 1

release("r1")
release("r1")             # a repeated compensation
print("stock after two releases:", stock)
```

```text
stock after two releases: 5
```

Повторный вызов ничего не делает, поэтому компенсацию можно безопасно повторять до успеха.

</details>

## 2. 🟡 Inbox на SQLite

**Задача:** Реализуйте потребителя с таблицей `inbox`: сообщение обрабатывается один раз, повтор игнорируется.

**Ожидаемый результат:**

balance = 100 (processed 1 of 2 deliveries)

<details><summary>Подсказка</summary>

Вставьте идентификатор в `inbox` с `INSERT OR IGNORE` и проверьте число изменённых строк в одной транзакции с результатом.

</details>

<details><summary>Решение</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.executescript("""
    CREATE TABLE inbox (message_id TEXT PRIMARY KEY);
    CREATE TABLE accounts (id INTEGER PRIMARY KEY, balance INTEGER);
    INSERT INTO accounts VALUES (1, 0);
""")

def handle(message_id, amount):
    with db:                                       # one transaction
        cur = db.execute("INSERT OR IGNORE INTO inbox VALUES (?)", (message_id,))
        if cur.rowcount == 0:
            return False                           # already processed
        db.execute("UPDATE accounts SET balance = balance + ? WHERE id = 1", (amount,))
        return True

processed = sum(handle("m1", 100) for _ in range(2))   # the same message delivered twice
balance = db.execute("SELECT balance FROM accounts").fetchone()[0]
print(f"balance = {balance} (processed {processed} of 2 deliveries)")
```

```text
balance = 100 (processed 1 of 2 deliveries)
```

Запись в `inbox` и изменение баланса идут в одной транзакции: либо оба, либо ни одного.

</details>

## 3. 🔴 Хореография или оркестрация

**Задача:** Для процесса «оформление заказа» из шести шагов с ветвлениями и таймаутами выберите стиль координации саги и обоснуйте.

<details><summary>Подсказка</summary>

Подумайте о видимости процесса, числе шагов и необходимости таймаутов.

</details>

<details><summary>Решение</summary>

Лучше **оркестрация**: шесть шагов с ветвлениями и таймаутами в хореографии превращаются в запутанную сеть событий, где трудно понять, на каком шаге сага зависла. Оркестратор хранит состояние, видит весь процесс, ставит таймауты и запускает компенсации. Хореография подошла бы для двух-трёх шагов, где сервисам удобно реагировать на события друг друга, а процесс прост.

</details>

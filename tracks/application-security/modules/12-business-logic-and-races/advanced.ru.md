---
title: "Бизнес-логика и гонки: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Бизнес-логика и гонки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Гонки

«Проверить, потом сделать» (TOCTOU) ломается, когда два запроса идут одновременно. На счёте 100, два списания по 80; барьер заставляет оба потока пройти проверку до изменения:

```python
import sqlite3, threading

def run(withdraw):
    db = sqlite3.connect(":memory:", check_same_thread=False, isolation_level=None)
    db.execute("CREATE TABLE account (id INTEGER PRIMARY KEY, balance INTEGER)")
    db.execute("INSERT INTO account VALUES (1, 100)")
    barrier, results = threading.Barrier(2), []
    threads = [threading.Thread(target=lambda: results.append(withdraw(db, barrier))) for _ in range(2)]
    for t in threads: t.start()
    for t in threads: t.join()
    print(sorted(results), db.execute("SELECT balance FROM account").fetchone()[0])

def check_then_act(db, barrier):
    balance = db.execute("SELECT balance FROM account WHERE id = 1").fetchone()[0]
    barrier.wait()
    if balance < 80:
        return "refused"
    db.execute("UPDATE account SET balance = balance - 80 WHERE id = 1")
    return "paid"

def atomic(db, barrier):
    barrier.wait()
    cur = db.execute("UPDATE account SET balance = balance - 80 WHERE id = 1 AND balance >= 80")
    return "paid" if cur.rowcount == 1 else "refused"

run(check_then_act)
run(atomic)
```

```text
['paid', 'paid'] -60
['paid', 'refused'] 20
```

В исправленном варианте условие — часть самого изменения, и база применяет их вместе.

## Чем обеспечить атомарность

| Способ | Когда |
|---|---|
| условный `UPDATE` | одно значение |
| уникальный индекс | «не больше одного» |
| оптимистичная блокировка (версия строки) | редкие конфликты |
| `SELECT ... FOR UPDATE` | несколько связанных строк |
| уровень `SERIALIZABLE` с повтором | сложные инварианты |

Блокировка в памяти процесса не помогает, когда экземпляров несколько.

## Идемпотентность

Клиент присылает ключ операции, сервер хранит его с уникальным ограничением:

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE payment (key TEXT PRIMARY KEY, amount INTEGER)")
def pay(key, amount):
    try:
        with db:
            db.execute("INSERT INTO payment VALUES (?, ?)", (key, amount))
        return "created"
    except sqlite3.IntegrityError:
        return "duplicate"
print(pay("k1", 50), pay("k1", 50), pay("k2", 50))
```

```text
created duplicate created
```

Ключ привязывают к пользователю, а при повторе с другим телом возвращают ошибку.

## Лучшие практики

- Инварианты выражай ограничениями базы: `CHECK (balance >= 0)`.
- Для критичных операций пиши тесты с параллельными запросами.
- Храни журнал операций, а не только текущий остаток.

## Частые ошибки

- ❌ `if not exists: insert` → ✅ уникальный индекс.
- ❌ `lock` в коде при трёх экземплярах → ✅ гарантия в базе.
- ❌ Внешний вызов внутри транзакции без ключа идемпотентности → ✅ ключ и повторяемость.

## Связанные материалы

- [Идемпотентность и проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [Распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)

## Источники

- [PostgreSQL: Transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html)
- [OWASP: Transaction Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Transaction_Authorization_Cheat_Sheet.html)

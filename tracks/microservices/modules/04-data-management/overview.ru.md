---
title: "Данные в микросервисах"
lang: ru
track: microservices
kind: module
doc: overview
slug: 04-data-management
part: 1
levels: [1, 2, 3, 4]
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Данные в микросервисах

🌐 **Русский** · [English](overview.en.md)

## Коротко

Правило микросервисов: у каждого сервиса свои данные, и никто, кроме владельца, не читает и не пишет их напрямую. Это сохраняет независимые релизы, но убирает соединения (JOIN) и общие транзакции. Данные чужих сервисов получают через API (API composition) или держат у себя реплицированную копию, обновляемую событиями; цена — итоговая согласованность.

## Ключевые идеи

- База на сервис: данные принадлежат одному владельцу и меняются только им.
- Общая база связывает сервисы схемой: переименование столбца ломает чужой код.
- API composition собирает ответ из нескольких сервисов; без пакетных запросов получается N+1 вызовов.
- Реплика данных у потребителя ускоряет чтение, но отстаёт от источника.
- События выравнивают реплики; обработчики должны быть идемпотентными.
- Согласованность между сервисами итоговая: временное расхождение — норма.
- Единственный писатель у каждого факта: данные не должны иметь двух владельцев.

## Минимальный пример

```python
import sqlite3

# Shared database: the orders service reads the customers table directly.
db = sqlite3.connect(":memory:")
db.executescript("""
    CREATE TABLE customers (id INTEGER PRIMARY KEY, name TEXT);
    CREATE TABLE orders (id INTEGER PRIMARY KEY, customer_id INTEGER, total REAL);
    INSERT INTO customers VALUES (1, 'Ada'), (2, 'Linus');
    INSERT INTO orders VALUES (10, 1, 40.0), (11, 2, 15.0);
""")

def orders_report(conn):
    return conn.execute(
        "SELECT o.id, c.name, o.total FROM orders o JOIN customers c ON c.id = o.customer_id ORDER BY o.id").fetchall()

print("before:", orders_report(db))

# The customers team renames a column in its own release...
db.execute("ALTER TABLE customers RENAME COLUMN name TO full_name")
try:
    orders_report(db)
except sqlite3.OperationalError as e:
    print("orders report broke:", e)
```

Вывод:

```text
before: [(10, 'Ada', 40.0), (11, 'Linus', 15.0)]
orders report broke: no such column: c.name
```

## Когда применять, а когда нет

- ✅ Всегда, когда сервисы развёртываются независимо: у каждого своя база или схема с закрытым доступом.
- ✅ Реплика данных, если читают часто, а свежесть в доли секунды не нужна.
- ❌ Общая база «на время»: через неё сервисы связываются навсегда.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | база на сервис, композиция запросов, реплики и события |
| [2. Продвинутая](advanced.ru.md) | CQRS-представления, владение данными, паттерны чтения и записи |
| [3. Экспертная](expert.ru.md) | итоговая согласованность, подвохи, миграция данных, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: взаимодействие сервисов](../03-communication/overview.ru.md)
- Следующий модуль: [05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)
- Саги для изменений через несколько сервисов: [07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)
- [Устройство баз данных](../../../databases-internals/overview.ru.md)
- [Распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
- [Репликация и секционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

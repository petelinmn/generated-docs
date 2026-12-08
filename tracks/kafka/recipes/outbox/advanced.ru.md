---
title: "Transactional outbox: продвинутая теория"
lang: ru
track: kafka
kind: recipe
doc: advanced
slug: outbox
part: 3
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-08
---

# Transactional outbox: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Сбой отправителя

```python
place_order("o-4", 40)
try:
    relay_once(crash_before_mark=True)
except RuntimeError as e:
    print(e)
print("retry published:", relay_once())

events = read()
print("messages:", len(events), "distinct event ids:", len({event_id for event_id, _ in events}))
```

```text
relay crashed after publishing
retry published: 1
messages: 4 distinct event ids: 3
```

Отправитель упал между публикацией и отметкой: после повтора сообщений больше, чем различных событий. Идемпотентный продюсер здесь не помогает — это новая отправка из нового вызова.

## Идемпотентный получатель

```python
warehouse = sqlite3.connect(":memory:")
warehouse.executescript("""
CREATE TABLE processed (event_id TEXT PRIMARY KEY);
CREATE TABLE shipments (order_id TEXT);
""")


def handle(event_id, payload):
    with warehouse:
        if warehouse.execute("INSERT OR IGNORE INTO processed VALUES (?)", (event_id,)).rowcount:
            warehouse.execute("INSERT INTO shipments VALUES (?)", (json.loads(payload)["order"],))


for event_id, payload in read():
    handle(event_id, payload)
print([r[0] for r in warehouse.execute("SELECT order_id FROM shipments")])
```

```text
['o-1', 'o-2', 'o-4']
```

Каждый заказ отгружен один раз, хотя сообщение пришло дважды.

## Порядок

- Отправляйте в порядке `seq` и используйте идентификатор сущности как ключ: события одного заказа идут в одну партицию.
- Не помечайте и не пропускайте строки после неудачной доставки так, чтобы более поздние события того же ключа ушли раньше.
- Значение `seq` выдаётся при вставке, а не при коммите: в серверной базе транзакция с меньшим номером может закоммититься позже. Выбирайте по флагу «не отправлено», а не «больше последнего номера».

## Очистка

```python
with db:
    removed = db.execute("DELETE FROM outbox WHERE sent = 1").rowcount
print("removed:", removed, "left:", db.execute("SELECT count(*) FROM outbox").fetchone()[0])
place_order("o-5", 5)
print("next seq:", db.execute("SELECT seq FROM outbox").fetchone()[0])
```

```text
removed: 3 left: 0
next seq: 4
```

Отправленные строки удаляйте (сразу или по расписанию), иначе таблица растёт. `AUTOINCREMENT` не переиспользует номера после удаления.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [08 · Kafka Connect](../../modules/08-kafka-connect/overview.ru.md)
- [Конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)
- [RabbitMQ: outbox](../../../rabbitmq/recipes/outbox/overview.ru.md)
- [System design: распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)

## Источники

- [Debezium outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL SELECT: the locking clause](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)

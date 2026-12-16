---
title: "MongoDB в приложениях: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3, PyMongo 4.20, MongoDB.Driver 3"
status: draft
updated: 2026-12-16
---

# MongoDB в приложениях: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Идемпотентность, версии и атомарные обновления

`safe.py`:

```python
from pymongo import MongoClient, ReturnDocument
from pymongo.errors import DuplicateKeyError

client = MongoClient("mongodb://localhost:27017/?directConnection=true")
db = client["learnmongo16"]

# a repeated request must not create a second payment
db.payments.create_index("requestId", unique=True)
for attempt in (1, 2):
    try:
        db.payments.insert_one({"requestId": "r-1", "amount": 10})
        print(attempt, "inserted")
    except DuplicateKeyError:
        print(attempt, "already processed")

# optimistic concurrency: update only the version that was read
db.stock.insert_one({"_id": "tea", "count": 5, "version": 1})
read = db.stock.find_one({"_id": "tea"})
for writer in ("first", "second"):
    result = db.stock.update_one(
        {"_id": "tea", "version": read["version"]},
        {"$set": {"count": read["count"] - 1}, "$inc": {"version": 1}})
    print(writer, result.modified_count)

# atomic "take one if there is any"
print(db.stock.find_one_and_update({"_id": "tea", "count": {"$gt": 0}}, {"$inc": {"count": -1}},
                                   return_document=ReturnDocument.AFTER)["count"])
client.close()
```

```text
1 inserted
2 already processed
first 1
second 0
3
```

- Уникальный индекс по `requestId` делает повторный запрос безопасным.
- Фильтр по `version` не даёт второму писателю затереть чужое изменение: `0` изменённых документов означает «перечитай и повтори».
- `find_one_and_update` проверяет условие и меняет документ одной операцией.

## Транзакция

`tx.py`:

```python
from pymongo import MongoClient

client = MongoClient("mongodb://localhost:27017/?directConnection=true")
db = client["learnmongo16"]
db.accounts.insert_many([{"_id": "a", "balance": 100}, {"_id": "b", "balance": 0}])

def transfer(session, amount):
    result = db.accounts.update_one({"_id": "a", "balance": {"$gte": amount}},
                                    {"$inc": {"balance": -amount}}, session=session)
    if result.modified_count != 1:
        raise ValueError("not enough money")          # aborts the transaction
    db.accounts.update_one({"_id": "b"}, {"$inc": {"balance": amount}}, session=session)

for amount in (30, 500):
    with client.start_session() as session:
        try:
            session.with_transaction(lambda s: transfer(s, amount))
            print(amount, "ok")
        except ValueError as error:
            print(amount, error)
print(list(db.accounts.find()))
client.close()
```

```text
30 ok
500 not enough money
[{'_id': 'a', 'balance': 70}, {'_id': 'b', 'balance': 30}]
```

`with_transaction` повторяет функцию при временных ошибках, поэтому внутри неё не должно быть побочных эффектов вне базы (письма, вызовы API).

## Недоступный сервер

`down.py`:

```python
from pymongo import MongoClient
from pymongo.errors import ServerSelectionTimeoutError

client = MongoClient("mongodb://localhost:1", serverSelectionTimeoutMS=500)
print("client created")                  # no connection has been made yet
try:
    client.admin.command("ping")
except ServerSelectionTimeoutError as error:
    print(type(error).__name__)
client.close()
```

```text
client created
ServerSelectionTimeoutError
```

Конструктор не подключается: ошибка появляется на первой операции, по истечении `serverSelectionTimeoutMS`.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PyMongo documentation](https://www.mongodb.com/docs/languages/python/pymongo-driver/current/)
- [MongoDB .NET/C# Driver](https://www.mongodb.com/docs/drivers/csharp/current/)
- [MongoDB Manual: Connection pool overview](https://www.mongodb.com/docs/manual/administration/connection-pool-overview/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
- [MongoDB EF Core Provider](https://www.mongodb.com/docs/entity-framework/current/)

---
title: "MongoDB в приложениях"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 16-mongodb-in-applications
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3, PyMongo 4.20, MongoDB.Driver 3"
status: draft
updated: 2027-01-02
---

# MongoDB в приложениях

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение работает с MongoDB через **драйвер**: один клиент на процесс с пулом соединений, уникальные индексы для идемпотентности, версии документов против потерянных обновлений и транзакции там, где одного документа мало.

## Ключевые идеи

- Один клиент на процесс
- Идемпотентность через уникальный индекс
- Атомарный оператор лучше чтения и записи
- Сессия — в каждую операцию транзакции
- Ошибки подключения появляются при первой операции

## Минимальный пример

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

## Когда это нужно

- **Драйвер напрямую:** полный контроль над запросами и обновлениями.
- **ODM/EF Core:** типовые CRUD и модели; проверяйте, какие запросы получаются.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | клиент и CRUD на Python и C# |
| [2. Продвинутая](advanced.ru.md) | идемпотентность, версии, транзакции, ошибки |
| [3. Экспертная](expert.ru.md) | пул, повторы, слои над драйвером |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Индексы](../05-indexes/overview.ru.md)
- [Проверка схемы](../10-schema-validation/overview.ru.md)
- [Тестирование: интеграционные тесты и Testcontainers](../../../testing/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [Python](../../../python/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

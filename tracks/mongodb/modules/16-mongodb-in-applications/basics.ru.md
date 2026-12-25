---
title: "MongoDB в приложениях: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3, PyMongo 4.20, MongoDB.Driver 3"
status: draft
updated: 2026-12-24
---

# MongoDB в приложениях: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md), [Транзакции и согласованность](../08-transactions-and-consistency/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Модули [02](../02-crud/basics.ru.md) и [08](../08-transactions-and-consistency/basics.ru.md) работали в `mongosh`. Теперь те же операции вызываются из программы на Python и C#. К концу модуля читатель умеет:

- подключаться драйвером и выполнять CRUD;
- писать идемпотентные и безопасные при конкуренции операции;
- применять транзакции с сессией и понимать, когда проявляется ошибка подключения.

## Модель: клиент — пул соединений — сервер

**Драйвер** (driver) — библиотека, через которую программа говорит с MongoDB. Объект клиента (`MongoClient`) держит **пул соединений** (connection pool): набор открытых соединений, которые переиспользуются, потому что открывать соединение на каждый запрос дорого. Поэтому клиент создаётся один на процесс. Аналогия — стойка с такси у вокзала: машины уже ждут, и никто не покупает новую на каждую поездку. Надёжность строится на трёх приёмах: повторный запрос должен быть безвреден (идемпотентность), конкурентные изменения не теряются (атомарные операторы, версии), а группа изменений либо выполняется целиком, либо нет (транзакция, [модуль 08](../08-transactions-and-consistency/basics.ru.md)).

```mermaid
flowchart LR
  A["application code"] --> C["MongoClient (one per process)"]
  C --> P["connection pool"]
  P --> S["MongoDB server (replica set)"]
```

## Подготовка

Программы запускаются против MongoDB 8.3 с набором реплик (транзакциям он нужен, см. [модуль 08](../08-transactions-and-consistency/basics.ru.md)); адрес в примерах — `localhost:27017`. Для Python устанавливается драйвер: `pip install pymongo`. Для C# файл `app.cs` подключает пакет директивой `#:package`, нужен .NET 10 SDK.

## Подключение и CRUD из Python

`basic.py`:

```python
from datetime import datetime, timezone
from pymongo import MongoClient

client = MongoClient("mongodb://localhost:27017/?directConnection=true", tz_aware=True)  # one per process
db = client["learnmongo16"]
client.drop_database("learnmongo16")

db.orders.insert_one({"_id": 1, "customer": "Ann", "total": 40, "created": datetime(2026, 1, 5, tzinfo=timezone.utc)})
db.orders.insert_many([{"_id": 2, "customer": "Bob", "total": 15}, {"_id": 3, "customer": "Ann", "total": 70}])

for doc in db.orders.find({"customer": "Ann"}, {"_id": 0, "total": 1}).sort("total", -1):
    print(doc)
print(db.orders.find_one({"_id": 1})["created"])
client.close()
```

```text
{'total': 70}
{'total': 40}
2026-01-05 00:00:00+00:00
```

`MongoClient` создают один раз и переиспользуют: внутри него пул соединений. `tz_aware=True` возвращает даты с часовым поясом.

## То же из C#

`app.cs`:

```csharp
#:package MongoDB.Driver@3.*
#:property PublishAot=false
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

var client = new MongoClient("mongodb://localhost:27017/?directConnection=true"); // singleton in an application
var db = client.GetDatabase("learnmongo16cs");
await client.DropDatabaseAsync("learnmongo16cs");
var orders = db.GetCollection<Order>("orders");

await orders.InsertManyAsync([
    new Order(1, "Ann", 40m), new Order(2, "Bob", 15m), new Order(3, "Ann", 70m)]);

var filter = Builders<Order>.Filter.Eq(o => o.Customer, "Ann");
var update = Builders<Order>.Update.Inc(o => o.Total, 5m);
var result = await orders.UpdateManyAsync(filter, update);
Console.WriteLine($"modified: {result.ModifiedCount}");

var totals = await orders.AsQueryable()
    .GroupBy(o => o.Customer)
    .Select(g => new { Customer = g.Key, Total = g.Sum(o => o.Total) })
    .OrderBy(x => x.Customer)
    .ToListAsync();
foreach (var t in totals) Console.WriteLine($"{t.Customer} {t.Total}");

var raw = await db.GetCollection<BsonDocument>("orders").Find(new BsonDocument("_id", 1)).FirstAsync();
Console.WriteLine(raw);

public record Order(
    int Id,
    [property: BsonElement("customer")] string Customer,
    [property: BsonElement("total"), BsonRepresentation(BsonType.Decimal128)] decimal Total);
```

```text
modified: 2
Ann 120
Bob 15
{ "_id" : 1, "customer" : "Ann", "total" : { "$numberDecimal" : "45" } }
```

Атрибуты `BsonElement` и `BsonRepresentation` задают имя поля и тип в базе: деньги хранятся как `Decimal128`.

## Сценарий: надёжная запись из приложения

Программа на Python (PyMongo 4.20) проверяет пять приёмов: идемпотентный платёж через уникальный индекс, атомарный оператор вместо чтения и записи, оптимистичную блокировку по версии, транзакцию с сессией и момент, когда проявляется ошибка подключения.

`app.py`:

```python
from pymongo import MongoClient, ReturnDocument
from pymongo.errors import DuplicateKeyError

client = MongoClient("mongodb://localhost:27017/?directConnection=true")
db = client["learnmongo16"]
client.drop_database("learnmongo16")

# 1. Idempotent payment: a unique key makes a retry harmless
db.payments.create_index("request_id", unique=True)

def pay(request_id, order_id, amount):
    try:
        db.payments.insert_one({"request_id": request_id, "order": order_id, "amount": amount})
        return "created"
    except DuplicateKeyError:
        return "duplicate"

print(pay("r-1", 1, 40), pay("r-1", 1, 40), db.payments.count_documents({}))

# 2. Two requests sell one item each: read-then-write loses an update, $inc does not
db.stock.insert_one({"_id": "sku1", "qty": 10, "version": 1})
first = db.stock.find_one({"_id": "sku1"})            # request A reads 10
second = db.stock.find_one({"_id": "sku1"})           # request B reads 10
db.stock.update_one({"_id": "sku1"}, {"$set": {"qty": first["qty"] - 1}})
db.stock.update_one({"_id": "sku1"}, {"$set": {"qty": second["qty"] - 1}})
print("read-then-write:", db.stock.find_one({"_id": "sku1"})["qty"])

db.stock.update_one({"_id": "sku1"}, {"$set": {"qty": 10}})
db.stock.update_one({"_id": "sku1"}, {"$inc": {"qty": -1}})
db.stock.update_one({"_id": "sku1"}, {"$inc": {"qty": -1}})
print("$inc:", db.stock.find_one({"_id": "sku1"})["qty"])

# 3. Optimistic concurrency: the version in the filter detects a concurrent change
seen = db.stock.find_one({"_id": "sku1"})
db.stock.update_one({"_id": "sku1"}, {"$inc": {"version": 1}})   # another writer
r = db.stock.update_one({"_id": "sku1", "version": seen["version"]},
                        {"$set": {"qty": 0}, "$inc": {"version": 1}})
print("matched:", r.matched_count)

# 4. A transaction: the session goes into every operation
db.acc.insert_many([{"_id": "a", "bal": 100}, {"_id": "b", "bal": 0}])
def transfer(s):
    db.acc.update_one({"_id": "a"}, {"$inc": {"bal": -30}}, session=s)
    db.acc.update_one({"_id": "b"}, {"$inc": {"bal": 30}}, session=s)
with client.start_session() as s:
    s.with_transaction(transfer)
print([(d["_id"], d["bal"]) for d in db.acc.find().sort("_id")])

def failing(s):
    db.acc.update_one({"_id": "a"}, {"$inc": {"bal": -50}}, session=s)
    raise RuntimeError("boom")
try:
    with client.start_session() as s:
        s.with_transaction(failing)
except RuntimeError as e:
    print("error:", e)
print([(d["_id"], d["bal"]) for d in db.acc.find().sort("_id")])

# 5. Connection errors appear on the first operation, not on MongoClient()
from pymongo.errors import ServerSelectionTimeoutError
bad = MongoClient("mongodb://localhost:1/", serverSelectionTimeoutMS=500)
print("client created")
try:
    bad.db.c.find_one()
except ServerSelectionTimeoutError as e:
    print(type(e).__name__)
client.drop_database("learnmongo16")
```

```text
created duplicate 1
read-then-write: 9
$inc: 8
matched: 0
[('a', 70), ('b', 30)]
error: boom
[('a', 70), ('b', 30)]
client created
ServerSelectionTimeoutError
```

### Разбор

- `pay` вызван дважды с одним `request_id`: первый вызов вернул `created`, второй — `duplicate`, платёж в коллекции один. Уникальный индекс превращает повтор запроса (например, после таймаута сети) в безвредную операцию.
- Два запроса прочитали остаток 10 до записи друг друга, и после «прочитать, изменить, записать» остаток 9, хотя продано две штуки. Два `$inc` дали 8: оператор применяется на сервере атомарно.
- Версия в фильтре: пока читатель думал, другой писатель увеличил `version`, поэтому условие не совпало (`matched: 0`), а запись не произошла. Приложение перечитывает документ и повторяет.
- `with_transaction` выполнил перевод целиком (`a` 70, `b` 30). Когда функция бросила исключение, транзакция откатилась: баланс не изменился. Сессия `s` передаётся в каждую операцию транзакции, иначе операция пойдёт вне её.
- `MongoClient(...)` по неверному адресу создался без ошибки (`client created`): подключение ленивое, `ServerSelectionTimeoutError` появился на первом запросе. Поэтому состояние подключения проверяют, например, командой `ping`, а не созданием клиента.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сервис с документной моделью данных | драйвер MongoDB напрямую | ORM с жёсткой реляционной схемой |
| .NET-приложение с моделью классов | `MongoDB.Driver` или [EF Core](../../../entity-framework-core/overview.ru.md) с провайдером MongoDB | ручной разбор `BsonDocument` везде |
| повтор запроса клиентом | уникальный ключ запроса | надежда, что повтора не будет |
| счётчики и остатки | `$inc` и условные обновления | чтение, изменение, запись |
| несколько документов должны измениться вместе | транзакция | отдельные записи без компенсации |
| много интерактивных запросов | один клиент и пул | клиент на каждый запрос |

Сравнение с аналогами: Драйвер даёт полный доступ к возможностям MongoDB; объектно-документные слои (ODM, например Beanie или MongoEngine для [Python](../../../python/overview.ru.md)) добавляют модели и валидацию ценой меньшей гибкости. В [C#](../../../csharp/overview.ru.md) драйвер сопоставляет классы документам и поддерживает LINQ; провайдер MongoDB для EF Core даёт привычный `DbContext`. По надёжности тот же вопрос в реляционной базе решают транзакции по умолчанию; в MongoDB запись одного документа уже атомарна, а транзакции нужны для нескольких.

> ⚠️ Проверить: пример на C# запускается через `dotnet run app.cs` и в окружении проверки не выполнялся (нет .NET SDK); вывод в нём взят из исходного текста модуля.

## Попробуйте сами

1. Что произойдёт, если создавать `MongoClient` на каждый запрос?
2. Почему второй вызов `pay` с тем же `request_id` не создаёт платёж?
3. Как узнать, что сервер недоступен, не выполняя настоящий запрос?

<details>
<summary>Ответы</summary>

1. Каждый клиент создаёт свой пул и соединения, поэтому растёт число соединений и время ответа; клиент должен быть один на процесс (модель).
2. Уникальный индекс по `request_id` отвергает повтор, драйвер бросает `DuplicateKeyError`, функция возвращает `duplicate` (сценарий).
3. Команда `ping` (`client.admin.command("ping")`): создание клиента ошибки не покажет, потому что подключение ленивое (сценарий).

</details>

## Итоги

- Клиент один на процесс: он держит пул соединений.
- Повторный запрос делают безвредным уникальным ключом запроса.
- Атомарный оператор (`$inc`) надёжнее, чем чтение и запись; версия в фильтре обнаруживает конкурентное изменение.
- Транзакция требует передавать сессию в каждую операцию.
- Ошибка подключения проявляется на первой операции.

**Дальше:** дальше идут [продвинутый уровень](advanced.ru.md) этого модуля и обзор [всего трека](../../overview.ru.md): повторяемые записи, пулы и типовые ошибки в приложении.

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PyMongo documentation](https://www.mongodb.com/docs/languages/python/pymongo-driver/current/)
- [MongoDB .NET/C# Driver](https://www.mongodb.com/docs/drivers/csharp/current/)
- [MongoDB Manual: Connection pool overview](https://www.mongodb.com/docs/manual/administration/connection-pool-overview/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
- [MongoDB EF Core Provider](https://www.mongodb.com/docs/entity-framework/current/)

---
title: "Практикум: MongoDB в приложениях"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: MongoDB в приложениях

🌐 **Русский** · [English](practice.en.md)

Программа на Python пишет заказы так, чтобы повтор, одновременная правка и недоступный сервер не портили данные.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker и терминал bash. Python ставить не надо: он запускается в контейнере рядом с сервером.

```bash
docker network create app-net >/dev/null
docker run -d --name mongo-practice --hostname mongo-practice --network app-net mongo:8 --replSet rs0 --bind_ip_all >/dev/null
until docker exec mongo-practice mongosh --quiet --eval 'rs.initiate({ _id: "rs0", members: [{ _id: 0, host: "mongo-practice" }] }).ok' 2>/dev/null; do sleep 1; done
docker run -d --name app-py --network app-net -e MONGO_URL="mongodb://mongo-practice/?replicaSet=rs0&serverSelectionTimeoutMS=3000" python:3.13-slim sleep infinity >/dev/null
docker exec app-py pip install -q --disable-pip-version-check --root-user-action=ignore pymongo==4.20.0 && echo installed
run() { docker exec -i app-py python -; }
```

```text
1
installed
```

## Часть 1. Подключение

```bash
run <<'EOT'
import os
from pymongo import MongoClient
client = MongoClient(os.environ["MONGO_URL"])
print("no connection has been made yet")
print(client.server_info()["version"].split(".")[0], client.primary)
EOT
```

```text
no connection has been made yet
8 ('mongo-practice', 27017)
```

**Проверка:** клиент подключается при первом запросе. Его создают один раз на процесс: внутри него пул соединений.

## Часть 2. Повторный запрос

```bash
run <<'EOT'
import os
from pymongo import MongoClient
from pymongo.errors import DuplicateKeyError
orders = MongoClient(os.environ["MONGO_URL"]).shop.orders

def create(key, total):
    try:
        orders.insert_one({"_id": key, "total": total, "version": 1})
        return "created"
    except DuplicateKeyError:
        return "already exists"

print(create("req-1", 50), "/", create("req-1", 50), "/", orders.count_documents({}))
EOT
```

```text
created / already exists / 1
```

**Проверка:** номер запроса служит ключом, поэтому повтор не создал второй заказ.

## Часть 3. Одновременная правка

```bash
run <<'EOT'
import os
from pymongo import MongoClient
orders = MongoClient(os.environ["MONGO_URL"]).shop.orders

def save(doc, total):
    r = orders.update_one({"_id": doc["_id"], "version": doc["version"]}, {"$set": {"total": total}, "$inc": {"version": 1}})
    return "saved" if r.modified_count else "conflict: read again"

ann = orders.find_one({"_id": "req-1"})
bob = orders.find_one({"_id": "req-1"})
print("Ann:", save(ann, 60))
print("Bob:", save(bob, 70))
print(orders.find_one({"_id": "req-1"}))
EOT
```

```text
Ann: saved
Bob: conflict: read again
{'_id': 'req-1', 'total': 60, 'version': 2}
```

**Проверка:** правка Боба не стёрла правку Анны: номер версии изменился.

## Часть 4. Транзакция

```bash
run <<'EOT'
import os
from pymongo import MongoClient
client = MongoClient(os.environ["MONGO_URL"])
db = client.shop
db.stock.insert_one({"_id": "mug", "qty": 1})

def buy(order_id):
    def work(s):
        r = db.stock.update_one({"_id": "mug", "qty": {"$gt": 0}}, {"$inc": {"qty": -1}}, session=s)
        db.orders.insert_one({"_id": order_id}, session=s)
        if r.modified_count == 0:
            raise ValueError("no stock")
    with client.start_session() as session:
        session.with_transaction(work)

for n in ("o-1", "o-2"):
    try:
        buy(n); print(n, "ok")
    except ValueError as e:
        print(n, e)
print([d["_id"] for d in db.orders.find({"_id": {"$regex": "^o-"}})])
EOT
```

```text
o-1 ok
o-2 no stock
['o-1']
```

**Проверка:** второй заказ уже был записан внутри транзакции, но отменён вместе с ней.

## Часть 5. Сервер недоступен

```bash
docker stop mongo-practice >/dev/null
run <<'EOT'
import os, time
from pymongo import MongoClient
from pymongo.errors import ServerSelectionTimeoutError
t = time.monotonic()
try:
    MongoClient(os.environ["MONGO_URL"]).shop.orders.find_one()
except ServerSelectionTimeoutError:
    print(f"gave up after {time.monotonic() - t:.0f} s")
EOT
docker start mongo-practice >/dev/null
```

```text
gave up after 3 s
```

**Проверка:** программа ждала три секунды, как задано в адресе. По умолчанию ожидание — 30 секунд: для веб-запроса это слишком долго.

## Убрать за собой

```bash
docker rm -f -v app-py mongo-practice
docker network rm app-net
```

```text
app-py
mongo-practice
app-net
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)

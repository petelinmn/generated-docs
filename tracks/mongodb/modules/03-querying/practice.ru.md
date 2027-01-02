---
title: "Практикум: Запросы"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Запросы

🌐 **Русский** · [English](practice.en.md)

Заказы ищутся по условиям, массивам и отсутствующим полям, а список читается страницами.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker и терминал bash (в Windows — Git Bash). Сервер — набор реплик из одного узла. Функция `m` передаёт команды в оболочку `mongosh` и убирает её приглашение, чтобы был виден только результат. То же самое можно вводить вручную: `docker exec -it mongo-practice mongosh shop`.

```bash
docker run -d --name mongo-practice mongo:8 --replSet rs0 --bind_ip_all >/dev/null
m() { docker exec -i mongo-practice mongosh --quiet shop | sed -E 's/^(([a-z0-9]+ \[[^]]*\] )?[a-z]+> |\.\.\. ?|\| )+//' | sed '/^$/d'; }
until docker exec mongo-practice mongosh --quiet --eval 'db.version()' 2>/dev/null; do sleep 1; done
docker exec mongo-practice mongosh --quiet --eval 'rs.initiate({_id: "rs0", members: [{_id: 0, host: "localhost:27017"}]}).ok'
until docker exec mongo-practice mongosh --quiet --eval 'db.hello().isWritablePrimary' | grep true; do sleep 1; done
```

```text
8.3.18
1
true
```

```bash
m <<'EOT'
db.orders.insertMany([{ _id: 1, city: "Riga", total: 50, items: [{ sku: "mug", qty: 1 }, { sku: "pen", qty: 9 }] }, { _id: 2, city: "Oslo", total: 20, items: [{ sku: "mug", qty: 5 }] }, { _id: 3, city: "Riga", total: 200, items: [], note: null }, { _id: 4, city: "Bern", total: 20, items: [{ sku: "pen", qty: 2 }], note: "gift" }]).acknowledged
EOT
```

```text
true
```

## Часть 1. Условия

```bash
m <<'EOT'
db.orders.find({ city: "Riga", total: { $gte: 100 } }, { total: 1 })
db.orders.find({ $or: [{ city: "Bern" }, { total: { $lt: 30 } }] }, { city: 1 })
db.orders.find({ city: { $in: ["Oslo", "Bern"] } }, { _id: 0, city: 1 })
db.orders.find({ city: /^ri/i }, { _id: 1 })
EOT
```

```text
[ { _id: 3, total: 200 } ]
[ { _id: 2, city: 'Oslo' }, { _id: 4, city: 'Bern' } ]
[ { city: 'Oslo' }, { city: 'Bern' } ]
[ { _id: 1 }, { _id: 3 } ]
```

## Часть 2. Нет поля и null

```bash
m <<'EOT'
db.orders.find({ note: null }, { _id: 1 })
db.orders.find({ note: { $exists: false } }, { _id: 1 })
db.orders.find({ note: { $type: "null" } }, { _id: 1 })
db.orders.find({ note: { $ne: "gift" } }, { _id: 1 })
EOT
```

```text
[ { _id: 1 }, { _id: 2 }, { _id: 3 } ]
[ { _id: 1 }, { _id: 2 } ]
[ { _id: 3 } ]
[ { _id: 1 }, { _id: 2 }, { _id: 3 } ]
```

**Проверка:** `note: null` находит и отсутствующее поле, и явный `null`. Отличить их помогает `$type`.

## Часть 3. Массив объектов

Нужны заказы, где кружек не меньше трёх.

```bash
m <<'EOT'
db.orders.find({ "items.sku": "mug", "items.qty": { $gte: 3 } }, { items: 1 })
db.orders.find({ items: { $elemMatch: { sku: "mug", qty: { $gte: 3 } } } }, { _id: 1 })
db.orders.find({ items: { $size: 0 } }, { _id: 1 })
EOT
```

```text
[
  { _id: 1, items: [ { sku: 'mug', qty: 1 }, { sku: 'pen', qty: 9 } ] },
  { _id: 2, items: [ { sku: 'mug', qty: 5 } ] }
]
[ { _id: 2 } ]
[ { _id: 3 } ]
```

**Проверка:** первый запрос вернул и заказ 1: кружка там одна, а девять — это ручки. `$elemMatch` требует, чтобы оба условия выполнил один элемент.

## Часть 4. Сортировка и страницы

```bash
m <<'EOT'
db.orders.find({}, { total: 1 }).sort({ total: 1, _id: 1 }).limit(2)
db.orders.find({ $or: [{ total: { $gt: 20 } }, { total: 20, _id: { $gt: 4 } }] }, { total: 1 }).sort({ total: 1, _id: 1 }).limit(2)
EOT
```

```text
[ { _id: 2, total: 20 }, { _id: 4, total: 20 } ]
[ { _id: 1, total: 50 }, { _id: 3, total: 200 } ]
```

**Проверка:** вторая страница продолжается с последнего прочитанного документа, а не отсчитывает пропуск. `_id` в сортировке разделяет равные суммы.

## Часть 5. Цена пропуска

```bash
m <<'EOT'
db.log.insertMany(Array.from({ length: 50000 }, (_, i) => ({ _id: i }))).acknowledged
db.log.find().sort({ _id: 1 }).skip(40000).limit(10).explain("executionStats").executionStats.totalKeysExamined
db.log.find({ _id: { $gt: 39999 } }).sort({ _id: 1 }).limit(10).explain("executionStats").executionStats.totalKeysExamined
EOT
```

```text
true
40010
10
```

**Проверка:** `skip` прошёл сорок тысяч ключей, продолжение по ключу — десять.

## Часть 6. Курсор

```bash
m <<'EOT'
c = db.log.find().batchSize(100); c.next()
c.objsLeftInBatch()
c.close()
EOT
```

```text
{ _id: 0 }
99
```

Сервер отдаёт ответ порциями, а курсор запрашивает следующую по мере чтения.

## Убрать за собой

```bash
docker rm -f -v mongo-practice
```

```text
mongo-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)

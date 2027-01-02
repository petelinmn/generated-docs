---
title: "Практикум: Документная модель"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Документная модель

🌐 **Русский** · [English](practice.en.md)

Первые документы записываются и читаются, а затем видно, что происходит, когда одно поле хранит значения разных типов.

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

## Часть 1. Первый документ

```bash
m <<'EOT'
db.products.insertOne({ _id: 1, name: "Laptop", price: NumberDecimal("999.90"), tags: ["computer", "office"], spec: { ramGb: 16 } })
db.products.insertOne({ _id: 2, name: "Mug", price: NumberDecimal("7.50"), colour: "red" })
db.products.find()
show collections
EOT
```

```text
{ acknowledged: true, insertedId: 1 }
{ acknowledged: true, insertedId: 2 }
[
  {
    _id: 1,
    name: 'Laptop',
    price: Decimal128('999.90'),
    tags: [ 'computer', 'office' ],
    spec: { ramGb: 16 }
  },
  { _id: 2, name: 'Mug', price: Decimal128('7.50'), colour: 'red' }
]
products
```

**Проверка:** коллекция появилась при первой записи, а у документов разные поля.

## Часть 2. Вложенные поля и массивы

```bash
m <<'EOT'
db.products.find({ "spec.ramGb": 16 }, { name: 1 })
db.products.find({ tags: "office" }, { _id: 0, name: 1 })
db.products.find({ "spec.ramGb": { $exists: false } }, { _id: 0, name: 1 })
EOT
```

```text
[ { _id: 1, name: 'Laptop' } ]
[ { name: 'Laptop' } ]
[ { name: 'Mug' } ]
```

## Часть 3. Номер документа

```bash
m <<'EOT'
db.notes.insertOne({ text: "first" })
db.notes.findOne()._id.getTimestamp()
db.products.insertOne({ _id: 1, name: "Copy" })
EOT
```

```text
{
  acknowledged: true,
  insertedId: ObjectId('6b38a919b407c721ea60dcd2')
}
ISODate('2027-01-02T07:36:57.000Z')
MongoServerError: E11000 duplicate key error collection: shop.products index: _id_ dup key: { _id: 1 }
```

**Проверка:** `ObjectId` содержит время создания; повторный `_id` отклонён ошибкой `E11000`.

## Часть 4. Типы важны

```bash
m <<'EOT'
db.items.insertMany([{ _id: 1, price: 10 }, { _id: 2, price: "10" }, { _id: 3, price: NumberDecimal("10.0") }]).acknowledged
db.items.find({ price: 10 })
db.items.aggregate([{ $project: { type: { $type: "$price" } } }])
db.items.aggregate([{ $group: { _id: null, sum: { $sum: "$price" } } }])
EOT
```

```text
true
[ { _id: 1, price: 10 }, { _id: 3, price: Decimal128('10.0') } ]
[
  { _id: 1, type: 'int' },
  { _id: 2, type: 'string' },
  { _id: 3, type: 'decimal' }
]
[ { _id: null, sum: Decimal128('20.0') } ]
```

**Проверка:** строка `"10"` не найдена поиском по числу и не вошла в сумму, причём без ошибки.

## Часть 5. Деньги

```bash
m <<'EOT'
0.1 + 0.2
db.items.aggregate([{ $limit: 1 }, { $project: { _id: 0, sum: { $add: [NumberDecimal("0.1"), NumberDecimal("0.2")] } } }])
db.items.updateOne({ _id: 2 }, [{ $set: { price: { $toDecimal: "$price" } } }]).modifiedCount
db.items.aggregate([{ $group: { _id: null, sum: { $sum: "$price" } } }])
EOT
```

```text
0.30000000000000004
[ { sum: Decimal128('0.3') } ]
1
[ { _id: null, sum: Decimal128('30.0') } ]
```

**Проверка:** после исправления типа сумма равна 30.

## Часть 6. Предел размера

```bash
m <<'EOT'
db.big.insertOne({ _id: 1, data: "x".repeat(16 * 1024 * 1024 + 100) })
db.big.countDocuments()
EOT
```

```text
MongoServerError: object to insert too large. size in bytes: 16777341, max size: 16777216
0
```

Документ не может быть больше 16 МБ. Поэтому массивы, которые растут без предела, выносят в отдельную коллекцию.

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

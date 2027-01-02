---
title: "Практикум: Моделирование данных"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Моделирование данных

🌐 **Русский** · [English](practice.en.md)

Один и тот же магазин хранится вложением и ссылкой, и сравнивается, сколько стоит чтение и изменение. Затем применяются приёмы для растущих данных.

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

## Часть 1. Вложение

```bash
m <<'EOT'
db.orders.insertOne({ _id: 1, customer: { id: 10, name: "Ann" }, lines: [{ sku: "mug", title: "Mug", price: 8, qty: 2 }] }).acknowledged
db.orders.findOne({ _id: 1 })
EOT
```

```text
true
{
  _id: 1,
  customer: { id: 10, name: 'Ann' },
  lines: [ { sku: 'mug', title: 'Mug', price: 8, qty: 2 } ]
}
```

**Проверка:** одного чтения хватило для всего заказа. Цена скопирована: позднее изменение каталога не поменяет старый заказ.

## Часть 2. Ссылка

```bash
m <<'EOT'
db.customers.insertOne({ _id: 10, name: "Ann", email: "ann@example.com" }).acknowledged
db.orders2.insertMany([{ _id: 1, customerId: 10 }, { _id: 2, customerId: 10 }, { _id: 3, customerId: 77 }]).acknowledged
db.orders2.aggregate([{ $lookup: { from: "customers", localField: "customerId", foreignField: "_id", as: "customer" } }, { $project: { name: { $first: "$customer.name" } } }])
EOT
```

```text
true
true
[ { _id: 1, name: 'Ann' }, { _id: 2, name: 'Ann' }, { _id: 3 } ]
```

**Проверка:** у заказа 3 имени нет: ссылка ведёт в никуда, а база этого не проверяет.

## Часть 3. Цена дублирования

```bash
m <<'EOT'
db.posts.insertMany(Array.from({ length: 1000 }, (_, i) => ({ _id: i, author: { id: i % 10, name: "User " + (i % 10) } }))).acknowledged
db.posts.updateMany({ "author.id": 3 }, { $set: { "author.name": "Renamed" } }).modifiedCount
db.customers.updateOne({ _id: 10 }, { $set: { name: "Anna" } }).modifiedCount
EOT
```

```text
true
100
1
```

**Проверка:** имя, скопированное в документы, пришлось менять в ста местах, имя по ссылке — в одном.

## Часть 4. Растущий массив

```bash
m <<'EOT'
db.product.insertOne({ _id: "mug", reviews: [] }).acknowledged
for (let i = 1; i <= 50; i++) { db.reviews.insertOne({ product: "mug", n: i, text: "review " + i }); db.product.updateOne({ _id: "mug" }, { $push: { reviews: { $each: [{ n: i }], $slice: -3 } }, $inc: { reviewCount: 1 } }) }; "done"
db.product.findOne()
db.reviews.countDocuments({ product: "mug" })
EOT
```

```text
true
done
{
  _id: 'mug',
  reviews: [ { n: 48 }, { n: 49 }, { n: 50 } ],
  reviewCount: 50
}
50
```

**Проверка:** в товаре только три последних отзыва и готовый счётчик, все пятьдесят лежат отдельно.

## Часть 5. Корзины

Показания датчика собираются в документ за час вместо документа на каждое измерение.

```bash
m <<'EOT'
for (let i = 0; i < 300; i++) { db.buckets.updateOne({ sensor: "t1", hour: Math.floor(i / 60) }, { $push: { v: 20 + i % 5 }, $inc: { n: 1, sum: 20 + i % 5 } }, { upsert: true }) }; "done"
db.buckets.countDocuments()
db.buckets.aggregate([{ $project: { _id: 0, hour: 1, n: 1, avg: { $divide: ["$sum", "$n"] } } }, { $sort: { hour: 1 } }])
EOT
```

```text
done
5
[
  { hour: 0, n: 60, avg: 22 },
  { hour: 1, n: 60, avg: 22 },
  { hour: 2, n: 60, avg: 22 },
  { hour: 3, n: 60, avg: 22 },
  { hour: 4, n: 60, avg: 22 }
]
```

**Проверка:** триста измерений заняли пять документов, среднее считается без чтения самих значений.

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

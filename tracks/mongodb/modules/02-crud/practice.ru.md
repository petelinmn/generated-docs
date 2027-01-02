---
title: "Практикум: CRUD"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: CRUD

🌐 **Русский** · [English](practice.en.md)

Остатки на складе записываются, меняются и удаляются. Отдельно показано, как не продать один и тот же товар дважды.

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

## Часть 1. Вставка

```bash
m <<'EOT'
db.stock.insertMany([{ _id: "mug", qty: 5, price: 8 }, { _id: "pen", qty: 0, price: 2 }, { _id: "lamp", qty: 2, price: 30 }]).acknowledged
ins = o => { try { db.stock.insertMany([{ _id: "mug" }, { _id: "desk", qty: 1, price: 90 }], { ordered: o }) } catch (e) { return e.code + ", inserted " + e.result.insertedCount } }; ins(true)
ins(false)
db.stock.countDocuments()
EOT
```

```text
true
11000, inserted 0
11000, inserted 1
4
```

**Проверка:** `mug` уже есть, поэтому код ошибки 11000. В упорядоченном режиме после неё ничего не вставлено, в неупорядоченном `desk` добавлен.

## Часть 2. Обновление

```bash
m <<'EOT'
db.stock.updateOne({ _id: "mug" }, { $set: { colour: "red" }, $inc: { qty: 3 } })
db.stock.updateOne({ _id: "mug" }, { $set: { colour: "red" } })
db.stock.updateMany({ price: { $lt: 10 } }, { $mul: { price: 2 } }).modifiedCount
db.stock.find({}, { qty: 1, price: 1, colour: 1 })
EOT
```

```text
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 1,
  upsertedCount: 0
}
{
  acknowledged: true,
  insertedId: null,
  matchedCount: 1,
  modifiedCount: 0,
  upsertedCount: 0
}
2
[
  { _id: 'mug', qty: 8, price: 16, colour: 'red' },
  { _id: 'pen', qty: 0, price: 4 },
  { _id: 'lamp', qty: 2, price: 30 },
  { _id: 'desk', qty: 1, price: 90 }
]
```

**Проверка:** вторая команда нашла документ (`matchedCount: 1`), но менять было нечего (`modifiedCount: 0`).

## Часть 3. Замена и upsert

```bash
m <<'EOT'
db.stock.replaceOne({ _id: "pen" }, { qty: 7 }).modifiedCount
db.stock.findOne({ _id: "pen" })
db.stock.updateOne({ _id: "cup" }, { $inc: { qty: 1 }, $setOnInsert: { price: 5 } }, { upsert: true }).upsertedCount
db.stock.updateOne({ _id: "cup" }, { $inc: { qty: 1 }, $setOnInsert: { price: 99 } }, { upsert: true }).upsertedCount
db.stock.findOne({ _id: "cup" })
EOT
```

```text
1
{ _id: 'pen', qty: 7 }
1
0
{ _id: 'cup', price: 5, qty: 2 }
```

**Проверка:** `replaceOne` стёр цену. Upsert в первый раз создал документ, во второй только увеличил количество.

## Часть 4. Последний товар

Десять покупателей одновременно берут лампу, а их две. Условие и изменение находятся в одной команде.

```bash
for i in $(seq 1 10); do docker exec mongo-practice mongosh --quiet shop --eval 'db.stock.updateOne({ _id: "lamp", qty: { $gt: 0 } }, { $inc: { qty: -1 } }).modifiedCount ? "sold" : "no stock"' & done | sort | uniq -c; wait
m <<'EOT'
db.stock.findOne({ _id: "lamp" }).qty
EOT
```

```text
      8 no stock
      2 sold
0
```

**Проверка:** продано ровно две, остаток 0, а не отрицательный.

## Часть 5. Взять и вернуть

```bash
m <<'EOT'
db.jobs.insertMany([{ _id: 1, state: "new" }, { _id: 2, state: "new" }]).acknowledged
db.jobs.findOneAndUpdate({ state: "new" }, { $set: { state: "taken" } }, { sort: { _id: 1 }, returnDocument: "after" })
db.jobs.findOneAndUpdate({ state: "new" }, { $set: { state: "taken" } }, { sort: { _id: 1 }, returnDocument: "after" })
db.jobs.findOneAndUpdate({ state: "new" }, { $set: { state: "taken" } })
EOT
```

```text
true
{ _id: 1, state: 'taken' }
{ _id: 2, state: 'taken' }
null
```

## Часть 6. Удаление

```bash
m <<'EOT'
db.stock.countDocuments({ qty: 0 })
db.stock.deleteMany({ qty: 0 }).deletedCount
db.stock.deleteMany({}).deletedCount
show collections
EOT
```

```text
1
1
4
jobs
stock
```

> ⚠️ Проверить: `deleteMany({})` с пустым фильтром удаляет все документы. Сначала выполняют `countDocuments` с тем же фильтром.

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

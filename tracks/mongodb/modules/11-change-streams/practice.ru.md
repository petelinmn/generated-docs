---
title: "Практикум: Change streams"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Change streams

🌐 **Русский** · [English](practice.en.md)

Одна программа следит за заказами, другая их меняет. Слежение прерывается и продолжается с того же места.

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

## Часть 1. Подписка

Наблюдатель работает в фоне и пишет события в файл.

```bash
cat > watch.js <<'EOT'
const pipeline = [{ $match: { operationType: { $in: ["insert", "update"] } } }]
const stream = db.orders.watch(pipeline, { fullDocument: "updateLookup" })
print("watching")
for (let quiet = 0; quiet < 8;) {
  const e = stream.tryNext()
  if (!e) { quiet++; sleep(500); continue }
  quiet = 0
  print(e.operationType, JSON.stringify(e.documentKey), JSON.stringify(e.updateDescription?.updatedFields ?? null), "now:", JSON.stringify(e.fullDocument))
}
EOT
docker cp watch.js mongo-practice:/watch.js 2>/dev/null
docker exec mongo-practice mongosh --quiet shop /watch.js > events.txt &
until grep -q watching events.txt; do sleep 1; done
m <<'EOT'
db.orders.insertOne({ _id: 1, status: "new" }).acknowledged
db.orders.updateOne({ _id: 1 }, { $set: { status: "paid" } }).modifiedCount
db.orders.deleteOne({ _id: 1 }).deletedCount
db.orders.insertOne({ _id: 2, status: "new" }).acknowledged
EOT
wait; cat events.txt
```

```text
true
1
1
true
watching
insert {"_id":1} null now: {"_id":1,"status":"new"}
update {"_id":1} {"status":"paid"} now: {"_id":1,"status":"paid"}
insert {"_id":2} null now: {"_id":2,"status":"new"}
```

**Проверка:** удаление отфильтровано на сервере. Если документ к моменту чтения уже удалён, `fullDocument` равен `null`: `updateLookup` читает текущую версию, а не версию на момент события.

## Часть 2. Продолжить с места

```bash
m <<'EOT'
c = db.orders.watch(); c.disableBlockWarnings(); db.orders.insertOne({ _id: 10 }).acknowledged
token = c.next()._id; db.state.replaceOne({ _id: "watcher" }, { token }, { upsert: true }).upsertedCount
c.close()
db.orders.insertMany([{ _id: 11 }, { _id: 12 }]).acknowledged
c = db.orders.watch([], { resumeAfter: db.state.findOne({ _id: "watcher" }).token }); c.disableBlockWarnings(); [c.next().documentKey, c.next().documentKey]
c.tryNext()
EOT
```

```text
true
1
true
[ { _id: 11 }, { _id: 12 } ]
null
```

**Проверка:** события 11 и 12 произошли, пока никто не слушал, но не пропали: они прочитаны по сохранённому токену.

## Часть 3. Значения до и после

```bash
m <<'EOT'
db.createCollection("prices", { changeStreamPreAndPostImages: { enabled: true } }).ok
db.prices.insertOne({ _id: "mug", price: 8 }).acknowledged
c = db.prices.watch([], { fullDocumentBeforeChange: "required", fullDocument: "required" }); c.disableBlockWarnings(); db.prices.updateOne({ _id: "mug" }, { $set: { price: 9 } }).modifiedCount
e = c.next(); ({ before: e.fullDocumentBeforeChange, after: e.fullDocument })
EOT
```

```text
1
true
1
{ before: { _id: 'mug', price: 8 }, after: { _id: 'mug', price: 9 } }
```

## Часть 4. Только нужные изменения

```bash
m <<'EOT'
c = db.prices.watch([{ $match: { "updateDescription.updatedFields.price": { $gt: 100 } } }]); c.disableBlockWarnings(); db.prices.updateOne({ _id: "mug" }, { $set: { price: 50 } }).modifiedCount
db.prices.updateOne({ _id: "mug" }, { $set: { price: 150 } }).modifiedCount
c.next().updateDescription.updatedFields
EOT
```

```text
1
1
{ price: 150 }
```

## Часть 5. Токен, которому нельзя верить

```bash
m <<'EOT'
try { db.orders.watch([], { resumeAfter: { _data: "00" } }).tryNext() } catch (e) { e.codeName ?? e.message }
db.getSiblingDB("local").oplog.rs.stats().maxSize / 1024 / 1024 > 900
EOT
```

```text
Location50811
true
```

Токен действует, пока событие есть в журнале операций, а тот ограничен по размеру. Если наблюдатель отстал сильнее, данные перечитывают целиком.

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

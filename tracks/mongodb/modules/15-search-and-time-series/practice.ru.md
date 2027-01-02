---
title: "Практикум: Поиск и временные ряды"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Поиск и временные ряды

🌐 **Русский** · [English](practice.en.md)

Показания датчиков хранятся во временном ряде и сравниваются по размеру с обычной коллекцией, а товары ищутся по словам.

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

## Часть 1. Временной ряд

```bash
m <<'EOT'
db.createCollection("temps", { timeseries: { timeField: "ts", metaField: "sensor", granularity: "minutes" } }).ok
rows = Array.from({ length: 30000 }, (_, i) => ({ ts: new Date(Date.UTC(2026, 11, 1) + Math.floor(i / 3) * 60000), sensor: "t" + (i % 3), value: 20 + (i % 7) })); db.temps.insertMany(rows).acknowledged
db.plain.insertMany(rows).acknowledged
db.adminCommand({ fsync: 1 }).ok
({ timeSeriesKB: Math.round(db.temps.stats().storageSize / 1024), plainKB: Math.round(db.plain.stats().storageSize / 1024) })
db.temps.countDocuments()
db.system.buckets.temps.countDocuments() < 300
EOT
```

```text
1
true
true
1
{ timeSeriesKB: 20, plainKB: 496 }
30000
true
```

**Проверка:** те же данные заняли в несколько раз меньше места: сервер складывает измерения одного датчика в общие корзины.

## Часть 2. Среднее по часам

```bash
m <<'EOT'
db.temps.aggregate([{ $match: { sensor: "t1", ts: { $lt: ISODate("2026-12-01T03:00:00Z") } } }, { $group: { _id: { $dateTrunc: { date: "$ts", unit: "hour" } }, avg: { $avg: "$value" }, n: { $sum: 1 } } }, { $sort: { _id: 1 } }])
db.temps.aggregate([{ $match: { sensor: "t1", ts: { $lt: ISODate("2026-12-01T00:04:00Z") } } }, { $setWindowFields: { sortBy: { ts: 1 }, output: { moving: { $avg: "$value", window: { documents: [-2, 0] } } } } }, { $project: { _id: 0, value: 1, moving: { $round: ["$moving", 1] } } }])
EOT
```

```text
[
  {
    _id: ISODate('2026-12-01T00:00:00.000Z'),
    avg: 22.933333333333334,
    n: 60
  },
  {
    _id: ISODate('2026-12-01T01:00:00.000Z'),
    avg: 23.033333333333335,
    n: 60
  },
  {
    _id: ISODate('2026-12-01T02:00:00.000Z'),
    avg: 23.016666666666666,
    n: 60
  }
]
[
  { value: 21, moving: 21 },
  { value: 24, moving: 22.5 },
  { value: 20, moving: 21.7 },
  { value: 23, moving: 22.3 }
]
```

## Часть 3. Пропущенные измерения

```bash
m <<'EOT'
db.gaps.insertMany([{ ts: ISODate("2026-12-01T00:00:00Z"), v: 10 }, { ts: ISODate("2026-12-01T03:00:00Z"), v: 40 }]).acknowledged
db.gaps.aggregate([{ $densify: { field: "ts", range: { step: 1, unit: "hour", bounds: "full" } } }, { $fill: { sortBy: { ts: 1 }, output: { v: { method: "linear" } } } }, { $project: { _id: 0 } }])
EOT
```

```text
true
[
  { ts: ISODate('2026-12-01T00:00:00.000Z'), v: 10 },
  { ts: ISODate('2026-12-01T01:00:00.000Z'), v: 20 },
  { ts: ISODate('2026-12-01T02:00:00.000Z'), v: 30 },
  { ts: ISODate('2026-12-01T03:00:00.000Z'), v: 40 }
]
```

**Проверка:** два пропущенных часа появились, а значения вычислены по прямой.

## Часть 4. Срок хранения

```bash
m <<'EOT'
db.runCommand({ collMod: "temps", expireAfterSeconds: 86400 * 30 }).ok
db.getCollectionInfos({ name: "temps" })[0].options.expireAfterSeconds / 86400 + " days"
EOT
```

```text
1
30 days
```

## Часть 5. Поиск по словам

```bash
m <<'EOT'
db.goods.insertMany([{ _id: 1, title: "Red coffee mug", text: "For coffee and tea" }, { _id: 2, title: "Blue mugs", text: "Two mugs" }, { _id: 3, title: "Desk lamp", text: "Goes well with a mug" }]).acknowledged
db.goods.createIndex({ title: "text", text: "text" }, { weights: { title: 5 } })
db.goods.find({ $text: { $search: "mug" } }, { _id: 0, title: 1, score: { $meta: "textScore" } }).sort({ score: { $meta: "textScore" } })
db.goods.find({ $text: { $search: "mug -red" } }, { _id: 0, title: 1 })
db.goods.find({ $text: { $search: "\"coffee mug\"" } }, { _id: 0, title: 1 })
db.goods.find({ $text: { $search: "cof" } }, { _id: 0, title: 1 })
EOT
```

```text
true
title_text_text_text
[
  { title: 'Blue mugs', score: 4.5 },
  { title: 'Red coffee mug', score: 3.333333333333333 },
  { title: 'Desk lamp', score: 0.6666666666666666 }
]
[ { title: 'Blue mugs' }, { title: 'Desk lamp' } ]
[ { title: 'Red coffee mug' } ]
```

**Проверка:** найдены и `mug`, и `mugs`; слово в названии весит больше. По части слова (`cof`) поиск не работает.

## Часть 6. Второй текстовый индекс

```bash
m <<'EOT'
try { db.goods.createIndex({ text: "text" }) } catch (e) { e.codeName }
EOT
```

```text
IndexOptionsConflict
```

У коллекции может быть только один текстовый индекс, поэтому все нужные поля включают сразу.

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

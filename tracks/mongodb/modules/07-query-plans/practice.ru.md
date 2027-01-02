---
title: "Практикум: Планы запросов"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Планы запросов

🌐 **Русский** · [English](practice.en.md)

План запроса читается снизу вверх, медленный запрос находится профилировщиком и исправляется.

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
db.orders.insertMany(Array.from({ length: 50000 }, (_, i) => ({ _id: i, customer: i % 500, status: i % 97 ? "done" : "open", city: ["Riga", "Oslo", "Bern"][i % 3], total: i % 777 }))).acknowledged
EOT
```

```text
true
```

## Часть 1. Прочитать план

```bash
m <<'EOT'
e = db.orders.find({ customer: 100, status: "open" }).explain("executionStats"); e.queryPlanner.winningPlan.stage
({ found: e.executionStats.nReturned, keys: e.executionStats.totalKeysExamined, docs: e.executionStats.totalDocsExamined })
EOT
```

```text
COLLSCAN
{ found: 1, keys: 0, docs: 50000 }
```

**Проверка:** `COLLSCAN` прочитал все 50 000 документов. Сравнивайте `docs` и `found`: чем ближе числа, тем меньше лишней работы.

## Часть 2. Кандидаты

```bash
m <<'EOT'
db.orders.createIndexes([{ customer: 1 }, { status: 1 }])
e = db.orders.find({ customer: 100, status: "open" }).explain("executionStats"); e.queryPlanner.rejectedPlans.length
JSON.stringify(e.queryPlanner.winningPlan).match(/"indexName":"[^"]*"/)[0]
({ found: e.executionStats.nReturned, docs: e.executionStats.totalDocsExamined })
db.orders.createIndex({ customer: 1, status: 1 })
e = db.orders.find({ customer: 100, status: "open" }).explain("executionStats"); ({ found: e.executionStats.nReturned, docs: e.executionStats.totalDocsExamined })
EOT
```

```text
[ 'customer_1', 'status_1' ]
1
"indexName":"customer_1"
{ found: 1, docs: 100 }
customer_1_status_1
{ found: 1, docs: 1 }
```

Сервер пробует подходящие индексы и оставляет тот, что быстрее дал результат.

## Часть 3. Регулярное выражение

```bash
m <<'EOT'
db.orders.createIndex({ city: 1 })
k = f => db.orders.find(f, { _id: 0, city: 1 }).explain("executionStats").executionStats.totalKeysExamined; k({ city: /^Ri/ })
k({ city: /ga$/ })
EOT
```

```text
city_1
16667
50000
```

**Проверка:** с началом строки прочитана треть ключей, без него — все.

## Часть 4. Найти медленный запрос

```bash
m <<'EOT'
db.setProfilingLevel(1, { slowms: 0 }).ok
db.orders.find({ total: 5 }).itcount()
db.orders.find({ customer: 3 }).itcount()
db.setProfilingLevel(0).ok
db.system.profile.find({ ns: "shop.orders", op: "query" }, { _id: 0, "command.filter": 1, planSummary: 1, docsExamined: 1, nreturned: 1 }).sort({ docsExamined: -1 })
EOT
```

```text
1
65
100
1
[
  {
    command: { filter: { total: 5 } },
    docsExamined: 50000,
    nreturned: 65,
    planSummary: 'COLLSCAN'
  },
  {
    command: { filter: { customer: 3 } },
    docsExamined: 100,
    nreturned: 100,
    planSummary: 'IXSCAN { customer: 1 }'
  }
]
```

**Проверка:** первый в списке запрос по `total` без индекса.

> ⚠️ Проверить: `slowms: 0` записывает каждый запрос и нагружает сервер: на рабочей системе ставят порог, например 100 мс.

## Часть 5. Ненужные индексы

```bash
m <<'EOT'
db.orders.aggregate([{ $indexStats: {} }, { $project: { _id: 0, name: 1, ops: "$accesses.ops" } }, { $sort: { ops: 1, name: 1 } }])
EOT
```

```text
[
  { name: '_id_', ops: Long('0') },
  { name: 'city_1', ops: Long('0') },
  { name: 'customer_1_status_1', ops: Long('0') },
  { name: 'status_1', ops: Long('0') },
  { name: 'customer_1', ops: Long('1') }
]
```

Индекс `customer_1` повторяет начало `customer_1_status_1`, поэтому его можно удалить.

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

---
title: "Практикум: Индексы"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Индексы

🌐 **Русский** · [English](practice.en.md)

Запросы к ста тысячам заказов измеряются до и после индекса: сколько ключей и документов прочитано. Затем видно, когда индекс не помогает.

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
db.orders.insertMany(Array.from({ length: 100000 }, (_, i) => ({ _id: i, customer: i % 1000, status: i % 20 ? "done" : "open", total: (i * 37) % 500, email: "U" + i + "@example.com" }))).acknowledged
EOT
```

```text
true
```

Помощник `s` печатает план: вид чтения, число ключей, документов и найденного.

```bash
cat > s.js <<'EOT'
function stages(p) { return p ? [p.stage, ...stages(p.inputStage)] : [] }
function s(c) { const e = c.explain("executionStats"); const x = e.executionStats; const w = e.queryPlanner.winningPlan; return stages(w.queryPlan ?? w).reverse().join(">") + "  keys=" + x.totalKeysExamined + " docs=" + x.totalDocsExamined + " found=" + x.nReturned }
EOT
docker cp s.js mongo-practice:/s.js 2>/dev/null
```

## Часть 1. До и после

```bash
m <<'EOT'
load("/s.js")
s(db.orders.find({ customer: 7 }))
db.orders.createIndex({ customer: 1 })
s(db.orders.find({ customer: 7 }))
EOT
```

```text
true
COLLSCAN  keys=0 docs=100000 found=100
customer_1
IXSCAN>FETCH  keys=100 docs=100 found=100
```

**Проверка:** вместо ста тысяч документов прочитано сто.

## Часть 2. Составной индекс

```bash
m <<'EOT'
load("/s.js")
s(db.orders.find({ status: "open", total: { $gt: 100 } }).sort({ customer: 1 }).hint({ customer: 1 }))
db.orders.createIndex({ status: 1, total: 1, customer: 1 })
s(db.orders.find({ status: "open", total: { $gt: 100 } }).sort({ customer: 1 }).hint({ status: 1, total: 1, customer: 1 }))
db.orders.createIndex({ status: 1, customer: 1, total: 1 })
s(db.orders.find({ status: "open", total: { $gt: 100 } }).sort({ customer: 1 }).hint({ status: 1, customer: 1, total: 1 }))
EOT
```

```text
true
IXSCAN>FETCH  keys=100000 docs=100000 found=3800
status_1_total_1_customer_1
IXSCAN>SORT>FETCH  keys=3800 docs=3800 found=3800
status_1_customer_1_total_1
IXSCAN>FETCH  keys=3812 docs=3800 found=3800
```

**Проверка:** порядок «равенство, сортировка, диапазон» убрал отдельную сортировку (`SORT`): индекс уже отдаёт нужный порядок.

## Часть 3. Ответ из индекса

```bash
m <<'EOT'
load("/s.js")
s(db.orders.find({ customer: 7 }, { _id: 0, customer: 1 }))
s(db.orders.find({ total: 100 }))
EOT
```

```text
true
IXSCAN>PROJECTION_COVERED  keys=100 docs=0 found=100
COLLSCAN  keys=0 docs=100000 found=200
```

**Проверка:** в первом запросе `docs=0`: документы не читались. Второй запрос индексом не пользуется: `total` не стоит первым ни в одном индексе.

## Часть 4. Часть документов и регистр

```bash
m <<'EOT'
load("/s.js")
db.orders.createIndex({ total: 1 }, { name: "open_total", partialFilterExpression: { status: "open" } })
s(db.orders.find({ status: "open", total: 100 }).hint("open_total"))
db.orders.createIndex({ email: 1 }, { name: "email_ci", unique: true, collation: { locale: "en", strength: 2 } })
s(db.orders.find({ email: "u5@example.com" }))
s(db.orders.find({ email: "u5@example.com" }).collation({ locale: "en", strength: 2 }))
db.orders.insertOne({ _id: -1, email: "U5@EXAMPLE.COM" })
EOT
```

```text
true
open_total
IXSCAN>FETCH  keys=200 docs=200 found=200
email_ci
COLLSCAN  keys=0 docs=100000 found=0
EXPRESS_IXSCAN  keys=1 docs=1 found=1
MongoServerError: E11000 duplicate key error collection: shop.orders index: email_ci collation: { locale: "en", caseLevel: false, caseFirst: "off", strength: 2,…
```

**Проверка:** поиск без учёта регистра работает по индексу, только если запрос указывает ту же `collation`.

## Часть 5. Размер и лишние индексы

```bash
m <<'EOT'
db.orders.find({ customer: 7 }).itcount() + db.orders.find({ customer: 8 }).itcount()
Object.entries(db.orders.stats().indexSizes).map(([k, v]) => k + " " + Math.round(v / 1024) + " KB")
db.orders.aggregate([{ $indexStats: {} }, { $project: { _id: 0, name: 1, ops: "$accesses.ops" } }, { $sort: { name: 1 } }])
db.orders.hideIndex("status_1_total_1_customer_1").ok
db.orders.dropIndex("status_1_total_1_customer_1").ok
EOT
```

```text
200
[
  '_id_ 4 KB',
  'customer_1 556 KB',
  'status_1_total_1_customer_1 1076 KB',
  'status_1_customer_1_total_1 1068 KB',
  'open_total 44 KB',
  'email_ci 2716 KB'
]
[
  { name: '_id_', ops: Long('0') },
  { name: 'customer_1', ops: Long('2') },
  { name: 'email_ci', ops: Long('0') },
  { name: 'open_total', ops: Long('0') },
  { name: 'status_1_customer_1_total_1', ops: Long('0') },
  { name: 'status_1_total_1_customer_1', ops: Long('0') }
]
1
1
```

Запросы из `explain` счётчик `ops` не увеличивают, поэтому у `customer_1` два обращения, у остальных ни одного. Скрытый индекс обновляется, но запросам не виден: так проверяют, что он не нужен, прежде чем удалить.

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

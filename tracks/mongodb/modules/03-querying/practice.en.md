---
title: "Practicum: Querying"
lang: en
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

# Practicum: Querying

🌐 [Русский](practice.ru.md) · **English**

Orders are searched by conditions, arrays and missing fields, and the list is read in pages.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and a bash terminal (Git Bash on Windows) are needed. The server is a replica set of one node. The `m` function passes commands to the `mongosh` shell and removes its prompt, so only the result is seen. The same can be typed by hand: `docker exec -it mongo-practice mongosh shop`.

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

## Part 1. Conditions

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

## Part 2. No field and null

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

**Check:** `note: null` finds both a missing field and an explicit `null`. `$type` tells them apart.

## Part 3. An array of objects

Orders with at least three mugs are needed.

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

**Check:** the first query also returned order 1: it has one mug, and nine is the number of pens. `$elemMatch` requires one element to meet both conditions.

## Part 4. Sorting and pages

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

**Check:** the second page continues from the last document read instead of counting a skip. `_id` in the sort separates equal totals.

## Part 5. The price of skipping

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

**Check:** `skip` walked through forty thousand keys, continuing by key took ten.

## Part 6. A cursor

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

The server sends the answer in batches, and the cursor asks for the next one while reading.

## Cleaning up

```bash
docker rm -f -v mongo-practice
```

```text
mongo-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)

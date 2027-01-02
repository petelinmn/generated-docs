---
title: "Practicum: Aggregation pipeline"
lang: en
track: mongodb
kind: module
doc: practice
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: Aggregation pipeline

🌐 [Русский](practice.ru.md) · **English**

A sales report is built one stage at a time, and the intermediate result is seen after each one.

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
db.orders.insertMany([{ _id: 1, day: 1, region: "north", customer: 1, lines: [{ sku: "mug", qty: 2, price: 8 }, { sku: "pen", qty: 5, price: 2 }] }, { _id: 2, day: 1, region: "south", customer: 2, lines: [{ sku: "lamp", qty: 1, price: 30 }] }, { _id: 3, day: 2, region: "north", customer: 1, lines: [{ sku: "mug", qty: 1, price: 8 }] }, { _id: 4, day: 3, region: "north", customer: 9, lines: [] }]).acknowledged
db.customers.insertMany([{ _id: 1, name: "Ann" }, { _id: 2, name: "Bob" }]).acknowledged
EOT
```

```text
true
true
```

## Part 1. Stage by stage

```bash
m <<'EOT'
db.orders.aggregate([{ $match: { region: "north" } }, { $unwind: "$lines" }, { $project: { sku: "$lines.sku", sum: { $multiply: ["$lines.qty", "$lines.price"] } } }])
db.orders.aggregate([{ $unwind: "$lines" }, { $group: { _id: "$lines.sku", sold: { $sum: "$lines.qty" }, revenue: { $sum: { $multiply: ["$lines.qty", "$lines.price"] } } } }, { $sort: { revenue: -1, _id: 1 } }])
EOT
```

```text
[
  { _id: 1, sku: 'mug', sum: 16 },
  { _id: 1, sku: 'pen', sum: 10 },
  { _id: 3, sku: 'mug', sum: 8 }
]
[
  { _id: 'lamp', sold: 1, revenue: 30 },
  { _id: 'mug', sold: 3, revenue: 24 },
  { _id: 'pen', sold: 5, revenue: 10 }
]
```

**Check:** `$unwind` turned order 1 into two rows, one per product.

## Part 2. An empty array

```bash
m <<'EOT'
db.orders.aggregate([{ $unwind: "$lines" }, { $group: { _id: "$_id" } }, { $count: "orders" }])
db.orders.aggregate([{ $unwind: { path: "$lines", preserveNullAndEmptyArrays: true } }, { $group: { _id: "$_id" } }, { $count: "orders" }])
EOT
```

```text
[ { orders: 3 } ]
[ { orders: 4 } ]
```

**Check:** a plain `$unwind` silently lost order 4.

## Part 3. Order total and the name

```bash
m <<'EOT'
db.orders.aggregate([{ $set: { total: { $sum: { $map: { input: "$lines", in: { $multiply: ["$$this.qty", "$$this.price"] } } } } } }, { $lookup: { from: "customers", localField: "customer", foreignField: "_id", as: "c" } }, { $project: { total: 1, name: { $ifNull: [{ $first: "$c.name" }, "unknown"] } } }, { $sort: { _id: 1 } }])
EOT
```

```text
[
  { _id: 1, total: 26, name: 'Ann' },
  { _id: 2, total: 30, name: 'Bob' },
  { _id: 3, total: 8, name: 'Ann' },
  { _id: 4, total: 0, name: 'unknown' }
]
```

## Part 4. Several reports at once

```bash
m <<'EOT'
db.orders.aggregate([{ $facet: { byRegion: [{ $sortByCount: "$region" }], days: [{ $group: { _id: "$day" } }, { $count: "n" }] } }])
EOT
```

```text
[
  {
    byRegion: [ { _id: 'north', count: 3 }, { _id: 'south', count: 1 } ],
    days: [ { n: 3 } ]
  }
]
```

## Part 5. A running total

```bash
m <<'EOT'
db.daily.insertMany([{ day: 1, sum: 56 }, { day: 2, sum: 8 }, { day: 3, sum: 20 }]).acknowledged
db.daily.aggregate([{ $setWindowFields: { sortBy: { day: 1 }, output: { running: { $sum: "$sum", window: { documents: ["unbounded", "current"] } }, previous: { $shift: { output: "$sum", by: -1 } } } } }, { $unset: "_id" }])
EOT
```

```text
true
[
  { day: 1, sum: 56, running: 56, previous: null },
  { day: 2, sum: 8, running: 64, previous: 56 },
  { day: 3, sum: 20, running: 84, previous: 8 }
]
```

## Part 6. Saving the report

```bash
m <<'EOT'
db.orders.aggregate([{ $unwind: "$lines" }, { $group: { _id: "$lines.sku", sold: { $sum: "$lines.qty" } } }, { $merge: { into: "report", whenMatched: "replace" } }])
db.report.find().sort({ _id: 1 })
db.orders.insertOne({ _id: 5, region: "south", lines: [{ sku: "mug", qty: 10, price: 8 }] }).acknowledged
db.report.findOne({ _id: "mug" })
EOT
```

```text
[
  { _id: 'lamp', sold: 1 },
  { _id: 'mug', sold: 3 },
  { _id: 'pen', sold: 5 }
]
true
{ _id: 'mug', sold: 3 }
```

**Check:** the report keeps the old number: `$merge` saves the result but does not update it by itself. Run the pipeline again on a schedule.

## Part 7. The filter goes first

```bash
m <<'EOT'
db.orders.createIndex({ region: 1 })
JSON.stringify(db.orders.explain().aggregate([{ $match: { region: "north" } }, { $count: "n" }])).includes("region_1")
JSON.stringify(db.orders.explain().aggregate([{ $group: { _id: "$region", n: { $sum: 1 } } }, { $match: { n: { $gt: 1 } } }])).includes("region_1")
EOT
```

```text
region_1
true
false
```

**Check:** only the pipeline that starts with a `$match` on the indexed field uses the index.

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

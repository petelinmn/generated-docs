---
title: "Practicum: Data modeling"
lang: en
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

# Practicum: Data modeling

🌐 [Русский](practice.ru.md) · **English**

The same shop is stored with embedding and with references, and the cost of reading and changing is compared. Then techniques for growing data are applied.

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

## Part 1. Embedding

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

**Check:** one read was enough for the whole order. The price is copied: a later catalogue change will not alter the old order.

## Part 2. A reference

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

**Check:** order 3 has no name: the reference leads nowhere, and the database does not check it.

## Part 3. The price of duplication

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

**Check:** the name copied into documents had to be changed in a hundred places, the referenced name in one.

## Part 4. A growing array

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

**Check:** the product holds only the three latest reviews and a ready counter, all fifty are stored separately.

## Part 5. Buckets

Sensor readings are collected into one document per hour instead of one per measurement.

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

**Check:** three hundred readings took five documents, and the average is computed without reading the values themselves.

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

---
title: "Practicum: The document model"
lang: en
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

# Practicum: The document model

🌐 [Русский](practice.ru.md) · **English**

The first documents are written and read, and then it becomes clear what happens when one field holds values of different types.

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

## Part 1. The first document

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

**Check:** the collection appeared on the first write, and the documents have different fields.

## Part 2. Nested fields and arrays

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

## Part 3. The document id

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

**Check:** an `ObjectId` contains the creation time; a repeated `_id` is refused with the `E11000` error.

## Part 4. Types matter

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

**Check:** the string `"10"` was not found when searching by a number and did not enter the sum, and there was no error.

## Part 5. Money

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

**Check:** after the type is fixed the sum is 30.

## Part 6. The size limit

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

A document cannot be larger than 16 MB. That is why arrays that grow without a limit go to a separate collection.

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

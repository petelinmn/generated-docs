---
title: "Practicum: CRUD"
lang: en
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

# Practicum: CRUD

🌐 [Русский](practice.ru.md) · **English**

Stock is written, changed and deleted. A separate part shows how not to sell the same item twice.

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

## Part 1. Inserting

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

**Check:** `mug` already exists, so the error code is 11000. In the ordered mode nothing was inserted after it, in the unordered mode `desk` was added.

## Part 2. Updating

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

**Check:** the second command found the document (`matchedCount: 1`) but there was nothing to change (`modifiedCount: 0`).

## Part 3. Replacing and upsert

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

**Check:** `replaceOne` wiped the price. The upsert created the document the first time and only increased the quantity the second time.

## Part 4. The last item

Ten buyers take a lamp at the same time, and there are two lamps. The condition and the change are in one command.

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

**Check:** exactly two were sold, and the stock is 0, not negative.

## Part 5. Take and return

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

## Part 6. Deleting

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

> ⚠️ Verify: `deleteMany({})` with an empty filter removes all documents. Run `countDocuments` with the same filter first.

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

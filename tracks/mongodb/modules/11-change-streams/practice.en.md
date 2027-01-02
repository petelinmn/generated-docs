---
title: "Practicum: Change streams"
lang: en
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

# Practicum: Change streams

🌐 [Русский](practice.ru.md) · **English**

One program watches orders while another changes them. Watching is interrupted and continues from the same place.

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

## Part 1. A subscription

The watcher runs in the background and writes events to a file.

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

**Check:** the deletion was filtered on the server. If the document is already deleted when it is looked up, `fullDocument` is `null`: `updateLookup` reads the current version, not the version at the time of the event.

## Part 2. Continuing from a place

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

**Check:** events 11 and 12 happened while nobody was listening but were not lost: they were read using the saved token.

## Part 3. Values before and after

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

## Part 4. Only the needed changes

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

## Part 5. A token that no longer works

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

A token works while the event is in the operation log, and the log is limited in size. If the watcher fell further behind, the data is read again in full.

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

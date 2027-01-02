---
title: "Practicum: Transactions and consistency"
lang: en
track: mongodb
kind: module
doc: practice
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: Transactions and consistency

🌐 [Русский](practice.ru.md) · **English**

A money transfer first breaks in the middle, then is done in a transaction. Two transactions collide, and it shows which one loses.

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
db.acc.insertMany([{ _id: "A", sum: 100 }, { _id: "B", sum: 0 }]).acknowledged
EOT
```

```text
true
```

## Part 1. A failure without a transaction

```bash
m <<'EOT'
db.acc.updateOne({ _id: "A" }, { $inc: { sum: -30 } }).modifiedCount; throw new Error("crash before the second write")
db.acc.find()
EOT
```

```text
Error: crash before the second write
[ { _id: 'A', sum: 70 }, { _id: 'B', sum: 0 } ]
```

**Check:** 30 were taken away and arrived nowhere.

## Part 2. A transaction

```bash
m <<'EOT'
db.acc.updateOne({ _id: "A" }, { $set: { sum: 100 } }).modifiedCount
s = db.getMongo().startSession(); a = s.getDatabase("shop").acc; s.startTransaction()
a.updateOne({ _id: "A" }, { $inc: { sum: -30 } }).modifiedCount
"outside: " + db.acc.findOne({ _id: "A" }).sum + ", inside: " + a.findOne({ _id: "A" }).sum
s.abortTransaction()
db.acc.find()
s.startTransaction(); a.updateOne({ _id: "A" }, { $inc: { sum: -30 } }); a.updateOne({ _id: "B" }, { $inc: { sum: 30 } }); s.commitTransaction()
db.acc.find()
EOT
```

```text
1
1
outside: 100, inside: 70
[ { _id: 'A', sum: 100 }, { _id: 'B', sum: 0 } ]
[ { _id: 'A', sum: 70 }, { _id: 'B', sum: 30 } ]
```

**Check:** before the commit the change is seen only inside the session; the abort brought back 100, the commit changed both records.

## Part 3. A conflict

```bash
m <<'EOT'
s1 = db.getMongo().startSession(); s1.startTransaction(); s1.getDatabase("shop").acc.updateOne({ _id: "A" }, { $inc: { sum: 1 } }).modifiedCount
s2 = db.getMongo().startSession(); s2.startTransaction(); try { s2.getDatabase("shop").acc.updateOne({ _id: "A" }, { $inc: { sum: 1 } }) } catch (e) { e.codeName + " " + e.errorLabels }
s1.commitTransaction()
EOT
```

```text
1
WriteConflict TransientTransactionError
```

**Check:** the second transaction does not wait and gets `WriteConflict` at once. The `TransientTransactionError` label means it can be retried as a whole.

## Part 4. Retrying

```bash
m <<'EOT'
s = db.getMongo().startSession(); tries = 0
s.withTransaction(() => { tries++; const a = s.getDatabase("shop").acc; a.findOne({ _id: "A" }); if (tries === 1) { db.acc.updateOne({ _id: "A" }, { $inc: { sum: 5 } }) }; a.updateOne({ _id: "A" }, { $inc: { sum: 1 } }) }); tries
db.acc.findOne({ _id: "A" })
EOT
```

```text
0
2
{ _id: 'A', sum: 77 }
```

**Check:** `withTransaction` ran the function twice, and both changes are kept. So it must contain no actions such as sending an email.

## Part 5. A snapshot

```bash
m <<'EOT'
s = db.getMongo().startSession(); s.startTransaction({ readConcern: { level: "snapshot" } }); s.getDatabase("shop").acc.findOne({ _id: "B" }).sum
db.acc.updateOne({ _id: "B" }, { $set: { sum: 999 } }).modifiedCount
s.getDatabase("shop").acc.findOne({ _id: "B" }).sum
s.commitTransaction(); db.acc.findOne({ _id: "B" }).sum
EOT
```

```text
30
1
30
999
```

**Check:** inside the transaction the value did not change, although outside it is already different.

## Part 6. Write confirmation

```bash
m <<'EOT'
try { db.acc.insertOne({ _id: "C" }, { writeConcern: { w: 3, wtimeout: 1000 } }) } catch (e) { e.codeName + ": " + e.message }
db.acc.countDocuments({ _id: "C" })
EOT
```

```text
UnsatisfiableWriteConcern: Not enough data-bearing nodes
1
```

**Check:** there is one node, while three must confirm. The server reported an error, but the document is written: a confirmation error does not undo the write.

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

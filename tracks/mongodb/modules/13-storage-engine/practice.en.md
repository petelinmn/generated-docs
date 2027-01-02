---
title: "Practicum: The storage engine"
lang: en
track: mongodb
kind: module
doc: practice
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: The storage engine

🌐 [Русский](practice.ru.md) · **English**

It is measured how much disk space data and indexes take, how compression works and what happens to the space after deletion.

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

## Part 1. Compression

```bash
m <<'EOT'
for (const c of ["none", "snappy", "zstd"]) { db.createCollection("t_" + c, { storageEngine: { wiredTiger: { configString: "block_compressor=" + c } } }); db["t_" + c].insertMany(Array.from({ length: 30000 }, (_, i) => ({ _id: i, text: "Order " + i + " was paid and sent to the customer in city " + (i % 50) + ". ".repeat(3) + "Thank you for your order." }))) }; "done"
db.adminCommand({ fsync: 1 }).ok
["none", "snappy", "zstd"].map(c => { const s = db["t_" + c].stats(); return c + ": data " + Math.round(s.size / 1024) + " KB, on disk " + Math.round(s.storageSize / 1024) + " KB" })
EOT
```

```text
done
1
[
  'none: data 3265 KB, on disk 3872 KB',
  'snappy: data 3265 KB, on disk 548 KB',
  'zstd: data 3265 KB, on disk 280 KB'
]
```

**Check:** the data volume is the same, the disk space differs several times. `snappy` is the default, `zstd` compresses more at the cost of CPU.

## Part 2. The cache

```bash
m <<'EOT'
w = db.serverStatus().wiredTiger.cache; ({ maxMB: Math.round(w["maximum bytes configured"] / 1048576), usedMB: Math.round(w["bytes currently in the cache"] / 1048576) })
before = w["pages read into cache"]; db.t_zstd.find().itcount()
db.serverStatus().wiredTiger.cache["pages read into cache"] - before
EOT
docker restart mongo-practice >/dev/null; until docker exec mongo-practice mongosh --quiet --eval 'db.hello().isWritablePrimary' 2>/dev/null | grep -q true; do sleep 1; done
m <<'EOT'
c = () => db.serverStatus().wiredTiger.cache["pages read into cache"]; a = c(); db.t_zstd.find().itcount(); b = c(); db.t_zstd.find().itcount(); d = c(); ({ firstRead: b - a, secondRead: d - b })
EOT
```

```text
{ maxMB: 15453, usedMB: 52 }
30000
0
{ firstRead: 69, secondRead: 0 }
```

**Check:** after the restart the cache is empty, and the first read took pages from the disk. The second needed no disk.

## Part 3. Space for indexes

```bash
m <<'EOT'
db.ids.insertMany(Array.from({ length: 50000 }, (_, i) => ({ _id: i, seq: i, rnd: UUID() }))).acknowledged
db.ids.createIndexes([{ seq: 1 }, { rnd: 1 }])
db.adminCommand({ fsync: 1 }).ok
Object.entries(db.ids.stats().indexSizes).map(([k, v]) => k + " " + Math.round(v / 1024) + " KB")
EOT
```

```text
true
[ 'seq_1', 'rnd_1' ]
1
[ '_id_ 1264 KB', 'seq_1 472 KB', 'rnd_1 1160 KB' ]
```

**Check:** the index over random UUIDs is more than twice as large as the one over numbers. The `_id` index is large too: it grew along with the inserts instead of being built at once from sorted data.

## Part 4. Space after deletion

By default the server keeps old versions for five more minutes for snapshot reads. The window is set to zero for the experiment.

```bash
m <<'EOT'
db.adminCommand({ setParameter: 1, minSnapshotHistoryWindowInSeconds: 0 }).ok
size = () => { db.adminCommand({ fsync: 1 }); const s = db.t_none.stats(); return { onDiskKB: Math.round(s.storageSize / 1024), reusableKB: Math.round(s.wiredTiger["block-manager"]["file bytes available for reuse"] / 1024) } }; size()
db.t_none.deleteMany({ _id: { $gte: 1000 } }).deletedCount
size()
db.runCommand({ compact: "t_none", force: true, freeSpaceTargetMB: 1 }).ok
size()
EOT
```

```text
1
{ onDiskKB: 3872, reusableKB: 0 }
29000
{ onDiskKB: 3900, reusableKB: 3756 }
1
{ onDiskKB: 156, reusableKB: 12 }
```

**Check:** deletion left the file large, the space is only marked as free. `compact` gave it back to the system.

## Part 5. Write durability

```bash
m <<'EOT'
db.crash.insertOne({ _id: "journaled" }, { writeConcern: { w: 1, j: true } }).acknowledged
EOT
docker kill mongo-practice >/dev/null; docker start mongo-practice >/dev/null
until docker exec mongo-practice mongosh --quiet --eval 'db.hello().isWritablePrimary' 2>/dev/null | grep -q true; do sleep 1; done
m <<'EOT'
db.crash.find()
EOT
docker logs mongo-practice 2>&1 | grep -oE 'Detected unclean shutdown' | tail -1
```

```text
true
[ { _id: 'journaled' } ]
Detected unclean shutdown
```

**Check:** the server was killed, but the write with `j: true` was restored from the journal.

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

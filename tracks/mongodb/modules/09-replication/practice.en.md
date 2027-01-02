---
title: "Practicum: Replication"
lang: en
track: mongodb
kind: module
doc: practice
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: Replication

🌐 [Русский](practice.ru.md) · **English**

A set of three nodes survives the failure of the primary: the others elect a new one, and the returned node catches up by itself.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and a bash terminal (Git Bash on Windows) are needed. The `on` function runs commands on a chosen node, `state` shows the roles.

```bash
docker network create mongo-net >/dev/null
for n in rs1 rs2 rs3; do docker run -d --name $n --hostname $n --network mongo-net mongo:8 --replSet demo --bind_ip_all >/dev/null; done
on() { docker exec $1 mongosh --quiet shop --eval "$2"; }
state() { on $1 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr).join("\n")'; }
for n in rs1 rs2 rs3; do until on $n 1 >/dev/null 2>&1; do sleep 1; done; done
on rs1 'rs.initiate({ _id: "demo", settings: { electionTimeoutMillis: 3000 }, members: [{ _id: 0, host: "rs1", priority: 2 }, { _id: 1, host: "rs2" }, { _id: 2, host: "rs3" }] }).ok'
until state rs1 | grep -c -E 'PRIMARY|SECONDARY' | grep -q 3; do sleep 1; done; until on rs1 'db.hello().isWritablePrimary' | grep -q true; do sleep 1; done
state rs1
```

```text
1
rs1 PRIMARY
rs2 SECONDARY
rs3 SECONDARY
```

## Part 1. Writing and reading

```bash
on rs1 'db.orders.insertOne({ _id: 1 }, { writeConcern: { w: 3 } }).acknowledged'
on rs2 'db.getMongo().setReadPref("secondary"); db.orders.find().toArray()'
on rs2 'try { db.orders.insertOne({ _id: 2 }) } catch (e) { e.codeName }'
```

```text
true
[ { _id: 1 } ]
NotWritablePrimary
```

**Check:** reading from a secondary is allowed, writing goes only to the primary.

## Part 2. The operation log

```bash
on rs1 'db.orders.updateOne({ _id: 1 }, { $inc: { n: 5 } }).modifiedCount'
on rs1 'db.getSiblingDB("local").oplog.rs.find({ ns: "shop.orders" }, { _id: 0, op: 1, o: 1 }).sort({ $natural: -1 }).limit(1).toArray()'
```

```text
1
[
  {
    op: 'u',
    o: { '$v': 2, diff: { i: { n: 5 } } }
  }
]
```

**Check:** the log has the final value `n: 5` rather than `$inc`: applying the record again does no harm.

## Part 3. The primary fails

```bash
docker kill rs1 >/dev/null
until state rs2 | grep PRIMARY; do sleep 1; done
P=$(on rs2 'db.hello().primary.split(":")[0]')
[ "$P" = rs2 ] && S=rs3 || S=rs2
on $P 'db.orders.insertOne({ _id: 2 }, { writeConcern: { w: "majority" } }).acknowledged'
state $P
```

```text
rs3 PRIMARY
true
rs1 (not reachable/healthy)
rs2 SECONDARY
rs3 PRIMARY
```

**Check:** a new primary was elected within seconds, and a majority write succeeds: two nodes of three are working.

## Part 4. Without a majority

```bash
docker kill $S >/dev/null
until [ "$(on $P 'db.hello().isWritablePrimary')" = false ]; do sleep 1; done
on $P 'try { db.orders.insertOne({ _id: 3 }) } catch (e) { e.codeName }'
on $P 'db.getMongo().setReadPref("secondaryPreferred"); db.orders.countDocuments()'
```

```text
NotWritablePrimary
2
```

**Check:** the last node gave up the primary role by itself. It can be read from but not written to.

## Part 5. The return

```bash
docker start rs1 $S >/dev/null
until [ "$(on rs1 'db.hello().isWritablePrimary' 2>/dev/null)" = true ]; do sleep 1; done
until [ "$(state rs1 | grep -c SECONDARY)" = 2 ]; do sleep 1; done
state rs1; on rs1 'db.orders.find().toArray()'
on rs1 'rs.status().members.map(m => m.name.split(":")[0] + " lag " + Math.round((rs.status().members.find(x => x.stateStr === "PRIMARY").optimeDate - m.optimeDate) / 1000) + " s").join("\n")'
```

```text
rs1 PRIMARY
rs2 SECONDARY
rs3 SECONDARY
[ { _id: 1, n: 5 }, { _id: 2 } ]
rs1 lag 0 s
rs2 lag 0 s
rs3 lag 0 s
```

**Check:** `rs1` caught up with what it missed (document 2) and became primary again: its priority is 2.

## Part 6. Changing the primary without a failure

```bash
on rs1 'rs.stepDown(30).ok' | tail -1
until state rs2 | grep PRIMARY; do sleep 1; done
```

```text
1
rs2 PRIMARY
```

This is how the primary is switched before maintenance.

## Cleaning up

```bash
docker rm -f -v rs1 rs2 rs3
docker network rm mongo-net
```

```text
rs1
rs2
rs3
mongo-net
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)

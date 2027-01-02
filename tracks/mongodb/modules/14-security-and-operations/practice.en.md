---
title: "Practicum: Security and operations"
lang: en
track: mongodb
kind: module
doc: practice
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: Security and operations

🌐 [Русский](practice.ru.md) · **English**

A server with a password, a user with limited rights, a backup and a restore after a deletion.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and a bash terminal (Git Bash on Windows) are needed. The passwords here are for learning.

```bash
docker run -d --name mongo-practice -e MONGO_INITDB_ROOT_USERNAME=root -e MONGO_INITDB_ROOT_PASSWORD=learn-root mongo:8 >/dev/null
as() { docker exec -i mongo-practice mongosh --quiet "mongodb://$1@127.0.0.1/shop?authSource=admin" --eval "$2" 2>&1; }
ROOT=root:learn-root
until as $ROOT 'db.adminCommand("ping").ok' | grep -x 1; do sleep 1; done
```

```text
1
```

## Part 1. Without a password

```bash
docker exec mongo-practice mongosh --quiet shop --eval 'try { db.orders.find().toArray() } catch (e) { e.codeName }'
as root:wrong 1
```

```text
Unauthorized
MongoServerError: Authentication failed.
```

**Check:** connecting without a password is possible, running a query is not.

## Part 2. A user with rights

```bash
as $ROOT 'db.orders.insertMany([{ _id: 1, total: 10 }, { _id: 2, total: 20 }]).acknowledged'
as $ROOT 'db.getSiblingDB("admin").createUser({ user: "report", pwd: "learn-report", roles: [{ role: "read", db: "shop" }] }).ok'
R=report:learn-report
as $R 'db.orders.countDocuments()'
as $R 'try { db.orders.insertOne({ _id: 3 }) } catch (e) { e.codeName }'
as $R 'try { db.getSiblingDB("other").x.find().toArray() } catch (e) { e.codeName }'
```

```text
true
1
2
Unauthorized
Unauthorized
```

**Check:** reading is allowed, writing and another database are not.

## Part 3. A custom role

```bash
as $ROOT 'db.getSiblingDB("admin").createRole({ role: "orderWriter", privileges: [{ resource: { db: "shop", collection: "orders" }, actions: ["find", "insert"] }], roles: [] }).ok'
as $ROOT 'db.getSiblingDB("admin").createUser({ user: "app", pwd: "learn-app", roles: ["orderWriter"] }).ok'
A=app:learn-app
as $A 'db.orders.insertOne({ _id: 3, total: 30 }).acknowledged'
as $A 'try { db.orders.deleteOne({ _id: 3 }) } catch (e) { e.codeName }'
as $A 'try { db.customers.find().toArray() } catch (e) { e.codeName }'
```

```text
1
1
true
Unauthorized
Unauthorized
```

**Check:** the application can add orders but cannot delete them or read other collections.

## Part 4. A backup

```bash
docker exec mongo-practice mongodump --quiet --uri "mongodb://$ROOT@127.0.0.1/shop?authSource=admin" --archive=/tmp/shop.gz --gzip && MSYS_NO_PATHCONV=1 docker exec mongo-practice sh -c 'test -s /tmp/shop.gz && echo saved'
as $ROOT 'db.orders.deleteMany({}).deletedCount'      # DANGER: all orders are removed
docker exec mongo-practice mongorestore --uri "mongodb://$ROOT@127.0.0.1/?authSource=admin" --archive=/tmp/shop.gz --gzip --nsFrom 'shop.*' --nsTo 'check.*' 2>&1 | grep -oE '[0-9]+ document\(s\) restored.*'
as $ROOT 'db.getSiblingDB("check").orders.countDocuments()'
docker exec mongo-practice mongorestore --uri "mongodb://$ROOT@127.0.0.1/?authSource=admin" --archive=/tmp/shop.gz --gzip --drop 2>&1 | grep -oE '[0-9]+ document\(s\) restored.*'
as $ROOT 'db.orders.countDocuments()'
```

```text
saved
3
3 document(s) restored successfully. 0 document(s) failed to restore.
3
3 document(s) restored successfully. 0 document(s) failed to restore.
3
```

**Check:** the backup was first checked in a separate `check` database, then restored in place.

## Part 5. What is happening on the server

```bash
as $ROOT 'db.slow.insertMany(Array.from({ length: 200 }, (_, i) => ({ _id: i }))).acknowledged'
as $ROOT 'try { db.slow.find({ $where: "sleep(100) || true" }).itcount() } catch (e) { e.codeName }' &
sleep 3
as $ROOT 'op = db.currentOp({ ns: "shop.slow", op: "query" }).inprog[0]; print(op.command.find, op.planSummary); db.killOp(op.opid).ok'
wait
```

```text
true
slow COLLSCAN
1
Interrupted
```

**Check:** the long query was found with `currentOp` and stopped: it ended with the `Interrupted` error.

## Part 6. Metrics

```bash
as $ROOT 's = db.serverStatus(); ({ connections: s.connections.current > 0, opcounters: Object.keys(s.opcounters), memMB: s.mem.resident > 0 })'
docker exec mongo-practice mongostat --quiet --uri "mongodb://$ROOT@127.0.0.1/?authSource=admin" -n 2 -o 'insert,query,conn,res' 2>&1
```

```text
{
  connections: true,
  opcounters: [ 'insert', 'query', 'update', 'delete', 'getmore', 'command' ],
  memMB: true
}
insert query conn  res
    *0    *0    3 203M
    *0    *0    3 203M
```

## Part 7. Revoking access

```bash
as $ROOT 'db.getSiblingDB("admin").revokeRolesFromUser("report", [{ role: "read", db: "shop" }]).ok'
as $R 'try { db.orders.countDocuments() } catch (e) { e.codeName }'
as $ROOT 'db.getSiblingDB("admin").dropUser("report").ok'
```

```text
1
Unauthorized
1
```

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

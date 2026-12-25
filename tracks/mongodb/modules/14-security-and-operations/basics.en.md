---
title: "Security and operations: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Security and operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Replication](../09-replication/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 09](../09-replication/basics.en.md) a replica set protected from a node failure and in [module 13](../13-storage-engine/basics.en.md) data lay on disk. The question remains who can work with it and how to bring it back after a mistake. By the end of the module the reader can:

- switch authentication on and create users with roles;
- limit rights with a custom role following the principle of least privilege;
- make a backup and check the restore.

## The model: a pass and rights in a building

Security splits into three questions. **Authentication** is who you are: a login by name and password, like a pass at the entrance. **Authorization** is what you may do: **roles** determine which actions are allowed in which database and collection, like admission to different rooms of the building. **Protection of channels and data** is encryption of connections (TLS) and of data on disk. A separate topic of operation is **backups**: replication does not protect against a human mistake because an accidental deletion is copied to all nodes. So copies that can be restored and a regular check of the restore are needed.

```mermaid
flowchart LR
  U["client"] -->|"login + password"| A["authentication"]
  A --> R["roles: read, readWrite, custom"]
  R --> D["databases and collections"]
  D -.->|"mongodump"| B["backup archive"]
```

## Preparation

Security is checked on a separate container with authentication switched on (the variables `MONGO_INITDB_ROOT_*` switch it on and create an administrator). The container is disposable and is removed after the work. Passwords in the examples are replaced with `<password>`; in real projects they come from a secrets manager and not from code.

```bash
docker run -d --name learn-mongo-auth -e MONGO_INITDB_ROOT_USERNAME=root -e MONGO_INITDB_ROOT_PASSWORD=<password> mongo:8
docker exec -it learn-mongo-auth mongosh -u root -p <password> --authenticationDatabase admin
docker rm -f learn-mongo-auth
```

## Without credentials

```javascript
// server: docker run -e MONGO_INITDB_ROOT_USERNAME=root -e MONGO_INITDB_ROOT_PASSWORD=<password> mongo:8
// the shell is connected without credentials
try { db.orders.find().toArray() } catch (e) { print(e.codeName) }
```

```text
Unauthorized
```

The image with `MONGO_INITDB_ROOT_*` variables switches authentication on. Without it anyone who reaches the port reads everything.

## Users and roles

```javascript
// connected as root
db.createUser({ user: "reader", pwd: "<password>", roles: [{ role: "read", db: "shop" }] });
db.createUser({ user: "app", pwd: "<password>", roles: [{ role: "readWrite", db: "shop" }] });
db.orders.insertOne({ _id: 1, total: 5 }).acknowledged
```

```text
true
```

## Rights in action

```javascript
// connected as reader
printjson(db.orders.find().toArray());
try { db.orders.insertOne({ _id: 2 }) } catch (e) { print(e.codeName) }
try { db.getSiblingDB("admin").system.users.find().toArray() } catch (e) { print(e.codeName) }
```

```text
[ { _id: 1, total: 5 } ]
Unauthorized
Unauthorized
```

## A scenario: roles, a custom role and a backup

A separate MongoDB container with authentication switched on. The prompt shows who runs a command: `anon>` without credentials and `root>`, `reader>`, `counter>` under the corresponding user. At the end there are a `mongodump` backup, deleting the database and a `mongorestore` restore. The password is replaced with `<password>`.

```text
$ docker run -d --name learn-mongo-auth -e MONGO_INITDB_ROOT_USERNAME=root -e MONGO_INITDB_ROOT_PASSWORD=<password> mongo:8
anon> db.getSiblingDB("shop").orders.find().toArray()
Unauthorized
anon> db.runCommand({ ping: 1 }).ok
1
root> db.getSiblingDB("shop").orders.insertMany([{ _id: 1, total: 5 }, { _id: 2, total: 9 }]).acknowledged
true
root> db.getSiblingDB("shop").invoices.insertOne({ _id: 1, amount: 5 }).acknowledged
true
root> db.getSiblingDB("shop").createUser({ user: "reader", pwd: "<password>", roles: [{ role: "read", db: "shop" }] }).ok
1
root> db.getSiblingDB("shop").createRole({ role: "ordersOnly", privileges: [{ resource: { db: "shop", collection: "orders" }, actions: ["find"] }], roles: [] }).ok
1
root> db.getSiblingDB("shop").createUser({ user: "counter", pwd: "<password>", roles: ["ordersOnly"] }).ok
1
reader> db.getSiblingDB("shop").orders.find().toArray()
[ { _id: 1, total: 5 }, { _id: 2, total: 9 } ]
reader> db.getSiblingDB("shop").orders.insertOne({ _id: 3 })
Unauthorized
reader> db.getSiblingDB("admin").system.users.find().toArray()
Unauthorized
counter> db.getSiblingDB("shop").orders.countDocuments()
2
counter> db.getSiblingDB("shop").invoices.find().toArray()
Unauthorized
root> db.getSiblingDB("shop").getUser("counter").roles
[ { role: 'ordersOnly', db: 'shop' } ]
$ docker exec learn-mongo-auth mongodump -u root -p <password> --authenticationDatabase admin --db shop --archive=/tmp/shop.archive
writing `shop.orders` to "archive `/tmp/shop.archive`"
writing `shop.invoices` to "archive `/tmp/shop.archive`"
done dumping `shop.orders` (2 documents)
done dumping `shop.invoices` (1 document)
root> db.getSiblingDB("shop").dropDatabase().ok
1
root> db.getSiblingDB("shop").orders.countDocuments()
0
$ docker exec learn-mongo-auth mongorestore -u root -p <password> --authenticationDatabase admin --archive=/tmp/shop.archive
preparing collections to restore from
reading metadata for `shop.orders` from "archive `/tmp/shop.archive`"
reading metadata for `shop.invoices` from "archive `/tmp/shop.archive`"
restoring `shop.orders` from "archive `/tmp/shop.archive`"
finished restoring `shop.orders` (2 documents, 0 failures)
restoring `shop.invoices` from "archive `/tmp/shop.archive`"
finished restoring `shop.invoices` (1 document, 0 failures)
no indexes to restore for collection `shop.orders`
no indexes to restore for collection `shop.invoices`
3 document(s) restored successfully. 0 document(s) failed to restore.
root> db.getSiblingDB("shop").orders.countDocuments()
2
```

### Walkthrough

- Without credentials a read is rejected (`Unauthorized`) although the connection is established: the `ping` command works without a login so “the port answers” does not mean “access is allowed”.
- `reader` with the role `read` reads `orders` but neither writes nor reads the system database `admin`: both actions give `Unauthorized`.
- The custom role `ordersOnly` with the single right `find` on `shop.orders` let the user `counter` count orders (2) and did not let read `invoices`. Rights are given by the principle of least privilege: an application gets only what it needs.
- `mongodump` saved the database into an archive (2 orders and 1 invoice), after `dropDatabase` there were 0 orders and `mongorestore` returned 3 documents and `orders` again holds 2 records. A backup must be checked precisely by restoring it.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| any server reachable over the network | authentication and TLS | an open port without a password |
| an application reads and writes one database | the role `readWrite` on that database | the role `root` in the connection string |
| reports only read data | the role `read` | `readWrite` “just in case” |
| access to one collection only | a custom role with the needed actions | `read` on the whole database |
| protection from an accidental deletion | regular copies and a restore check | replication alone |
| a big database | disk-level snapshots or a cloud backup | `mongodump` of hundreds of gigabytes |
| secrets (passwords, keys) | a secrets manager, environment variables | a password in code and in a repository |

Comparison with analogues: The role model is similar to relational databases ([PostgreSQL](../../../postgresql/overview.en.md): roles and `GRANT`) but rights are given at the level of databases and collections with a set of actions (`find`, `insert`, `update`) and the built-in roles `read`, `readWrite`, `dbAdmin` cover typical cases. The principles of protecting data and applications are covered in the [application security track](../../../application-security/overview.en.md) and [infrastructure security](../../../infrastructure-security/overview.en.md); user authentication through an external provider is described by the [identity track](../../../identity/overview.en.md). Backups and restores in Kubernetes are a separate topic of [Kubernetes](../../../kubernetes/overview.en.md).

## Try it yourself

1. Why does an answer to `ping` without a login not mean that access is open?
2. What right does a role that only counts orders need?
3. Why is replication not enough as a backup?

<details>
<summary>Answers</summary>

1. `ping` needs no rights while reading data does: without credentials it is rejected with the error `Unauthorized` (scenario).
2. The action `find` on the collection `orders`: a user with such a role counts orders and does not read `invoices` (scenario).
3. A deletion or a wrong change is replicated to all nodes at once; only a separate backup gives a copy to restore from (scenario, section “The model”).

</details>

## Summary

- Authentication answers “who” and roles answer “what is allowed”.
- The built-in roles `read` and `readWrite` cover typical cases; fine-grained rights are given by a custom role.
- An application gets minimal rights and not `root`; passwords are kept outside code.
- Connections are encrypted with TLS; data on disk with storage encryption or disk tools.
- Replication does not replace a backup; a copy is checked by restoring it.

**Next:** two special tasks remain: full-text search and time series. They are in [module 15](../15-search-and-time-series/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)

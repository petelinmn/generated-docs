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
updated: 2026-12-16
---

# Security and operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Replication](../09-replication/overview.en.md) · **Time:** ~3 h

The module is about access, encryption and backups. The output comes from a separate MongoDB 8.3 container with authentication on; passwords are replaced with `<password>`.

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

## What to remember

- Always authenticate
- Least rights
- Backup with a tested restore
- Replication is not backup
- Secrets outside code

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)

---
title: "Security and operations"
lang: en
track: mongodb
kind: module
doc: overview
slug: 14-security-and-operations
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, authentication, rbac, encryption, backup]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Security and operations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Protection starts with **authentication switched on**, least-privilege roles, TLS and a closed network. Operations mean backups with a tested restore, monitoring and upgrades.

## Key ideas

- Always authenticate
- Least rights
- Backup with a tested restore
- Replication is not backup
- Secrets outside code

## Minimal example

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

## When you need this

- **Needed:** any installation but a throwaway bench.
- **Forbidden:** an open port without authentication.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | authentication and roles |
| [2. Advanced](advanced.en.md) | backups, encryption, operations |
| [3. Expert](expert.en.md) | mechanisms, roles, injections |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [The storage engine](../13-storage-engine/overview.en.md)
- [Next module: search and time series](../15-search-and-time-series/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Infrastructure security](../../../infrastructure-security/overview.en.md)
- [Track glossary](../../glossary.en.md)

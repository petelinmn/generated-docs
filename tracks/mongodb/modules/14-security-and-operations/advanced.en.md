---
title: "Security and operations: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Security and operations: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Backup and restore

```bash
docker exec learn-mongo-auth mongodump -u root -p <password> --authenticationDatabase admin --db shop --archive=/tmp/shop.gz --gzip
docker exec learn-mongo-auth mongosh --quiet -u root -p <password> --authenticationDatabase admin shop --eval 'db.orders.drop()'
docker exec learn-mongo-auth mongorestore -u root -p <password> --authenticationDatabase admin --archive=/tmp/shop.gz --gzip
```

```text
2026-12-16T15:50:43.196+0000	no indexes to restore for collection `shop.orders`
2026-12-16T15:50:43.196+0000	1 document(s) restored successfully. 0 document(s) failed to restore.
```

`mongodump` suits small databases. For big ones filesystem snapshots or managed backups with point-in-time recovery are used. A copy that was never restored cannot be called a copy.

## Encryption

| Where | Means |
|---|---|
| on the network | TLS (`net.tls.mode: requireTLS`) |
| on disk | volume encryption or the encrypted storage engine (Enterprise/Atlas) |
| fields | Client-Side Field Level Encryption, Queryable Encryption |

## An operations checklist

Monitoring replica lag, cache, connections and disk; upgrades one by one starting with secondaries; a failure test.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)

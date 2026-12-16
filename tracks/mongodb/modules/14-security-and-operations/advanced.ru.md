---
title: "Безопасность и эксплуатация: продвинутая теория"
lang: ru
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

# Безопасность и эксплуатация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Резервная копия и восстановление

```bash
docker exec learn-mongo-auth mongodump -u root -p <password> --authenticationDatabase admin --db shop --archive=/tmp/shop.gz --gzip
docker exec learn-mongo-auth mongosh --quiet -u root -p <password> --authenticationDatabase admin shop --eval 'db.orders.drop()'
docker exec learn-mongo-auth mongorestore -u root -p <password> --authenticationDatabase admin --archive=/tmp/shop.gz --gzip
```

```text
2026-12-16T15:50:43.196+0000	no indexes to restore for collection `shop.orders`
2026-12-16T15:50:43.196+0000	1 document(s) restored successfully. 0 document(s) failed to restore.
```

`mongodump` подходит для небольших баз. Для больших используют снимки файловой системы или управляемые бэкапы с восстановлением на момент времени. Копию, которую не восстанавливали, нельзя считать копией.

## Шифрование

| Где | Средство |
|---|---|
| в сети | TLS (`net.tls.mode: requireTLS`) |
| на диске | шифрование тома или encrypted storage engine (Enterprise/Atlas) |
| поля | Client-Side Field Level Encryption, Queryable Encryption |

## Чек эксплуатации

Мониторинг отставания реплик, кэша, соединений и диска; обновления по очереди, начиная с secondary; тест отказа.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)

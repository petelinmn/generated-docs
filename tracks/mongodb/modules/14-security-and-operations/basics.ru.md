---
title: "Безопасность и эксплуатация: базовая теория"
lang: ru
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

# Безопасность и эксплуатация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md), [Репликация](../09-replication/overview.ru.md) · **Время:** ~3 ч

Модуль о доступе, шифровании и резервном копировании. Вывод получен в отдельном контейнере MongoDB 8.3 с включённой аутентификацией; пароли заменены на `<password>`.

## Без учётных данных

```javascript
// server: docker run -e MONGO_INITDB_ROOT_USERNAME=root -e MONGO_INITDB_ROOT_PASSWORD=<password> mongo:8
// the shell is connected without credentials
try { db.orders.find().toArray() } catch (e) { print(e.codeName) }
```

```text
Unauthorized
```

Образ с переменными `MONGO_INITDB_ROOT_*` включает аутентификацию. Без неё любой, кто достучался до порта, читает всё.

## Пользователи и роли

```javascript
// connected as root
db.createUser({ user: "reader", pwd: "<password>", roles: [{ role: "read", db: "shop" }] });
db.createUser({ user: "app", pwd: "<password>", roles: [{ role: "readWrite", db: "shop" }] });
db.orders.insertOne({ _id: 1, total: 5 }).acknowledged
```

```text
true
```

## Права на деле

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

## Что запомнить

- Аутентификация всегда
- Минимальные права
- Бэкап с проверенным восстановлением
- Репликация не бэкап
- Секреты вне кода

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)

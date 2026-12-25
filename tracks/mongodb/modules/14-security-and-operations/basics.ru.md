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
updated: 2026-12-24
---

# Безопасность и эксплуатация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md), [Репликация](../09-replication/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 09](../09-replication/basics.ru.md) набор реплик защищал от отказа узла, а в [модуле 13](../13-storage-engine/basics.ru.md) данные лежали на диске. Остаётся вопрос, кто может с ними работать и как их вернуть после ошибки. К концу модуля читатель умеет:

- включить аутентификацию и создавать пользователей с ролями;
- ограничить права собственной ролью по принципу наименьших привилегий;
- сделать резервную копию и проверить восстановление.

## Модель: пропуск и права в здании

Безопасность делится на три вопроса. **Аутентификация** (authentication) — кто вы: вход по логину и паролю, как пропуск на проходной. **Авторизация** (authorization) — что вам можно: **роли** (roles) определяют, какие действия разрешены в какой базе и коллекции, как допуск в разные комнаты здания. **Защита каналов и данных** — шифрование соединений (TLS) и данных на диске. Отдельная тема эксплуатации — **резервные копии**: репликация не защищает от ошибки человека, потому что случайное удаление копируется на все узлы. Поэтому нужны копии, которые умеют восстанавливать, и регулярная проверка восстановления.

```mermaid
flowchart LR
  U["client"] -->|"login + password"| A["authentication"]
  A --> R["roles: read, readWrite, custom"]
  R --> D["databases and collections"]
  D -.->|"mongodump"| B["backup archive"]
```

## Подготовка

Безопасность проверяется на отдельном контейнере с включённой аутентификацией (переменные `MONGO_INITDB_ROOT_*` включают её и создают администратора). Контейнер одноразовый; после работы его удаляют. Пароли в примерах заменены на `<password>`; в реальных проектах их берут из менеджера секретов, а не из кода.

```bash
docker run -d --name learn-mongo-auth -e MONGO_INITDB_ROOT_USERNAME=root -e MONGO_INITDB_ROOT_PASSWORD=<password> mongo:8
docker exec -it learn-mongo-auth mongosh -u root -p <password> --authenticationDatabase admin
docker rm -f learn-mongo-auth
```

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

## Сценарий: роли, собственная роль и резервная копия

Отдельный контейнер MongoDB с включённой аутентификацией. Приглашение показывает, под кем выполняется команда: `anon>` — без учётных данных, `root>`, `reader>`, `counter>` — под соответствующим пользователем. В конце — резервная копия `mongodump`, удаление базы и восстановление `mongorestore`. Пароль заменён на `<password>`.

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

### Разбор

- Без учётных данных чтение отклонено (`Unauthorized`), хотя соединение установлено: команда `ping` работает и без входа, поэтому «порт отвечает» не значит «доступ разрешён».
- `reader` с ролью `read` читает `orders`, но не записывает и не читает системную базу `admin`: оба действия дают `Unauthorized`.
- Собственная роль `ordersOnly` с единственным правом `find` на `shop.orders` позволила пользователю `counter` считать заказы (2) и не позволила читать `invoices`. Права выдают по принципу наименьших привилегий: приложению — только то, что нужно.
- `mongodump` сохранил базу в архив (2 заказа и 1 счёт), после `dropDatabase` заказов стало 0, а `mongorestore` вернул 3 документа, и в `orders` снова 2 записи. Резервную копию нужно проверять именно восстановлением.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| любой сервер, доступный по сети | аутентификация и TLS | открытый порт без пароля |
| приложение читает и пишет одну базу | роль `readWrite` на эту базу | роль `root` в строке подключения |
| отчёты только читают данные | роль `read` | `readWrite` «на всякий случай» |
| доступ только к одной коллекции | собственная роль с нужными действиями | `read` на всю базу |
| защита от случайного удаления | регулярные копии и проверка восстановления | только репликация |
| большая база | снимки на уровне диска или облачный бэкап | `mongodump` на сотни гигабайт |
| секреты (пароли, ключи) | менеджер секретов, переменные окружения | пароль в коде и репозитории |

Сравнение с аналогами: Модель ролей похожа на реляционные базы ([PostgreSQL](../../../postgresql/overview.ru.md): роли и `GRANT`), но права выдаются на уровне баз и коллекций с набором действий (`find`, `insert`, `update`), а встроенные роли `read`, `readWrite`, `dbAdmin` покрывают типовые случаи. Принципы защиты данных и приложений разобраны в [треке по безопасности приложений](../../../application-security/overview.ru.md) и [инфраструктурной безопасности](../../../infrastructure-security/overview.ru.md); аутентификацию пользователей через внешнего провайдера описывает [трек об идентификации](../../../identity/overview.ru.md). Резервные копии и восстановление в Kubernetes — отдельная тема [Kubernetes](../../../kubernetes/overview.ru.md).

## Попробуйте сами

1. Почему ответ на `ping` без входа ещё не означает, что доступ открыт?
2. Какое право нужно роли, которая только считает заказы?
3. Почему репликации недостаточно как резервной копии?

<details>
<summary>Ответы</summary>

1. `ping` не требует прав, а чтение данных требует: без учётных данных оно отклоняется ошибкой `Unauthorized` (сценарий).
2. Действие `find` на коллекции `orders`: пользователь с такой ролью считает заказы и не читает `invoices` (сценарий).
3. Удаление или ошибочное изменение немедленно реплицируется на все узлы; копию, из которой можно восстановить, даёт только отдельный бэкап (сценарий, раздел «Модель»).

</details>

## Итоги

- Аутентификация отвечает на вопрос «кто», роли — на вопрос «что разрешено».
- Встроенные роли `read` и `readWrite` покрывают типовые случаи; точечные права выдают собственной ролью.
- Приложению выдают минимальные права, а не `root`; пароли хранят вне кода.
- Соединения шифруют TLS; данные на диске — шифрованием хранилища или средствами диска.
- Репликация не заменяет резервной копии; копию проверяют восстановлением.

**Дальше:** остаются две специальные задачи: полнотекстовый поиск и временные ряды. Они — в [модуле 15](../15-search-and-time-series/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)

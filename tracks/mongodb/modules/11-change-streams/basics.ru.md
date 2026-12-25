---
title: "Change streams: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Change streams: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции и согласованность](../08-transactions-and-consistency/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 09](../09-replication/basics.ru.md) набор реплик копировал изменения между узлами через oplog. Те же изменения может получать и приложение. К концу модуля читатель умеет:

- подписываться на изменения коллекции через `watch` и читать типы событий;
- фильтровать события на сервере и получать актуальный документ;
- возобновлять чтение с токена после перезапуска без потерь.

## Модель: подписка на журнал изменений

Приложению часто нужно реагировать на изменения: отправить письмо, обновить поиск, переслать событие в очередь. Без поддержки базы это делают опросом: каждые несколько секунд спрашивают, что изменилось. **Поток изменений** (change stream) заменяет опрос подпиской: база сама присылает событие `insert`, `update`, `delete` или `replace` по мере записей. Под капотом поток читает **oplog** набора реплик, поэтому работает только на наборе реплик или шардированном кластере. Аналогия — абонемент на рассылку вместо ежедневного похода на почту. У каждого события есть **токен возобновления** (resume token): сохранив токен последнего обработанного события, потребитель после сбоя продолжит с этого места, не потеряв и не повторив изменения.

```mermaid
sequenceDiagram
  participant W as writer
  participant DB as primary + oplog
  participant C as consumer (watch)
  W->>DB: insert / update / delete
  DB-->>C: change event + resume token
  C->>C: process, then save the token
```

## Подготовка

Потоки изменений работают только на наборе реплик (или кластере с шардами): одиночный `mongod` не подойдёт. Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы и сценарий используют коллекцию `orders`; чтобы выполнить их заново, её сбрасывают командой `db.orders.drop()`.

```javascript
use shop
db.orders.drop()
```

## Функция ожидания

```javascript
const next = s => { for (let i = 0; i < 100; i++) { const e = s.tryNext(); if (e) return e; sleep(100); } return null; };
```

## Подписка

```javascript
db.createCollection("orders");
const stream = db.orders.watch();
db.orders.insertOne({ _id: 1, status: "new" });
db.orders.updateOne({ _id: 1 }, { $set: { status: "paid" } });
db.orders.deleteOne({ _id: 1 });
for (let i = 0; i < 3; i++) {
  const e = next(stream);
  print(e.operationType, EJSON.stringify(e.updateDescription?.updatedFields ?? e.documentKey));
}
stream.close()
```

```text
insert {"_id":1}
update {"status":"paid"}
delete {"_id":1}
```

Приходят три события: вставка, изменение (с изменёнными полями) и удаление. Нужен replica set или sharded cluster.

## Сценарий: фильтр на сервере и возобновление после токена

Подписка получает только заказы с суммой от 100 и вместе с событием — актуальную версию документа (`fullDocument: "updateLookup"`). Затем первый токен возобновления сохраняется, подписка закрывается, и новая подписка продолжает с этого места. Функция `next` определена в разделе «Вспомогательная функция».

```javascript
db.createCollection("orders").ok

const stream = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup" });
db.orders.insertOne({ _id: 1, total: 50, status: "new" });
db.orders.insertOne({ _id: 2, total: 150, status: "new" });
db.orders.updateOne({ _id: 1 }, { $set: { total: 120 } });
db.orders.deleteOne({ _id: 2 });
for (let i = 0; i < 2; i++) {
  const e = next(stream);
  if (i === 0) globalThis.tok = e._id;
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
print("next event:", next(stream));
stream.close();

db.orders.insertOne({ _id: 3, total: 300, status: "new" }).acknowledged

const again = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup", resumeAfter: globalThis.tok });
for (let i = 0; i < 2; i++) {
  const e = next(again);
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
again.close();
```

```text
db.createCollection("orders").ok
1
const stream = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup" });
db.orders.insertOne({ _id: 1, total: 50, status: "new" });
db.orders.insertOne({ _id: 2, total: 150, status: "new" });
db.orders.updateOne({ _id: 1 }, { $set: { total: 120 } });
db.orders.deleteOne({ _id: 2 });
for (let i = 0; i < 2; i++) {
  const e = next(stream);
  if (i === 0) globalThis.tok = e._id;
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
print("next event:", next(stream));
stream.close();
insert 2 150
update 1 120
next event: null
db.orders.insertOne({ _id: 3, total: 300, status: "new" }).acknowledged
true
const again = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup", resumeAfter: globalThis.tok });
for (let i = 0; i < 2; i++) {
  const e = next(again);
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
again.close();
update 1 120
insert 3 300
```

### Разбор

- Из четырёх изменений подписка получила два: вставка заказа 2 (сумма 150) и обновление заказа 1, у которого сумма стала 120. Вставка заказа 1 (сумма 50) не прошла фильтр `$match`, а удаление заказа 2 не несёт `fullDocument`, поэтому тоже отфильтровано. Фильтр на сервере сокращает сетевой трафик.
- Для события обновления `fullDocument: "updateLookup"` добавляет текущую версию документа; без этого в событии были бы только изменённые поля.
- Новых событий нет (`next event: null`): поток ждёт, а `tryNext` возвращает пусто.
- У каждого события есть `_id` — токен возобновления. Подписка, открытая с `resumeAfter: токен`, начала с события после сохранённого: сначала обновление заказа 1, затем вставка заказа 3, которая произошла, пока подписки не было. Так потребитель не теряет изменения при перезапуске, если токен сохраняется после обработки события.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| обновлять поисковый индекс или кэш при изменении данных | поток изменений | опрос по таймеру |
| отправлять события в очередь ([Kafka](../../../kafka/overview.ru.md)) | поток изменений и коннектор | двойная запись из приложения |
| реагировать только на часть изменений | `$match` в конвейере `watch` | фильтрация в приложении |
| нужна актуальная версия документа в событии | `fullDocument: "updateLookup"` | дочитывать отдельным запросом |
| потребитель перезапускается | сохранить токен после обработки и `resumeAfter` | начинать подписку заново |
| старые события уже вытеснены из oplog | пересоздать данные и подписку | надеяться на токен: он устаревает |
| одиночный сервер без набора реплик | запустить набор из одного узла | `watch` не поддерживается |

Сравнение с аналогами: В реляционных базах похожую роль играют триггеры и логическая репликация ([PostgreSQL](../../../postgresql/overview.ru.md)): триггер выполняется внутри транзакции, а поток изменений доставляет событие после записи и работает вне неё. Чтобы события доходили надёжно, потребитель должен быть идемпотентным (повторная обработка безвредна), так как при сбоях возможна повторная доставка. Для передачи событий между сервисами используют брокеры ([Kafka](../../../kafka/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md)).

## Попробуйте сами

1. Почему поток изменений не работает на одиночном `mongod`?
2. Зачем сохранять токен возобновления и в какой момент это делать?
3. Что даёт `fullDocument: "updateLookup"`?

<details>
<summary>Ответы</summary>

1. Он читает oplog, который есть только у набора реплик (или шардированного кластера); одиночный сервер надо запускать как набор из одного узла (раздел «Подписка»).
2. Токен позволяет продолжить с события после последнего обработанного; сохранять его нужно после обработки события, иначе событие можно потерять (сценарий).
3. К событию обновления добавляется текущая версия всего документа, а не только изменённые поля (сценарий).

</details>

## Итоги

- Поток изменений — подписка на вставки, обновления и удаления через `watch`; он основан на oplog и требует набор реплик.
- Фильтр в конвейере `watch` сокращает трафик: лишние события не покидают сервер.
- `fullDocument: "updateLookup"` добавляет актуальный документ к событию обновления.
- Токен возобновления сохраняется после обработки события; с `resumeAfter` потребитель продолжает без потерь.
- Доставка «минимум один раз»: обработчик должен быть идемпотентным, а токен не должен устареть в oplog.

**Дальше:** потоки изменений продолжают реплику на уровне данных. Как база делится на несколько серверов — в [модуле 12](../12-sharding/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)

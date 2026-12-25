---
title: "Транзакции и согласованность: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Транзакции и согласованность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md), [Моделирование данных](../04-data-modeling/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 02](../02-crud/basics.ru.md) атомарной была запись одного документа, а в [модуле 04](../04-data-modeling/basics.ru.md) документы проектировались так, чтобы связанные данные лежали вместе. Если изменить нужно несколько документов сразу, требуется транзакция. К концу модуля читатель умеет:

- выполнять несколько записей как одно целое через сессию и `withTransaction`;
- понимать, почему без транзакции сбой оставляет половину операции;
- обрабатывать конфликт записи и выбирать гарантию сохранности через `writeConcern`.

## Модель: перевод денег

Типичный пример — перевод между двумя счетами: списание с одного и зачисление на другой. Если сбой случится между ними, деньги пропадут. **Транзакция** (transaction) объединяет несколько записей в одну: либо применяются все, либо ни одна. Аналогия — банковская операция «всё или ничего». В MongoDB транзакция выполняется внутри **сессии** (session) на наборе реплик; до фиксации (`commit`) изменения видны только в этой сессии, а при отмене (`abort`) исчезают. Если два клиента одновременно меняют один документ, база не выстраивает их в очередь, а завершает вторую транзакцию ошибкой **конфликта записи** (`WriteConflict`) с меткой `TransientTransactionError`: такую транзакцию повторяют. Отдельная ось — гарантия сохранности: **`writeConcern`** задаёт, сколько узлов должны подтвердить запись.

```mermaid
sequenceDiagram
  participant App as application
  participant S as session
  participant DB as replica set
  App->>S: startTransaction
  S->>DB: debit a (invisible outside)
  S->>DB: credit b (invisible outside)
  App->>S: commit
  S->>DB: both applied atomically
```

## Подготовка

Примеры выполняются в `mongosh` на базе из набора реплик (транзакции на одиночном `mongod` без набора реплик не работают), подключённой, как в [модуле 01](../01-document-model/basics.ru.md). Разделы используют коллекцию `accounts`; чтобы выполнить их заново, её сбрасывают командой `db.accounts.drop()`. Блоки с несколькими командами вставляются в `mongosh` целиком.

```javascript
use shop
db.accounts.drop()
```

## Перевод денег

```javascript
db.accounts.insertMany([{ _id: "a", balance: 100 }, { _id: "b", balance: 0 }]);
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.withTransaction(() => {
  accounts.updateOne({ _id: "a" }, { $inc: { balance: -30 } });
  accounts.updateOne({ _id: "b" }, { $inc: { balance: 30 } });
});
db.accounts.find().toArray()
```

```text
[ { _id: 'a', balance: 70 }, { _id: 'b', balance: 30 } ]
```

`withTransaction` сам повторяет транзакцию при временных ошибках. Транзакции требуют replica set — на одиночном `mongod` без него они не работают.

## Откат

```javascript
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.startTransaction();
accounts.updateOne({ _id: "a" }, { $inc: { balance: -1000 } });
print("inside:", accounts.findOne({ _id: "a" }).balance, "| outside:", db.accounts.findOne({ _id: "a" }).balance);
session.abortTransaction();
print("after abort:", db.accounts.findOne({ _id: "a" }).balance)
```

```text
inside: -930 | outside: 70
after abort: 70
```

Изменения до фиксации видны только внутри сессии.

## Сценарий: сбой между двумя записями и конфликт транзакций

Два счёта `a` и `b`. Четыре эксперимента: перевод в транзакции, тот же перевод без транзакции со сбоем посередине, сбой внутри транзакции и конфликт двух транзакций на одном документе. Блоки кода выполняются целиком, а результаты печатает `print`.

```javascript
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.withTransaction(() => {
  accounts.updateOne({ _id: "a" }, { $inc: { balance: -30 } });
  accounts.updateOne({ _id: "b" }, { $inc: { balance: 30 } });
});
session.endSession();
print(JSON.stringify(db.accounts.find().toArray()));

try {
  db.accounts.updateOne({ _id: "a" }, { $inc: { balance: -50 } });
  throw new Error("crash between the two updates");
  db.accounts.updateOne({ _id: "b" }, { $inc: { balance: 50 } });
} catch (e) { print("failed:", e.message); }
print("without a transaction, total =", db.accounts.aggregate([{ $group: { _id: null, t: { $sum: "$balance" } } }]).toArray()[0].t);

const s2 = db.getMongo().startSession();
const acc2 = s2.getDatabase(db.getName()).accounts;
try {
  s2.withTransaction(() => {
    acc2.updateOne({ _id: "a" }, { $inc: { balance: -20 } });
    throw new Error("crash inside the transaction");
  });
} catch (e) { print("failed:", e.message); }
s2.endSession();
print("with a transaction, a =", db.accounts.findOne({ _id: "a" }).balance);

const s1 = db.getMongo().startSession();
const s3 = db.getMongo().startSession();
const t1 = s1.getDatabase(db.getName()).accounts;
const t3 = s3.getDatabase(db.getName()).accounts;
s1.startTransaction();
t1.updateOne({ _id: "b" }, { $inc: { balance: 1 } });
s3.startTransaction();
try { t3.updateOne({ _id: "b" }, { $inc: { balance: 2 } }); } catch (e) { print(e.codeName, "|", e.errorLabels); }
s3.abortTransaction();
s1.commitTransaction();
s1.endSession(); s3.endSession();
print("b =", db.accounts.findOne({ _id: "b" }).balance);

db.accounts.updateOne({ _id: "a" }, { $inc: { balance: 0 } }, { writeConcern: { w: "majority", wtimeout: 5000 } }).acknowledged
```

```text
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.withTransaction(() => {
  accounts.updateOne({ _id: "a" }, { $inc: { balance: -30 } });
  accounts.updateOne({ _id: "b" }, { $inc: { balance: 30 } });
});
session.endSession();
print(JSON.stringify(db.accounts.find().toArray()));
[{"_id":"a","balance":70},{"_id":"b","balance":30}]
try {
  db.accounts.updateOne({ _id: "a" }, { $inc: { balance: -50 } });
  throw new Error("crash between the two updates");
  db.accounts.updateOne({ _id: "b" }, { $inc: { balance: 50 } });
} catch (e) { print("failed:", e.message); }
print("without a transaction, total =", db.accounts.aggregate([{ $group: { _id: null, t: { $sum: "$balance" } } }]).toArray()[0].t);
failed: crash between the two updates
without a transaction, total = 50
const s2 = db.getMongo().startSession();
const acc2 = s2.getDatabase(db.getName()).accounts;
try {
  s2.withTransaction(() => {
    acc2.updateOne({ _id: "a" }, { $inc: { balance: -20 } });
    throw new Error("crash inside the transaction");
  });
} catch (e) { print("failed:", e.message); }
s2.endSession();
print("with a transaction, a =", db.accounts.findOne({ _id: "a" }).balance);
failed: crash inside the transaction
with a transaction, a = 20
const s1 = db.getMongo().startSession();
const s3 = db.getMongo().startSession();
const t1 = s1.getDatabase(db.getName()).accounts;
const t3 = s3.getDatabase(db.getName()).accounts;
s1.startTransaction();
t1.updateOne({ _id: "b" }, { $inc: { balance: 1 } });
s3.startTransaction();
try { t3.updateOne({ _id: "b" }, { $inc: { balance: 2 } }); } catch (e) { print(e.codeName, "|", e.errorLabels); }
s3.abortTransaction();
s1.commitTransaction();
s1.endSession(); s3.endSession();
print("b =", db.accounts.findOne({ _id: "b" }).balance);
WriteConflict | [ 'TransientTransactionError' ]
b = 31
db.accounts.updateOne({ _id: "a" }, { $inc: { balance: 0 } }, { writeConcern: { w: "majority", wtimeout: 5000 } }).acknowledged
true
```

### Разбор

- Перевод 30 внутри `withTransaction`: после выхода из функции обе записи зафиксированы вместе (`a` = 70, `b` = 30).
- Без транзакции сбой между двумя `updateOne` оставил половину операции: с `a` списано 50, на `b` не зачислено, сумма на счетах упала со 100 до 50. Атомарна каждая запись по отдельности, но не пара.
- Внутри транзакции исключение откатило списание: `a` осталось равным 20, как до транзакции. `withTransaction` откатывает транзакцию при исключении из функции.
- Вторая транзакция, изменившая документ `b`, который уже изменяет первая, получила `WriteConflict` с меткой `TransientTransactionError`: MongoDB не ждёт, а сообщает о конфликте, и транзакцию нужно повторить. После фиксации первой `b` стал 31: изменение второй транзакции отброшено.
- Запись с `writeConcern: { w: "majority" }` подтверждена большинством узлов набора реплик (на одном узле — им самим): так выбирают гарантию сохранности записи.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| изменение одного документа (счётчик, заказ с вложенными строками) | атомарная запись без транзакции | транзакция: лишняя нагрузка |
| перевод между двумя счетами | транзакция | два независимых `updateOne` |
| связанные данные можно вложить в один документ | вложение ([модуль 04](../04-data-modeling/basics.ru.md)) | транзакция на каждую операцию |
| конфликт `WriteConflict` | повтор транзакции (`withTransaction` делает это сам) | игнорировать ошибку |
| запись нельзя потерять при отказе узла | `writeConcern: { w: "majority" }` | `w: 1` для важных данных |
| длинная операция с внешним вызовом | вызов вне транзакции | сетевой запрос внутри транзакции |
| одиночный `mongod` без набора реплик | запустить набор реплик из одного узла | транзакции без набора реплик не работают |

Сравнение с аналогами: В реляционной базе транзакция — основной способ изменения ([SQL: транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/basics.ru.md)): любая команда атомарна, а несколько команд объединяются `BEGIN … COMMIT`. В MongoDB атомарна запись одного документа, поэтому хорошо спроектированные данные редко требуют транзакций, но они есть и работают на уровне изоляции снимка. В PostgreSQL на уровне `READ COMMITTED` вторая запись ждёт завершения первой, а MongoDB сразу сообщает о `WriteConflict`. Согласованность между узлами набора реплик — тема [репликации](../09-replication/basics.ru.md); общие модели согласованности — в треке [распределённых систем](../../../distributed-systems/overview.ru.md).

## Попробуйте сами

1. Что останется на счетах, если сбой произойдёт между двумя `updateOne` вне транзакции?
2. Что произойдёт со второй транзакцией, если она изменяет документ, уже изменяемый первой?
3. Зачем нужен `writeConcern: { w: "majority" }`?

<details>
<summary>Ответы</summary>

1. Часть операции: списание применено, зачисление нет, сумма на счетах уменьшится (сценарий).
2. Она завершится ошибкой `WriteConflict` с меткой `TransientTransactionError`; такую транзакцию повторяют (сценарий).
3. Запись подтверждается большинством узлов набора реплик и не пропадёт при отказе первичного узла (сценарий).

</details>

## Итоги

- Запись одного документа атомарна; несколько документов изменяются согласованно только в транзакции.
- Транзакция выполняется в сессии на наборе реплик; до фиксации изменения видны только внутри сессии.
- `withTransaction` повторяет транзакцию при временных ошибках и откатывает её при исключении.
- Конфликт записи не ждёт, а возвращает `WriteConflict`; транзакцию нужно повторить.
- `writeConcern` выбирает гарантию сохранности записи; транзакции держат короткими.

**Дальше:** транзакции опираются на набор реплик. Как он устроен и что происходит при отказе узла — в [модуле 09](../09-replication/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)

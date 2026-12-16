---
title: "Change streams: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Change streams: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## На чём это держится

Change stream читает **oplog** — ограниченную по размеру служебную коллекцию:

```javascript
const o = db.getSiblingDB("local").oplog.rs.stats();
printjson({ capped: o.capped, hasMaxSize: o.maxSize > 0 })
```

```text
{
  capped: true,
  hasMaxSize: true
}
```

Если потребитель простоял дольше «окна» oplog, token устаревает (`ChangeStreamHistoryLost`), и нужна повторная полная синхронизация. Отдаются только записи, подтверждённые большинством, поэтому откатившиеся события не приходят.

## Гарантии доставки

Повторная доставка возможна: обработал, но не успел сохранить token. Делайте обработчик идемпотентным. Порядок событий сохраняется; в шардированном кластере `mongos` объединяет потоки шардов.

## Справочник

| `operationType` | Когда |
|---|---|
| `insert`, `update`, `replace`, `delete` | изменения документов |
| `drop`, `rename`, `dropDatabase`, `invalidate` | изменения коллекций |

| Опция | Назначение |
|---|---|
| `resumeAfter`, `startAfter`, `startAtOperationTime` | откуда читать |
| `fullDocument` | `default`, `updateLookup`, `whenAvailable`, `required` |
| `fullDocumentBeforeChange` | `off`, `whenAvailable`, `required` |
| `maxAwaitTimeMS`, `batchSize` | чтение |

## Подвохи

### Подвох 1. Token сохранён до обработки

Сбой после сохранения потеряет событие.

### Подвох 2. Маленький oplog

Долгий простой потребителя приводит к потере позиции.

### Подвох 3. `updateLookup` — не снимок события

Документ мог измениться ещё раз.

## Чек-лист code review

- [ ] Token сохраняется после обработки
- [ ] Обработчик идемпотентен
- [ ] Есть поведение при потере истории
- [ ] Фильтр на сервере, а не в клиенте
- [ ] Окно oplog соответствует простою
- [ ] Ошибки `invalidate` обрабатываются

## Вопросы с собеседований

**1. Что такое change stream?**

<details><summary>Ответ</summary>

Поток событий изменений.

</details>

**2. Что такое resume token?**

<details><summary>Ответ</summary>

Позиция для продолжения.

</details>

**3. Откуда берутся события?**

<details><summary>Ответ</summary>

Из oplog.

</details>

**4. Что нужно серверу?**

<details><summary>Ответ</summary>

Replica set или шарды.

</details>

**5. Подвох: гарантируется ли ровно одна доставка?**

<details><summary>Ответ</summary>

Нет, возможны повторы.

</details>

**6. Когда token перестаёт работать?**

<details><summary>Ответ</summary>

Когда запись вытеснена из oplog.

</details>

**7. Что такое pre-image?**

<details><summary>Ответ</summary>

Документ до изменения; включается на коллекции.

</details>

**8. Чем лучше опроса таблицы?**

<details><summary>Ответ</summary>

Не нужно искать изменения по времени и ловить удаления.

</details>

**9. Как связать с Kafka?**

<details><summary>Ответ</summary>

MongoDB Kafka Connector.

</details>

**10. Что делает `$match` в `watch`?**

<details><summary>Ответ</summary>

Отбирает события на сервере.

</details>

## Шпаргалка

```text
watch([$match...], {resumeAfter, fullDocument})
save the token AFTER processing; handlers idempotent
source = oplog; too old token -> full resync
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)

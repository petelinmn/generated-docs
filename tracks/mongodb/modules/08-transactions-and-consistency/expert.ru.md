---
title: "Транзакции и согласованность: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Транзакции и согласованность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Уровни

| Read concern | Что читает |
|---|---|
| `local` (по умолчанию) | свежие данные узла, они могут откатиться |
| `majority` | подтверждённые большинством |
| `linearizable` | отражает все завершённые majority-записи; только на primary |
| `snapshot` | согласованный снимок |

## Причинная согласованность

В сессии с `causalConsistency` следующая операция читает не раньше предыдущей записи, даже с secondary, если использовать `majority`.

## Пределы транзакции

По умолчанию транзакция живёт не более 60 секунд (`transactionLifetimeLimitSeconds`). Долгие транзакции удерживают снимок и давят на кэш WiredTiger. Если всё нужное помещается в один документ, транзакция не нужна.

## Справочник

| Параметр | Значения |
|---|---|
| `w` | `1`, `"majority"`, число, тег |
| `j` | ждать записи в журнал |
| `wtimeout` | предел ожидания (запись не отменяется!) |
| `readConcern.level` | `local`, `available`, `majority`, `linearizable`, `snapshot` |
| `readPreference` | `primary` … `nearest` |

| Метка ошибки | Действие |
|---|---|
| `TransientTransactionError` | повторить всю транзакцию |
| `UnknownTransactionCommitResult` | повторить commit |

## Подвохи

### Подвох 1. `wtimeout` не отменяет запись

Ошибка по таймауту означает, что подтверждения не дождались, а не что записи нет.

### Подвох 2. Повтор без идемпотентности

Побочные эффекты (письмо) внутри функции транзакции выполнятся повторно.

### Подвох 3. Транзакции как в SQL везде

Они дороже одиночных операций; сначала пересмотрите модель.

## Чек-лист code review

- [ ] Связанное по возможности в одном документе
- [ ] Есть повтор по меткам ошибок
- [ ] Внутри транзакции нет внешних эффектов
- [ ] Задан `writeConcern` для важных данных
- [ ] Транзакции короткие
- [ ] Обрабатывается неизвестный результат commit

## Вопросы с собеседований

**1. Атомарна ли запись одного документа?**

<details><summary>Ответ</summary>

Да.

</details>

**2. Что требуется для транзакций?**

<details><summary>Ответ</summary>

Replica set или sharded cluster.

</details>

**3. Что такое write concern majority?**

<details><summary>Ответ</summary>

Подтверждение большинством узлов.

</details>

**4. Что такое read concern?**

<details><summary>Ответ</summary>

Гарантия того, какие данные читаются.

</details>

**5. Подвох: `wtimeout` откатывает запись?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Что делать с WriteConflict?**

<details><summary>Ответ</summary>

Повторить транзакцию.

</details>

**7. Предел времени транзакции?**

<details><summary>Ответ</summary>

60 секунд по умолчанию.

</details>

**8. Что такое rollback в replica set?**

<details><summary>Ответ</summary>

Отмена записей, не подтверждённых большинством, после смены primary.

</details>

**9. Зачем causal consistency?**

<details><summary>Ответ</summary>

Читать свои записи.

</details>

**10. Когда транзакция не нужна?**

<details><summary>Ответ</summary>

Когда модель позволяет один документ.

</details>

## Шпаргалка

```text
session.withTransaction(fn)  -- retries transient errors
w: "majority" (durable)  j: true (journaled)
read: local | majority | linearizable | snapshot
limit 60 s, needs replica set
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)

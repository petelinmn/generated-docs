---
title: "Упражнения: change streams"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
status: draft
updated: 2026-12-16
---

# Упражнения: change streams

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Только удаления

Подпишитесь только на удаления.

<details><summary>Подсказка</summary>

`$match` по `operationType`.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.watch([{ $match: { operationType: "delete" } }])
```

</details>

## 2. Позиция

Опишите цикл потребителя, который не теряет события.

<details><summary>Подсказка</summary>

Обработать, затем сохранить.

</details>

<details><summary>Решение</summary>

```text
for each event: process (idempotently) -> save token in the same store
on start: resumeAfter = saved token
```

</details>

## 3. Аудит

Запишите в коллекцию audit, кто изменил баланс и на сколько.

<details><summary>Подсказка</summary>

Pre- и post-images.

</details>

<details><summary>Решение</summary>

```javascript
db.audit.insertOne({ id: e.documentKey._id, delta: e.fullDocument.balance - e.fullDocumentBeforeChange.balance, at: e.wallTime })
```

</details>

---
title: "Exercises: change streams"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
status: draft
updated: 2026-12-16
---

# Exercises: change streams

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Only deletions

Subscribe only to deletions.

<details><summary>Hint</summary>

`$match` on `operationType`.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.watch([{ $match: { operationType: "delete" } }])
```

</details>

## 2. The position

Describe a consumer loop that does not lose events.

<details><summary>Hint</summary>

Process, then save.

</details>

<details><summary>Solution</summary>

```text
for each event: process (idempotently) -> save token in the same store
on start: resumeAfter = saved token
```

</details>

## 3. Audit

Record in an audit collection by how much a balance changed.

<details><summary>Hint</summary>

Pre and post images.

</details>

<details><summary>Solution</summary>

```javascript
db.audit.insertOne({ id: e.documentKey._id, delta: e.fullDocument.balance - e.fullDocumentBeforeChange.balance, at: e.wallTime })
```

</details>

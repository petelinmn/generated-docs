---
title: "Exercises: replication"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
status: draft
updated: 2026-12-16
---

# Exercises: replication

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Your own set

Start three nodes and stop one secondary. What changes?

<details><summary>Hint</summary>

There is a majority.

</details>

<details><summary>Solution</summary>

The primary stays, writes succeed; `rs.status()` shows the node as unreachable.

</details>

## 2. A connection string

Write a URI for the set.

<details><summary>Hint</summary>

`replicaSet`.

</details>

<details><summary>Solution</summary>

```text
mongodb://learn-rs1,learn-rs2,learn-rs3/?replicaSet=rs1&w=majority
```

</details>

## 3. Step down

Turn the primary into a secondary without stopping it.

<details><summary>Hint</summary>

`rs.stepDown`.

</details>

<details><summary>Solution</summary>

```javascript
rs.stepDown(60)
```

</details>

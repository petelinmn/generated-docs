---
title: "Упражнения: репликация"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
status: draft
updated: 2026-12-16
---

# Упражнения: репликация

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свой набор

Поднимите три узла и остановите один secondary. Что меняется?

<details><summary>Подсказка</summary>

Большинство есть.

</details>

<details><summary>Решение</summary>

Primary остаётся, записи проходят; `rs.status()` показывает узел недоступным.

</details>

## 2. Строка подключения

Напишите URI для набора.

<details><summary>Подсказка</summary>

`replicaSet`.

</details>

<details><summary>Решение</summary>

```text
mongodb://learn-rs1,learn-rs2,learn-rs3/?replicaSet=rs1&w=majority
```

</details>

## 3. Уступить

Переведите primary в secondary без остановки.

<details><summary>Подсказка</summary>

`rs.stepDown`.

</details>

<details><summary>Решение</summary>

```javascript
rs.stepDown(60)
```

</details>

---
title: "Упражнения: системы без лидера"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
status: draft
updated: 2026-12-16
---

# Упражнения: системы без лидера

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Пересечение кворумов

Для N=5 перечислите пары (W, R) с пересечением, минимизирующие W+R.

<details><summary>Подсказка</summary>

`W + R > N`.

</details>

<details><summary>Решение</summary>

`W + R = 6`: (1,5), (2,4), (3,3), (4,2), (5,1). Пара (3,3) переживает два отказа и для записи, и для чтения.

</details>

## 2. Подсказка с потерей

Что произойдёт, если узел `D` потеряет данные до `handoff`? Проверьте на модели.

<details><summary>Подсказка</summary>

Очистите `nodes["D"].hints` перед передачей.

</details>

<details><summary>Решение</summary>

Узел `B` не получит запись. Она вернётся к нему только через read repair или anti-entropy, если копия есть где-то ещё.

</details>

## 3. Безопасная сборка надгробий

Какое условие нужно проверять перед удалением надгробия?

<details><summary>Подсказка</summary>

Спросите все реплики.

</details>

<details><summary>Решение</summary>

Надгробие удаляют, когда каждая реплика подтвердила версию не ниже его версии. Если реплика недоступна дольше срока, её исключают и пересоздают.

</details>

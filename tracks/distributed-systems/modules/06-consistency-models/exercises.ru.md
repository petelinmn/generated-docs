---
title: "Упражнения: модели согласованности"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
status: draft
updated: 2026-12-28
---

# Упражнения: модели согласованности

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование и разбор; ответы — под спойлерами.

## 1. Новая история

Придумайте историю, линеаризуемую, но не сериализуемую в смысле порядка процессов, или докажите, что она невозможна.

<details><summary>Подсказка</summary>

Сравните определения: что сильнее?

</details>

<details><summary>Решение</summary>

Невозможна: линеаризуемый порядок уже сохраняет порядок процессов (операции одного процесса не пересекаются по времени).

</details>

## 2. Read-your-writes

Спроектируйте клиента, который запоминает версию своей последней записи и читает только с реплик, у которых версия не меньше.

<details><summary>Подсказка</summary>

Версия на реплике растёт монотонно.

</details>

<details><summary>Решение</summary>

При чтении искать реплику с версией не меньше своей; если такой нет — ждать или читать с ведущего. Это даёт RYW без полной линеаризуемости.

</details>

## 3. Конфликт при слиянии

Покажите, чем слияние `max` отличается от LWW для счётчика «просмотры».

<details><summary>Подсказка</summary>

Два реплики независимо прибавили по 1.

</details>

<details><summary>Решение</summary>

Оба правила дают 1 вместо 2: потеря. Нужен счётчик, сходящийся без потерь (G-Counter, [модуль 11](../11-crdt/overview.ru.md)).

</details>

## 4. Причинная доставка с вектором

Замените список `deps` векторными часами и доставляйте обновление, когда вектор реплики ≥ вектору зависимостей.

<details><summary>Подсказка</summary>

Сравнение покомпонентное.

</details>

<details><summary>Решение</summary>

Условие доставки: `V_update[i] == V_replica[i] + 1` для отправителя и `V_update[j] <= V_replica[j]` для остальных.

</details>

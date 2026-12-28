---
title: "Упражнения: распределённые транзакции"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
status: draft
updated: 2026-12-28
---

# Упражнения: распределённые транзакции

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование и разбор; ответы — под спойлерами.

## 1. Откат по голосу

Покажите, что один голос «нет» откатывает всех, даже если остальные подготовились.

<details><summary>Подсказка</summary>

Вспомните правило решения координатора.

</details>

<details><summary>Решение</summary>

Решение координатора — abort, все состояния `aborted`: фиксация требует «да» от каждого.

</details>

## 2. Таймаут участника

Добавьте участнику таймаут: после него в `prepared` он спрашивает пиров. Когда он может решить?

<details><summary>Подсказка</summary>

Вспомните протокол завершения: опрос пиров.

</details>

<details><summary>Решение</summary>

Только если кто-то `committed`/`aborted`/`init`; если все `prepared` — блокировка.

</details>

## 3. Сага с двумя сбоями

Компенсация тоже может упасть; как это обработать?

<details><summary>Подсказка</summary>

Повторяйте компенсацию.

</details>

<details><summary>Решение</summary>

Компенсации идемпотентны и повторяются до успеха; журнал саги хранится устойчиво.

</details>

## 4. Inbox

Спроектируйте для потребителя таблицу обработанных идентификаторов в той же транзакции, что и эффект.

<details><summary>Подсказка</summary>

Сначала проверьте ключ, потом примените.

</details>

<details><summary>Решение</summary>

Повторное сообщение с тем же id пропускается: эффект один раз, даже при сбое после применения.

</details>

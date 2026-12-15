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
updated: 2026-12-15
---

# Упражнения: распределённые транзакции

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Откат по голосу

Покажите, что один голос «нет» откатывает всех, даже если остальные подготовились.

<details><summary>Подсказка</summary>

Используйте `Participant(name, can_commit=False)`.

</details>

<details><summary>Решение</summary>

`two_pc` вернёт `abort`, все состояния `aborted`.

</details>

## 2. Таймаут участника

Добавьте участнику таймаут: после него в `prepared` он спрашивает пиров. Когда он может решить?

<details><summary>Подсказка</summary>

Используйте `ask_peers`.

</details>

<details><summary>Решение</summary>

Только если кто-то `committed`/`aborted`/`init`; если все `prepared` — блокировка.

</details>

## 3. Сага с двумя сбоями

Сделайте так, чтобы компенсация тоже могла упасть; как это обработать?

<details><summary>Подсказка</summary>

Повторяйте компенсацию.

</details>

<details><summary>Решение</summary>

Компенсации идемпотентны и повторяются до успеха; журнал саги хранится устойчиво.

</details>

## 4. Inbox

Добавьте потребителю таблицу `seen` в той же транзакции, что и эффект.

<details><summary>Подсказка</summary>

Сначала проверьте ключ, потом примените.

</details>

<details><summary>Решение</summary>

Повторное сообщение с тем же id пропускается: эффект один раз, даже при сбое после применения.

</details>

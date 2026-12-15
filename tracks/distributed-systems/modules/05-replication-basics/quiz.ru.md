---
title: "Квиз: основы репликации"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
status: draft
updated: 2026-12-15
---

# Квиз: основы репликации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая доля чтений устарела при `N=3, W=1, R=1`?

- A) 0
- B) 12%
- C) 67%
- D) 100%

<details><summary>Ответ</summary>

**C.** Пересечения нет. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какое условие гарантирует пересечение множеств записи и чтения?

- A) `W + R > N`
- B) `W + R = N`
- C) `W = 1`
- D) `R = 1`

<details><summary>Ответ</summary>

**A.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что происходит при записи с `W=3`, если живы 2 реплики?

- A) принимается
- B) принимается позже
- C) принимается частично
- D) отклоняется

<details><summary>Ответ</summary>

**D.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какая репликация может потерять подтверждённую запись?

- A) синхронная
- B) асинхронная
- C) кворумная всегда
- D) никакая

<details><summary>Ответ</summary>

**B.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 С какого узла читают в цепочечной репликации?

- A) с головы
- B) с хвоста
- C) с любого
- D) со среднего

<details><summary>Ответ</summary>

**B.** Хвост видит принятые всеми. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что сделало хранилище с записью эпохи 1 после эпохи 2 при ограждении?

- A) приняло
- B) приняло с предупреждением
- C) удалило данные
- D) отклонило

<details><summary>Ответ</summary>

**D.** `REJECTED (stale epoch 1 < 2)`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 На чём основана репликация конечного автомата?

- A) одинаковой последовательности команд на детерминированных автоматах
- B) случайном порядке
- C) разных часах
- D) общей памяти

<details><summary>Ответ</summary>

**A.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сколько отказов записи переживает `N=5, W=3`?

- A) 0
- B) 1
- C) 2
- D) 3

<details><summary>Ответ</summary>

**C.** `N − W = 2`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Чем плохо чтение с отставшей реплики после записи?

- A) ничем
- B) можно не увидеть свою запись
- C) данные шифруются
- D) запись удаляется

<details><summary>Ответ</summary>

**B.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Гарантирует ли `W + R > N` линеаризуемость?

- A) да всегда
- B) да при чётном N
- C) нет, аномалии возможны при параллельных операциях
- D) нет, но только при отказах

<details><summary>Ответ</summary>

**C.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что теряет sloppy quorum?

- A) гарантию пересечения
- B) доступность
- C) скорость
- D) память

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Сколько реплик нужно, чтобы пережить f отказов при большинстве?

- A) f
- B) f + 1
- C) 3f
- D) 2f + 1

<details><summary>Ответ</summary>

**D.** `N = 2f + 1`. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

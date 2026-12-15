---
title: "Квиз: консенсус и Raft"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
status: draft
updated: 2026-12-15
---

# Квиз: консенсус и Raft

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько голосов нужно для лидера в кластере из 5 узлов?

- A) 2
- B) 3
- C) 4
- D) 5

<details><summary>Ответ</summary>

**B.** Большинство. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Зачем случайные таймауты выборов?

- A) быстрее сеть
- B) меньше памяти
- C) шифрование
- D) не расщеплять голоса

<details><summary>Ответ</summary>

**D.** Одинаковые — вечные выборы. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Когда запись зафиксирована?

- A) когда она на большинстве узлов
- B) когда её записал лидер
- C) когда её прочитал клиент
- D) когда прошёл таймаут

<details><summary>Ответ</summary>

**A.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сколько раз узел голосует за срок?

- A) сколько угодно
- B) дважды
- C) один раз
- D) ни разу

<details><summary>Ответ</summary>

**C.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что стало с `commit`, когда остался один лидер?

- A) остался 1: нет большинства
- B) вырос до 2
- C) стал 0
- D) вырос до 3

<details><summary>Ответ</summary>

**A.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что стало с `lost-write` после разрыва сети?

- A) зафиксирована
- B) передана новому лидеру
- C) перезаписана журналом нового лидера
- D) сохранена на всех

<details><summary>Ответ</summary>

**C.** Не зафиксирована. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что проверяет голосующий узел у кандидата?

- A) адрес
- B) версию
- C) имя
- D) не менее ли актуален его журнал

<details><summary>Ответ</summary>

**D.** `(lt, li) >= (my_lt, my_li)`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает старый лидер, увидев больший срок?

- A) остаётся лидером
- B) становится ведомым
- C) падает
- D) перезапускает выборы

<details><summary>Ответ</summary>

**B.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Какое число узлов рекомендуют?

- A) нечётное (3, 5)
- B) чётное
- C) любое
- D) 1

<details><summary>Ответ</summary>

**A.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Как Raft обходит FLP?

- A) игнорирует
- B) исключает отказы
- C) частичная синхронность: таймауты и случайность
- D) использует GPS

<details><summary>Ответ</summary>

**C.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Записи какого срока лидер фиксирует по числу копий?

- A) только текущего
- B) любого
- C) только прошлого
- D) никакого

<details><summary>Ответ</summary>

**A.** ⚠️ по статье. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что нужно сохранять на диск до ответа?

- A) только журнал
- B) только срок
- C) ничего
- D) term, voted_for и журнал

<details><summary>Ответ</summary>

**D.** ⚠️ по статье. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

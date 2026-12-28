---
title: "Квиз: время и порядок событий"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
status: draft
updated: 2026-12-28
---

# Квиз: время и порядок событий

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что произошло в примере LWW?

- A) запись B сохранена
- B) обе записи сохранены
- C) поздняя запись B потеряна из-за часов A
- D) ошибка записи

<details><summary>Ответ</summary>

**C.** Метка A 1050 > метки B 1020. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что значит, что события конкурентны?

- A) нет причинной связи между ними
- B) они произошли одновременно
- C) одно раньше другого
- D) одинаковые метки

<details><summary>Ответ</summary>

**A.** Не «одновременно». См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что верно для часов Лэмпорта?

- A) `L(a) < L(b) ⇒ a → b`
- B) распознают конкурентность
- C) равны физическому
- D) `a → b ⇒ L(a) < L(b)`

<details><summary>Ответ</summary>

**D.** Обратное неверно. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как разрешают ничьи в полном порядке Лэмпорта?

- A) случайно
- B) по идентификатору процесса
- C) по физическому времени
- D) никак

<details><summary>Ответ</summary>

**B.** Пара (метка, pid). См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Чем HLC лучше чистых часов Лэмпорта?

- A) меньше памяти
- B) близок к физическому времени и не идёт назад
- C) распознаёт конкурентность
- D) не требует сообщений

<details><summary>Ответ</summary>

**B.** `(wall, counter)`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что показал HLC после шага физических часов назад?

- A) 990
- B) 0
- C) (990, 0)
- D) (1005, 1)

<details><summary>Ответ</summary>

**D.** Метка не уменьшилась. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что используют для распознавания конфликтов в системах без лидера?

- A) версионные (векторные) часы
- B) LWW
- C) NTP
- D) только физические метки

<details><summary>Ответ</summary>

**A.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем измерять интервалы внутри процесса?

- A) настенными часами
- B) часами Лэмпорта
- C) монотонными часами
- D) NTP

<details><summary>Ответ</summary>

**C.** Не идут назад. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Размер векторных часов растёт с…

- A) числом событий
- B) числом процессов
- C) временем
- D) числом ключей

<details><summary>Ответ</summary>

**B.** O(n). См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что даст сравнение векторов `(2,1,0)` и `(0,0,1)`?

- A) before
- B) after
- C) concurrent
- D) equal

<details><summary>Ответ</summary>

**C.** Ни один не ≤ другому. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Чем рискует усечение векторных часов?

- A) ложной конкурентностью
- B) потерей сообщений
- C) сбоем NTP
- D) ничем

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Как Spanner обходит расхождение часов?

- A) логическими часами
- B) игнорирует
- C) векторами
- D) интервалом TrueTime и ожиданием фиксации

<details><summary>Ответ</summary>

**D.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

---
title: "Квиз: блокировки и изоляция"
lang: ru
track: databases-internals
kind: module
doc: quiz
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
status: draft
updated: 2026-12-15
---

# Квиз: блокировки и изоляция

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая пара блокировок совместима?

- A) X и X
- B) S и S
- C) S и X
- D) никакая

<details><summary>Ответ</summary>

**B.** Читатели делят разделяемую блокировку; запись исключительна. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `SKIP LOCKED`?

- A) пропускает строки, заблокированные другими
- B) ждёт любую блокировку
- C) снимает чужие блокировки
- D) отменяет транзакцию

<details><summary>Ответ</summary>

**A.** Второй обработчик взял задачу 2, не дожидаясь задачи 1. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что показал `pg_locks` после `UPDATE` трёх строк?

- A) три блокировки строк
- B) блокировку базы
- C) ничего
- D) блокировки таблицы и индекса и номер транзакции, без строк

<details><summary>Ответ</summary>

**D.** Блокировка строк записана в `xmax`. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Почему последний `SELECT` ждал в сценарии с `ALTER TABLE`?

- A) таблица была удалена
- B) `SELECT` всегда ждёт
- C) встал в очередь за ждущим `ALTER TABLE`
- D) транзакция S1 писала

<details><summary>Ответ</summary>

**C.** Очередь блокировок: запрос ждёт несовместимого впереди. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что показывает цикл `['T1', 'T2']` в графе ожиданий?

- A) T1 завершилась
- B) блокировки совместимы
- C) взаимную блокировку
- D) ошибку в графе

<details><summary>Ответ</summary>

**C.** Каждая ждёт блокировку другой. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как избежать взаимных блокировок при обновлении нескольких строк?

- A) брать блокировки в одном порядке, например по возрастанию `id`
- B) увеличить `deadlock_timeout`
- C) использовать `NOWAIT`
- D) отключить транзакции

<details><summary>Ответ</summary>

**A.** Единый порядок исключает цикл. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько дежурных осталось после `REPEATABLE READ` в сценарии перекоса записи?

- A) 2
- B) 1
- C) зависит от порядка
- D) 0

<details><summary>Ответ</summary>

**D.** Обе транзакции зафиксировались: инвариант нарушен. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делать после `could not serialize access … pivot`?

- A) игнорировать
- B) повторить транзакцию
- C) понизить уровень изоляции
- D) перезапустить сервер

<details><summary>Ответ</summary>

**B.** Это штатный отказ SSI (`40001`). См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что увидела S2 после `FOR UPDATE` и коммита S1?

- A) только врача 2: условие перепроверено
- B) обоих врачей
- C) ничего
- D) ошибку

<details><summary>Ответ</summary>

**A.** Перепроверка `WHERE` на новой версии. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что такое опасная структура в SSI?

- A) две блокировки на одной строке
- B) цикл блокировок
- C) две подряд rw-зависимости, где последняя транзакция зафиксирована первой
- D) две записи подряд

<details><summary>Ответ</summary>

**C.** Тогда одну транзакцию отменяют. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Почему `FOR UPDATE` не защищает от фантомов?

- A) блокирует только существующие строки
- B) не работает на `READ COMMITTED`
- C) блокирует всю таблицу
- D) потому что медленный

<details><summary>Ответ</summary>

**A.** Новые подходящие строки можно вставить. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что делают SIREAD-блокировки?

- A) блокируют чтение
- B) блокируют запись
- C) ускоряют индексы
- D) запоминают прочитанное для поиска rw-зависимостей и ничего не блокируют

<details><summary>Ответ</summary>

**D.** Это основа SSI. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

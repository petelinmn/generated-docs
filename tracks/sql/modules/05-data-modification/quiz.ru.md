---
title: "Квиз: изменение данных"
lang: ru
track: sql
kind: module
doc: quiz
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
status: draft
updated: 2026-12-15
---

# Квиз: изменение данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что даёт `RETURNING` после `INSERT`?

- A) ничего
- B) значения вставленных строк
- C) план запроса
- D) число блокировок

<details><summary>Ответ</summary>

**B.** Например, сгенерированный `id`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `UPDATE` без `WHERE`?

- A) ничего
- B) ошибка
- C) только первую строку
- D) меняет все строки

<details><summary>Ответ</summary>

**D.** Опасно.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что значит `GENERATED ALWAYS AS IDENTITY`?

- A) значение генерирует база, вручную нельзя
- B) значение вводится вручную
- C) столбец уникален только в таблице
- D) столбец шифруется

<details><summary>Ответ</summary>

**A.** Нужен `OVERRIDING SYSTEM VALUE`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `ROLLBACK`?

- A) фиксирует
- B) удаляет таблицу
- C) отменяет изменения транзакции
- D) перезапускает сервер

<details><summary>Ответ</summary>

**C.** Данные вернулись.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какая команда добавляет строки?

- A) `SELECT`
- B) `INSERT`
- C) `ALTER`
- D) `GRANT`

<details><summary>Ответ</summary>

**B.** Можно несколько за раз.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что вернёт `ON CONFLICT DO NOTHING ... RETURNING id` при конфликте?

- A) id существующей строки
- B) ошибку
- C) ничего
- D) все строки

<details><summary>Ответ</summary>

**C.** Проверено: 0 строк.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что такое `EXCLUDED`?

- A) строка, которую пытались вставить
- B) удалённая строка
- C) таблица-источник MERGE
- D) индекс

<details><summary>Ответ</summary>

**A.** Используется в `DO UPDATE`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как посмотреть, что `MERGE` сделал со строкой?

- A) нельзя
- B) `EXPLAIN`
- C) `COUNT`
- D) `RETURNING merge_action()`

<details><summary>Ответ</summary>

**D.** PostgreSQL 17.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Почему в `id` бывают пропуски?

- A) баг
- B) последовательности не откатываются
- C) из-за индекса
- D) из-за `NULL`

<details><summary>Ответ</summary>

**B.** Не полагайтесь на непрерывность.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что делает `DELETE ... USING`?

- A) удаляет таблицу
- B) сортирует
- C) удаляет строки по условию на другой таблице
- D) копирует

<details><summary>Ответ</summary>

**C.** Аналог соединения.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что происходит со старой версией строки при `UPDATE` в PostgreSQL?

- A) удаляется сразу
- B) остаётся навсегда
- C) шифруется
- D) помечается устаревшей, убирается `VACUUM`

<details><summary>Ответ</summary>

**D.** MVCC.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Чем `MERGE` рискует при конкурентной вставке?

- A) нарушением уникальности и ошибкой
- B) потерей таблицы
- C) ничем
- D) автоматическим `UPSERT`

<details><summary>Ответ</summary>

**A.** `ON CONFLICT` надёжнее для upsert.
→ [Экспертная](expert.ru.md)

</details>

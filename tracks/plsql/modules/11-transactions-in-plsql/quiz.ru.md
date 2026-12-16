---
title: "Квиз: транзакции в PL/SQL"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
status: draft
updated: 2026-12-16
---

# Квиз: транзакции в PL/SQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что отменит необработанная ошибка в процедуре?

- A) Ничего
- B) Только последний DDL
- C) Изменения этого вызова
- D) Всю транзакцию всегда

<details><summary>Ответ</summary>

**C.** Атомарность уровня оператора.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `ROLLBACK TO x`?

- A) Фиксирует
- B) Завершает сеанс
- C) Удаляет таблицу
- D) Отменяет изменения после `x`

<details><summary>Ответ</summary>

**D.** Частичный откат.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Когда снимаются блокировки строк?

- A) При `COMMIT` или `ROLLBACK`
- B) Сразу после `UPDATE`
- C) При чтении
- D) Никогда

<details><summary>Ответ</summary>

**A.** Конец транзакции.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `NOWAIT`?

- A) Фиксирует
- B) Сразу даёт ошибку, если строка занята
- C) Ждёт вечно
- D) Пропускает

<details><summary>Ответ</summary>

**B.** ORA-00054.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает `SKIP LOCKED`?

- A) Ждёт
- B) Даёт ошибку
- C) Пропускает занятые строки
- D) Снимает чужую блокировку

<details><summary>Ответ</summary>

**C.** Очереди.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Видит ли автономная транзакция незафиксированное вызывающей?

- A) Да
- B) Только `SELECT`
- C) Только свои столбцы
- D) Нет

<details><summary>Ответ</summary>

**D.** Отдельная транзакция.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Ошибка перехвачена и не проброшена. Изменения до неё?

- A) Остаются в транзакции
- B) Откатаны
- C) Зафиксированы
- D) Удалены

<details><summary>Ответ</summary>

**A.** Решает код.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как ловить чужое изменение без блокировки?

- A) Индекс
- B) Столбец версии
- C) `NOCOPY`
- D) `DETERMINISTIC`

<details><summary>Ответ</summary>

**B.** Проверка `SQL%ROWCOUNT`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что отменяет ORA-00060?

- A) Сеанс
- B) Ничего не отменяет
- C) Один оператор
- D) Всю транзакцию

<details><summary>Ответ</summary>

**C.** Нужен откат кодом.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что повторять после ORA-08177?

- A) Только `UPDATE`
- B) Только `COMMIT`
- C) Ничего
- D) Всю транзакцию с чтением

<details><summary>Ответ</summary>

**D.** Данные устарели.
→ [Экспертная](expert.ru.md)

</details>

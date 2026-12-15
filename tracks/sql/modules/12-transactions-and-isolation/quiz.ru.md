---
title: "Квиз: транзакции и изоляция"
lang: ru
track: sql
kind: module
doc: quiz
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
status: draft
updated: 2026-12-15
---

# Квиз: транзакции и изоляция

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что означает «A» в ACID?

- A) доступность
- B) авторизация
- C) атомарность: всё или ничего
- D) архивирование

<details><summary>Ответ</summary>

**C.** Транзакция откатывается целиком.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что будет после ошибки внутри `BEGIN`?

- A) транзакция прервана, нужен `ROLLBACK`
- B) следующие команды выполнятся
- C) данные сохранятся
- D) сервер перезапустится

<details><summary>Ответ</summary>

**A.** «current transaction is aborted».
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какой уровень изоляции в PostgreSQL по умолчанию?

- A) `SERIALIZABLE`
- B) `REPEATABLE READ`
- C) `READ UNCOMMITTED`
- D) `READ COMMITTED`

<details><summary>Ответ</summary>

**D.** Проверено `SHOW`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `SAVEPOINT`?

- A) фиксирует транзакцию
- B) позволяет откатить часть транзакции
- C) создаёт копию таблицы
- D) блокирует таблицу

<details><summary>Ответ</summary>

**B.** `ROLLBACK TO s1`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Увидит ли сессия незафиксированные изменения другой?

- A) да, всегда
- B) только при `SERIALIZABLE`
- C) нет, в PostgreSQL грязных чтений нет
- D) только для `UPDATE`

<details><summary>Ответ</summary>

**C.** Даже при `READ UNCOMMITTED`.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Почему итог 150, а не 160 в примере потерянного обновления?

- A) баг PostgreSQL
- B) приложение записало вычисленное значение, затерев чужое изменение
- C) отказал диск
- D) `CHECK` сработал

<details><summary>Ответ</summary>

**B.** Нужен `balance = balance + n`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как ведёт себя `FOR UPDATE` при занятой строке без `NOWAIT`?

- A) сразу ошибка
- B) пропускает
- C) возвращает старое значение
- D) ждёт освобождения и читает новое

<details><summary>Ответ</summary>

**D.** Проверено: 150.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какой уровень ловит write skew?

- A) `SERIALIZABLE`
- B) `REPEATABLE READ`
- C) `READ COMMITTED`
- D) никакой

<details><summary>Ответ</summary>

**A.** С повтором при `40001`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Как предотвратить deadlock между двумя переводами?

- A) увеличить `work_mem`
- B) добавить индекс
- C) блокировать счета в одном порядке
- D) использовать `TRUNCATE`

<details><summary>Ответ</summary>

**C.** Например, по возрастанию `id`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Для чего `SKIP LOCKED`?

- A) ускорить `INSERT`
- B) очереди: каждый воркер берёт свободные строки
- C) сортировка
- D) удаление дублей

<details><summary>Ответ</summary>

**B.** Проверено: вернулась только строка 2.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что делает транзакцию на `REPEATABLE READ` «снимковой»?

- A) блокировка таблицы
- B) копия всей базы
- C) журнал
- D) единый снимок видимости на транзакцию

<details><summary>Ответ</summary>

**D.** Берётся на первой команде.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Где в PostgreSQL хранятся блокировки строк?

- A) в версии строки на странице
- B) в общей таблице блокировок в памяти
- C) в WAL
- D) в `pg_class`

<details><summary>Ответ</summary>

**A.** Поэтому их число не ограничено памятью.
→ [Экспертная](expert.ru.md)

</details>

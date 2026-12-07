---
title: "Квиз: 13 · Базы данных"
lang: ru
track: golang
kind: module
doc: quiz
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-07
---

# Квиз: 13 · Базы данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `Scan` значения `NULL` в `string`:

- A) Строка `NULL`
- B) Ошибка
- C) Пустая строка
- D) Паника

<details><summary>Ответ</summary>

**B.** Нужен тип, умеющий `NULL`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что безопасно от инъекции?

- A) `Query(fmt.Sprintf("… = '%s'", name))`
- B) `Query("… = " + strconv.Quote(name))`
- C) `Query("… WHERE name = ?", name)`
- D) `Query("… WHERE name = '" + name + "'")`

<details><summary>Ответ</summary>

**C.** Значение не становится частью SQL.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Команда `DELETE` выполняется через:

- A) `Query` без `Close`
- B) `QueryRow`
- C) `Prepare`
- D) `Exec`

<details><summary>Ответ</summary>

**D.** `Exec` не возвращает строк.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `Commit` прошёл, затем сработал `defer tx.Rollback()`:

- A) Данные остаются
- B) Всё откатится
- C) Паника
- D) Соединение закроется

<details><summary>Ответ</summary>

**A.** `Rollback` вернёт ошибку, которую игнорируют.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Пул из 1 соединения, `rows` не закрыты, новый запрос с дедлайном:

- A) Паника
- B) `context deadline exceeded`
- C) Сразу выполнится
- D) Откроется второе соединение

<details><summary>Ответ</summary>

**B.** Ждёт освобождения соединения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какая метрика показывает нехватку соединений?

- A) `LastInsertId`
- B) `NumGoroutine`
- C) `Stats().WaitCount`
- D) `RowsAffected`

<details><summary>Ответ</summary>

**C.** Это число ожиданий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `ExecContext` с уже отменённым контекстом:

- A) Выполнит команду
- B) Проигнорирует контекст
- C) Паникует
- D) Вернёт `context.Canceled`

<details><summary>Ответ</summary>

**D.** Проверка идёт до выполнения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `SetMaxOpenConns` по умолчанию:

- A) Без ограничения
- B) 2
- C) 10
- D) Число CPU

<details><summary>Ответ</summary>

**A.** 2 — это простаивающие.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Имя столбца для сортировки от пользователя:

- A) Обернуть в кавычки вручную
- B) Выбирать из списка разрешённых
- C) Передать параметром `?`
- D) Склеить как есть

<details><summary>Ответ</summary>

**B.** Параметр — это значение, не идентификатор.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Получить id новой строки в PostgreSQL:

- A) `RowsAffected`
- B) `db.Stats()`
- C) `INSERT … RETURNING id`
- D) `LastInsertId`

<details><summary>Ответ</summary>

**C.** Драйверы PostgreSQL не дают `LastInsertId`.
→ [Экспертная теория](expert.ru.md)

</details>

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
updated: 2026-12-08
---

# Квиз: 13 · Базы данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `sql.Open` вернул `nil` ошибку. Это значит:

- A) Таблицы существуют
- B) Не обязательно есть соединение
- C) База доступна
- D) Пароль проверен

<details><summary>Ответ</summary>

**B.** Проверяет `Ping`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `Scan` значения `NULL` в `string`:

- A) Паника
- B) Строка `NULL`
- C) Ошибка
- D) Пустая строка

<details><summary>Ответ</summary>

**C.** Нужен тип, умеющий `NULL`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что безопасно от инъекции?

- A) `Query("… WHERE name = '" + name + "'")`
- B) `Query(fmt.Sprintf("… = '%s'", name))`
- C) `Query("… = " + strconv.Quote(name))`
- D) `Query("… WHERE name = ?", name)`

<details><summary>Ответ</summary>

**D.** Значение не становится частью SQL.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Команда `DELETE` выполняется через:

- A) `Exec`
- B) `Query` без `Close`
- C) `QueryRow`
- D) `Prepare`

<details><summary>Ответ</summary>

**A.** `Exec` не возвращает строк.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `Commit` прошёл, затем сработал `defer tx.Rollback()`:

- A) Соединение закроется
- B) Данные остаются
- C) Всё откатится
- D) Паника

<details><summary>Ответ</summary>

**B.** `Rollback` вернёт ошибку, которую игнорируют.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Пул из 1 соединения, `rows` не закрыты, новый запрос с дедлайном:

- A) Откроется второе соединение
- B) Паника
- C) `context deadline exceeded`
- D) Сразу выполнится

<details><summary>Ответ</summary>

**C.** Ждёт освобождения соединения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какая метрика показывает нехватку соединений?

- A) `RowsAffected`
- B) `LastInsertId`
- C) `NumGoroutine`
- D) `Stats().WaitCount`

<details><summary>Ответ</summary>

**D.** Это число ожиданий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `ExecContext` с уже отменённым контекстом:

- A) Вернёт `context.Canceled`
- B) Выполнит команду
- C) Проигнорирует контекст
- D) Паникует

<details><summary>Ответ</summary>

**A.** Проверка идёт до выполнения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `SetMaxOpenConns` по умолчанию:

- A) Число CPU
- B) Без ограничения
- C) 2
- D) 10

<details><summary>Ответ</summary>

**B.** 2 — это простаивающие.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Имя столбца для сортировки от пользователя:

- A) Склеить как есть
- B) Обернуть в кавычки вручную
- C) Выбирать из списка разрешённых
- D) Передать параметром `?`

<details><summary>Ответ</summary>

**C.** Параметр — это значение, не идентификатор.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Получить id новой строки в PostgreSQL:

- A) `LastInsertId`
- B) `RowsAffected`
- C) `db.Stats()`
- D) `INSERT … RETURNING id`

<details><summary>Ответ</summary>

**D.** Драйверы PostgreSQL не дают `LastInsertId`.
→ [Экспертная теория](expert.ru.md)

</details>

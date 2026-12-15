---
title: "Квиз: сырой SQL"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
status: draft
updated: 2026-12-15
---

# Квиз: сырой SQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что происходит с `{min}` в `FromSql($"... WHERE Stock >= {min}")`?

- A) вставляется в текст SQL
- B) становится параметром `@p0`
- C) игнорируется
- D) вызывает ошибку

<details><summary>Ответ</summary>

**B.** Проверено в тексте команды: `Stock >= @p0`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернёт инъекция `x' OR '1'='1` через `FromSqlRaw` с конкатенацией?

- A) 0 строк
- B) все строки
- C) исключение
- D) одну строку

<details><summary>Ответ</summary>

**B.** Проверено: `6` вместо `0` при параметре.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Можно ли добавить `Where` и `OrderBy` к результату `FromSql`?

- A) нет
- B) да, сырой SQL станет подзапросом
- C) только `Where`
- D) только в памяти

<details><summary>Ответ</summary>

**B.** `FROM ( SELECT * FROM Products ) AS "e" WHERE ...`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что будет, если `SELECT Id, Name FROM Products` материализовать как `Product`?

- A) лишние поля `null`
- B) `InvalidOperationException`
- C) значения по умолчанию
- D) пустой список

<details><summary>Ответ</summary>

**B.** Нужны все столбцы сущности.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как называется столбец скалярного результата `SqlQuery<int>`?

- A) `Result`
- B) `Value`
- C) `Column1`
- D) любое имя

<details><summary>Ответ</summary>

**B.** `SELECT Stock AS Value ...`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что возвращает `ExecuteSql`?

- A) набор сущностей
- B) число затронутых строк
- C) `void`
- D) идентификатор команды

<details><summary>Ответ</summary>

**B.** Для категории из двух товаров — `2`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как безопасно использовать имя столбца из запроса пользователя?

- A) передать параметром
- B) сверить с белым списком
- C) экранировать кавычки
- D) привести к нижнему регистру

<details><summary>Ответ</summary>

**B.** Идентификаторы параметром не передаются.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Обновится ли `robot.Price` в памяти после `ExecuteSql("UPDATE ...")`?

- A) да
- B) нет
- C) только после `SaveChanges`
- D) только для `AsNoTracking`

<details><summary>Ответ</summary>

**B.** Проверено: `25` в памяти, `26` в базе.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что делает `HasNoKey().ToView("CategoryStock")`?

- A) создаёт представление в базе
- B) связывает сущность без ключа с существующим представлением
- C) делает сущность изменяемой
- D) отключает миграции

<details><summary>Ответ</summary>

**B.** Представление нужно создать самим; сущность только читается.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему `Price >= 30` в сыром SQL на SQLite вернул товар за 5?

- A) ошибка округления
- B) `decimal` хранится как текст и сравнивается как текст
- C) фильтр игнорируется
- D) это баг теста

<details><summary>Ответ</summary>

**B.** `'5' >= '30'` истинно; в LINQ работает `ef_compare`.
→ [Экспертная](expert.ru.md)

</details>

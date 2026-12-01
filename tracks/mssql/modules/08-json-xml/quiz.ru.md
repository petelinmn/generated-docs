---
title: "Квиз: JSON и XML"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: JSON и XML

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранят JSON в 2022?

<details><summary>Ответ</summary>

В `nvarchar`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Функция для скаляра?

<details><summary>Ответ</summary>

`JSON_VALUE`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `JSON_VALUE` по объекту вернёт?

<details><summary>Ответ</summary>

`NULL`: это не скаляр. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как запретить невалидный JSON?

<details><summary>Ответ</summary>

`CHECK (ISJSON(doc) = 1)`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `OPENJSON` без `WITH`?

<details><summary>Ответ</summary>

Строки `key`, `value`, `type`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `JSON_ARRAY(1,NULL,2)`?

<details><summary>Ответ</summary>

`[1,2]`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите проблему: индекс на вычисляемом столбце есть, а `WHERE JSON_VALUE(doc,'$.customer')=N'x'` сканирует.

<details><summary>Ответ</summary>

Выражение не совпадает с определением (там `CAST`); фильтруйте по столбцу. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как добавить элемент в массив?

<details><summary>Ответ</summary>

`JSON_MODIFY` с `append`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Значение длиннее 4000 символов через `JSON_VALUE`?

<details><summary>Ответ</summary>

`NULL` в lax. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Отметьте методы типа `xml`

- [ ] A) `value`
- [ ] B) `nodes`
- [ ] C) `OPENXML_VALUE`
- [ ] D) `exist`

<details><summary>Ответ</summary>

**A, B, D.** → [Экспертная теория](expert.ru.md)

</details>

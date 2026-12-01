---
title: "JSON и XML: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# JSON и XML: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Режимы lax и strict

В пути можно указать режим: `lax` (по умолчанию) возвращает `NULL` при отсутствии, `strict` — ошибку.

```sql
SELECT JSON_VALUE(N'{}', '$.zzz');          -- NULL
SELECT JSON_VALUE(N'{}', 'strict $.zzz');   -- error 13608
```

## Справочник

| Функция | Назначение |
|---|---|
| `ISJSON` | проверка |
| `JSON_VALUE` | скаляр |
| `JSON_QUERY` | фрагмент |
| `JSON_MODIFY` | изменённая копия |
| `JSON_PATH_EXISTS` (2022) | есть ли путь |
| `JSON_OBJECT`, `JSON_ARRAY` (2022) | построение |
| `OPENJSON` | в строки |
| `FOR JSON AUTO / PATH` | из строк |

`type` в `OPENJSON`: 0 — null, 1 — строка, 2 — число, 3 — логическое, 4 — массив, 5 — объект.

## XML

Есть отдельный тип `xml` со своими методами и XML-индексами.

```sql
DECLARE @x xml = N'<r><item id="1">A</item><item id="2">B</item></r>';
SELECT @x.value('(/r/item/@id)[2]', 'int'),            -- 2
       @x.value('(/r/item)[1]', 'nvarchar(10)'),       -- A
       @x.exist('/r/item[@id="3"]');                   -- 0
SELECT n.value('@id', 'int'), n.value('.', 'nvarchar(10)')
FROM @x.nodes('/r/item') AS t(n);                      -- (1, A), (2, B)
```

Методы: `value`, `query`, `exist`, `nodes`, `modify`. Построить XML можно `FOR XML PATH`.

## Подвохи

- `JSON_VALUE` возвращает не больше 4000 символов: более длинное значение даёт `NULL` в режиме lax. Берите `OPENJSON ... WITH (nvarchar(max))`.
- `JSON_MODIFY` со значением `NULL` в lax **удаляет** свойство.
- Результат `JSON_VALUE` — строка: числа сравнивайте после `CAST`.
- Вложенный JSON-текст экранируется; чтобы вставить его как объект, оберните в `JSON_QUERY`.

## Компромиссы

| | Столбцы | JSON | XML |
|---|---|---|---|
| схема | жёсткая | свободная | может проверяться XSD |
| поиск | индексы | через вычисляемые столбцы | XML-индексы |
| когда | основные данные | редкие и разнородные атрибуты | интеграция с XML-системами |

## Вопросы с собеседований

**1. Есть ли тип `json` в SQL Server 2022?**

<details><summary>Ответ</summary>

Нет, хранится в `nvarchar`.

</details>

**2. `JSON_VALUE` против `JSON_QUERY`?**

<details><summary>Ответ</summary>

Скаляр против объекта или массива.

</details>

**3. Как проиндексировать свойство?**

<details><summary>Ответ</summary>

Вычисляемый столбец и индекс.

</details>

**4. Что делает `strict`?**

<details><summary>Ответ</summary>

Превращает отсутствие пути в ошибку.

</details>

**5. Подвох: как удалить свойство?**

<details><summary>Ответ</summary>

`JSON_MODIFY(..., NULL)` в режиме lax.

</details>

**6. Что даёт `OPENJSON ... WITH`?**

<details><summary>Ответ</summary>

Типизированные столбцы.

</details>

**7. Как проверить входные данные?**

<details><summary>Ответ</summary>

Ограничение `CHECK (ISJSON(doc) = 1)`; структуру проверяют отдельно.

</details>

**8. Когда JSON плох?**

<details><summary>Ответ</summary>

Когда по полям соединяют, фильтруют и накладывают ограничения.

</details>

**9. Какие методы есть у `xml`?**

<details><summary>Ответ</summary>

`value`, `query`, `exist`, `nodes`, `modify`.

</details>

**10. Почему длинная строка из `JSON_VALUE` стала `NULL`?**

<details><summary>Ответ</summary>

Предел 4000 символов.

</details>

## Шпаргалка

- Проверяйте `ISJSON`.
- Фильтруйте по вычисляемому столбцу.
- Длинные значения — `OPENJSON`.

## Источники

- [JSON path expressions](https://learn.microsoft.com/sql/relational-databases/json/json-path-expressions-sql-server?view=sql-server-ver16)
- [JSON_VALUE](https://learn.microsoft.com/sql/t-sql/functions/json-value-transact-sql?view=sql-server-ver16)
- [xml data type methods](https://learn.microsoft.com/sql/t-sql/xml/xml-data-type-methods?view=sql-server-ver16)

## Связанные материалы

- [Производительность](../09-performance-plans/overview.ru.md)

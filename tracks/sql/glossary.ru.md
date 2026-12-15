---
title: "Словарь: SQL"
lang: ru
track: sql
kind: track
doc: glossary
slug: sql
tags: [sql, glossary]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Словарь: SQL

🌐 **Русский** · [English](glossary.en.md)

Краткие объяснения понятий. На сайте эти слова слегка подсвечены в тексте, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Отношение (таблица)

<!-- match: отношение, отношения, relation -->

Математический объект реляционной модели: набор строк с одинаковыми столбцами. В SQL ему соответствует таблица, хотя таблица допускает дубликаты строк. [Подробнее](modules/01-relational-model/basics.ru.md)

## Первичный ключ

<!-- match: первичный ключ, первичного ключа, PRIMARY KEY -->

Столбец или набор столбцов, однозначно идентифицирующий строку; не бывает `NULL` и дублей. [Подробнее](modules/01-relational-model/basics.ru.md)

## Внешний ключ

<!-- match: внешний ключ, внешнего ключа, FOREIGN KEY -->

Ограничение, требующее, чтобы значение ссылалось на существующую строку другой таблицы. [Подробнее](modules/01-relational-model/basics.ru.md)

## NULL

<!-- match: NULL -->

Маркер «значение неизвестно или отсутствует». Сравнение с `NULL` даёт `UNKNOWN`, а не истину или ложь. [Подробнее](modules/01-relational-model/basics.ru.md)

## Трёхзначная логика

<!-- match: трёхзначная логика, трёхзначной логики, UNKNOWN -->

Логика с тремя значениями: истина, ложь и `UNKNOWN`. `WHERE` оставляет только строки с истиной. [Подробнее](modules/01-relational-model/basics.ru.md)

## JOIN

<!-- match: JOIN, соединение, соединения, соединением -->

Соединение строк двух источников по условию: `INNER`, `LEFT`, `RIGHT`, `FULL`, `CROSS`. [Подробнее](modules/03-joins/basics.ru.md)

## Агрегатная функция

<!-- match: агрегатная функция, агрегатные функции, агрегатных функций, агрегат -->

Функция над группой строк, возвращающая одно значение: `count`, `sum`, `avg`, `min`, `max`. [Подробнее](modules/04-aggregation/basics.ru.md)

## GROUP BY

<!-- match: GROUP BY, группировка, группировки -->

Предложение, разбивающее строки на группы для агрегатных функций; `HAVING` фильтрует группы. [Подробнее](modules/04-aggregation/basics.ru.md)

## Upsert

<!-- match: upsert, ON CONFLICT -->

Вставка, которая при конфликте уникального ключа обновляет строку или пропускает её: `INSERT … ON CONFLICT`. [Подробнее](modules/05-data-modification/basics.ru.md)

## RETURNING

<!-- match: RETURNING -->

Предложение PostgreSQL, возвращающее строки, изменённые `INSERT`, `UPDATE` или `DELETE`. [Подробнее](modules/05-data-modification/basics.ru.md)

## Ограничение (constraint)

<!-- match: ограничение целостности, ограничения целостности, constraint -->

Правило, которое база проверяет сама: `NOT NULL`, `UNIQUE`, `CHECK`, `PRIMARY KEY`, `FOREIGN KEY`, `EXCLUDE`. [Подробнее](modules/06-ddl-and-constraints/basics.ru.md)

## Подзапрос

<!-- match: подзапрос, подзапроса, подзапросы, подзапросов -->

Запрос внутри другого запроса; коррелированный подзапрос ссылается на столбцы внешнего. [Подробнее](modules/07-subqueries-and-cte/basics.ru.md)

## CTE

<!-- match: CTE, табличное выражение, WITH -->

Именованный подзапрос `WITH name AS (…)`; рекурсивный CTE обходит иерархии и графы. [Подробнее](modules/07-subqueries-and-cte/basics.ru.md)

## LATERAL

<!-- match: LATERAL -->

Позволяет подзапросу в `FROM` ссылаться на столбцы предыдущих элементов `FROM` — как цикл по строкам. [Подробнее](modules/07-subqueries-and-cte/basics.ru.md)

## Оконная функция

<!-- match: оконная функция, оконные функции, оконных функций, OVER -->

Функция над окном строк (`OVER (PARTITION BY … ORDER BY …)`), не схлопывающая строки в одну. [Подробнее](modules/08-window-functions/basics.ru.md)

## Рамка окна (frame)

<!-- match: рамка окна, рамки окна, frame -->

Диапазон строк вокруг текущей внутри окна: `ROWS`, `RANGE` или `GROUPS` с границами. [Подробнее](modules/08-window-functions/basics.ru.md)

## Операции над множествами

<!-- match: UNION, INTERSECT, EXCEPT -->

`UNION`, `INTERSECT`, `EXCEPT` объединяют, пересекают и вычитают результаты запросов; `ALL` сохраняет дубликаты. [Подробнее](modules/09-set-operations-and-conditionals/basics.ru.md)

## COALESCE

<!-- match: COALESCE, NULLIF -->

`COALESCE` возвращает первый аргумент не `NULL`; `NULLIF(a, b)` даёт `NULL`, когда они равны. [Подробнее](modules/09-set-operations-and-conditionals/basics.ru.md)

## Индекс

<!-- match: индекс, индекса, индексы, индексов, индексом -->

Вспомогательная структура (чаще B-tree), ускоряющая поиск и сортировку ценой места и замедления записи. [Подробнее](modules/10-indexes/basics.ru.md)

## B-tree

<!-- match: B-tree, B-дерево -->

Сбалансированное дерево — тип индекса по умолчанию; поддерживает `=`, диапазоны и сортировку. [Подробнее](modules/10-indexes/basics.ru.md)

## Покрывающий индекс

<!-- match: покрывающий индекс, покрывающего индекса, INCLUDE -->

Индекс, содержащий все нужные запросу столбцы, так что таблицу читать не надо (`Index Only Scan`). [Подробнее](modules/10-indexes/basics.ru.md)

## План запроса

<!-- match: план запроса, плана запроса, планы запросов, EXPLAIN -->

Дерево операций, выбранное оптимизатором; `EXPLAIN` показывает его, `EXPLAIN ANALYZE` — ещё и фактические числа. [Подробнее](modules/11-query-plans/basics.ru.md)

## Статистика

<!-- match: статистика, статистики, ANALYZE -->

Сведения о распределении данных (`pg_stats`), по которым оптимизатор оценивает число строк; обновляются `ANALYZE`. [Подробнее](modules/11-query-plans/basics.ru.md)

## Транзакция

<!-- match: транзакция, транзакции, транзакций, транзакцию -->

Группа операций, выполняемых как одно целое: фиксируется (`COMMIT`) или откатывается (`ROLLBACK`). [Подробнее](modules/12-transactions-and-isolation/basics.ru.md)

## ACID

<!-- match: ACID -->

Свойства транзакций: атомарность, согласованность, изолированность, долговечность. [Подробнее](modules/12-transactions-and-isolation/basics.ru.md)

## Уровень изоляции

<!-- match: уровень изоляции, уровня изоляции, уровни изоляции, SERIALIZABLE -->

Насколько транзакция видит чужие параллельные изменения: `READ COMMITTED`, `REPEATABLE READ`, `SERIALIZABLE`. [Подробнее](modules/12-transactions-and-isolation/basics.ru.md)

## Взаимоблокировка (deadlock)

<!-- match: взаимоблокировка, взаимоблокировки, дедлок, deadlock -->

Транзакции ждут друг друга по кругу; база прерывает одну из них ошибкой. [Подробнее](modules/12-transactions-and-isolation/basics.ru.md)

## Нормализация

<!-- match: нормализация, нормализации, нормальная форма, нормальные формы -->

Организация таблиц так, чтобы каждый факт хранился один раз (1НФ, 2НФ, 3НФ, BCNF). [Подробнее](modules/13-schema-design/basics.ru.md)

## Keyset-пагинация

<!-- match: keyset-пагинация, keyset -->

Постраничный вывод от последнего ключа (`WHERE id > $last`) вместо `OFFSET`: не читает пропущенные строки. [Подробнее](modules/16-sql-in-applications/basics.ru.md)

## Gaps and islands

<!-- match: пропуски и острова, gaps and islands -->

Задача поиска непрерывных последовательностей и пропусков между ними; решается разностью `row_number()`. [Подробнее](modules/14-advanced-queries/basics.ru.md)

## Диалект SQL

<!-- match: диалект SQL, диалекты SQL, диалектов SQL, T-SQL -->

Версия языка конкретной СУБД со своими расширениями и отличиями от стандарта. [Подробнее](modules/15-dialects/basics.ru.md)

## Collation

<!-- match: collation, правила сортировки -->

Правила сравнения и сортировки строк (регистр, диакритика); определяют результат `=`, `ORDER BY`, `UNIQUE`. [Подробнее](modules/15-dialects/basics.ru.md)

## SQL-инъекция

<!-- match: SQL-инъекция, SQL-инъекции, SQL-инъекцию, инъекция -->

Атака, при которой данные пользователя становятся частью SQL-кода; лечится параметрами. [Подробнее](modules/16-sql-in-applications/basics.ru.md)

## N+1

<!-- match: N+1 -->

Антипаттерн: один запрос за списком и по запросу на каждый элемент; лечится JOIN или пакетной загрузкой. [Подробнее](modules/16-sql-in-applications/basics.ru.md)

## Пул соединений

<!-- match: пул соединений, пула соединений, пулом соединений -->

Набор переиспользуемых соединений с базой; ограничен `max_connections` сервера. [Подробнее](modules/16-sql-in-applications/basics.ru.md)

## Миграция схемы

<!-- match: миграция схемы, миграции схемы, миграция, миграции -->

Версионированное изменение схемы базы; безопасные миграции делают по схеме expand → backfill → contract. [Подробнее](modules/16-sql-in-applications/basics.ru.md)

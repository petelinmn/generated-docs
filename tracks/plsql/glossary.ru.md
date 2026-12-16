---
title: "Словарь: PL/SQL"
lang: ru
track: plsql
kind: track
doc: glossary
slug: plsql
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Словарь: PL/SQL

🌐 **Русский** · [English](glossary.en.md)

## Анонимный блок

<!-- match: анонимный блок, анонимного блока, анонимном блоке, анонимный, ~anonymous block -->

Блок PL/SQL без имени, не сохраняемый в базе. [Подробнее](modules/01-language-basics/basics.ru.md)

## %TYPE

<!-- match: `%TYPE`, `%ROWTYPE` -->

Объявление переменной по типу столбца (`%TYPE`) или строки таблицы (`%ROWTYPE`). [Подробнее](modules/02-sql-in-plsql/basics.ru.md)

## NO_DATA_FOUND

<!-- match: NO_DATA_FOUND -->

Исключение: `SELECT INTO` не нашёл строк. [Подробнее](modules/02-sql-in-plsql/basics.ru.md)

## Курсор

<!-- match: курсор, курсора, курсоры, курсоров, курсором, курсоре, ~cursor -->

Указатель на результат запроса; неявный создаёт Oracle, явный объявляет код. [Подробнее](modules/03-cursors/basics.ru.md)

## REF CURSOR

<!-- match: REF CURSOR, SYS_REFCURSOR -->

Переменная-ссылка на открытый курсор, позволяет вернуть результат вызывающему. [Подробнее](modules/03-cursors/advanced.ru.md)

## Переключение контекста

<!-- match: переключение контекста, переключения контекста, переключений контекста, ~context switch -->

Переход между SQL-движком и PL/SQL-движком; на каждой строке цикла это дорого. [Подробнее](modules/01-language-basics/expert.ru.md)

## Связанная переменная

<!-- match: связанная переменная, связанные переменные, связанными переменными, связанную переменную, ~bind variable -->

Значение, передаваемое в SQL отдельно от текста: план переиспользуется, инъекция невозможна. [Подробнее](modules/02-sql-in-plsql/expert.ru.md)

## BULK COLLECT и FORALL

<!-- match: BULK COLLECT, FORALL -->

Чтение строк в коллекцию пачкой и выполнение DML для всей пачки за одно переключение движков. [Подробнее](modules/08-bulk-processing/basics.ru.md)

## Мутирующая таблица

<!-- match: мутирующая таблица, мутирующей таблицы, мутирующую таблицу, ~мутация, ~мутацию -->

Таблица, которую сейчас меняет оператор: строчный триггер не может её читать (ORA-04091). [Подробнее](modules/09-triggers/advanced.ru.md)

## Динамический SQL

<!-- match: динамический SQL, динамического SQL, динамическом SQL, EXECUTE IMMEDIATE -->

SQL, текст которого собирается во время выполнения. [Подробнее](modules/10-dynamic-sql/basics.ru.md)

## Автономная транзакция

<!-- match: автономная транзакция, автономной транзакции, автономную транзакцию, `AUTONOMOUS_TRANSACTION` -->

Независимая транзакция внутри другой: фиксируется отдельно и не видит незафиксированного вызывающей. [Подробнее](modules/11-transactions-in-plsql/expert.ru.md)

## Result cache

<!-- match: `RESULT_CACHE`, result cache -->

Кэш результатов функций и запросов в SGA, сбрасываемый при изменении прочитанных таблиц. [Подробнее](modules/12-performance/advanced.ru.md)

## Конвейерная функция

<!-- match: конвейерная функция, конвейерной функции, конвейерную функцию, конвейерные функции, `PIPELINED`, `PIPE ROW` -->

Табличная функция, отдающая строки по одной, не накапливая весь результат. [Подробнее](modules/13-object-types-and-pipelined/advanced.ru.md)

## DBMS_SCHEDULER

<!-- match: `DBMS_SCHEDULER`, DBMS_SCHEDULER -->

Встроенный планировщик заданий базы с расписаниями и журналом запусков. [Подробнее](modules/14-scheduler-and-concurrency/basics.ru.md)

## utPLSQL

<!-- match: utPLSQL -->

Распространённый фреймворк модульных тестов для PL/SQL. [Подробнее](modules/15-testing-and-code-review/advanced.ru.md)

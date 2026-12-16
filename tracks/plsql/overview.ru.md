---
title: "PL/SQL"
lang: ru
track: plsql
kind: track
doc: overview
slug: plsql
tags: [plsql, oracle, cursor, exception, package, trigger, bulk-collect]
versions: "Oracle AI Database 26ai Free 23.26"
default_level: 4
status: draft
updated: 2026-12-16
---

# PL/SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

PL/SQL — процедурный язык Oracle: переменные, управляющие конструкции, исключения, процедуры и пакеты, выполняемые внутри сервера рядом с данными. Им пишут бизнес-логику корпоративных систем, пакетные задания и триггеры. Саму СУБД описывает трек [Oracle](../oracle/overview.ru.md).

**Пререквизиты:** [SQL](../sql/overview.ru.md) (модули 01–06).

## Окружение

| Что | Инструмент |
|---|---|
| СУБД | Oracle AI Database 26ai Free 23.26 в контейнере `container-registry.oracle.com/database/free:latest-lite` |
| Клиент | SQL\*Plus из контейнера: `docker exec -it learn-oracle sqlplus …`; опыты с двумя сеансами — два окна |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Как поднять | см. [базовую теорию модуля об архитектуре](../oracle/modules/01-architecture/basics.ru.md) |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы языка PL/SQL](modules/01-language-basics/overview.ru.md) — блок, переменные, условия, циклы, `NULL`
- [02 · SQL внутри PL/SQL](modules/02-sql-in-plsql/overview.ru.md) — `SELECT INTO`, DML, `%TYPE`, `MERGE`
- [03 · Курсоры](modules/03-cursors/overview.ru.md) — неявные, явные, `FOR UPDATE`, `REF CURSOR`
- [04 · Исключения](modules/04-exceptions/overview.ru.md) — предопределённые и свои, распространение, `RAISE_APPLICATION_ERROR`
- [05 · Процедуры и функции](modules/05-procedures-and-functions/overview.ru.md) — параметры, `AUTHID`, вызов из SQL

### Часть 2. Продвинутые темы

- [06 · Пакеты](modules/06-packages/overview.ru.md) — спецификация и тело, состояние пакета, перегрузка
- [07 · Коллекции и записи](modules/07-collections-and-records/overview.ru.md) — ассоциативные массивы, nested tables, `VARRAY`
- [08 · Массовая обработка](modules/08-bulk-processing/overview.ru.md) — `BULK COLLECT`, `FORALL`, `SAVE EXCEPTIONS`
- [09 · Триггеры](modules/09-triggers/overview.ru.md) — строковые и операторные, compound, мутирующая таблица
- [10 · Динамический SQL](modules/10-dynamic-sql/overview.ru.md) — `EXECUTE IMMEDIATE`, `DBMS_SQL`, защита от инъекций

### Часть 3. Темы для опытных

- [11 · Транзакции в PL/SQL](modules/11-transactions-in-plsql/overview.ru.md) — автономные транзакции, границы, повтор
- [12 · Производительность](modules/12-performance/overview.ru.md) — переключения контекста, профилирование, result cache
- [13 · Объектные типы и pipelined-функции](modules/13-object-types-and-pipelined/overview.ru.md) — типы с методами, табличные функции
- [14 · Планировщик и параллельная работа](modules/14-scheduler-and-concurrency/overview.ru.md) — `DBMS_SCHEDULER`, очереди, блокировки
- [15 · Тестирование и code review](modules/15-testing-and-code-review/overview.ru.md) — utPLSQL, стандарты, ревью

## Связанные треки

- [Oracle Database](../oracle/overview.ru.md) — СУБД, в которой выполняется код
- [SQL](../sql/overview.ru.md) — язык запросов внутри блоков
- [PostgreSQL](../postgresql/overview.ru.md) — родственный язык PL/pgSQL
- [Проектирование программ](../software-design/overview.ru.md) — принципы и code review
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека

## Источники

- [Oracle AI Database 26ai Documentation](https://docs.oracle.com/en/database/oracle/oracle-database/26/index.html)
- [PL/SQL Language Reference](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)

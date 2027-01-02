---
title: "Архитектура Oracle"
lang: ru
track: oracle
kind: module
doc: overview
slug: 01-architecture
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Архитектура Oracle

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сервер Oracle — это **база данных** (файлы на диске) и **экземпляр** (instance): общая память SGA плюс фоновые процессы. Одна контейнерная база (CDB) содержит подключаемые базы (PDB), а приложение работает внутри PDB. Данные лежат в табличных пространствах: сегмент → экстенты → блоки (здесь 8 КБ). О себе база рассказывает через словарь данных и представления `V$`.

## Ключевые идеи

- База — файлы, экземпляр — память и процессы
- Приложение работает внутри PDB
- Схема — это пользователь
- Место: табличное пространство → сегмент → экстент → блок
- `COMMIT` ждёт только redo
- Связанные переменные позволяют переиспользовать планы

## Минимальный пример

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container,
       SYS_CONTEXT('USERENV', 'SESSION_USER') AS usr,
       SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA') AS schema_name
FROM dual;
```

```text
CONTAINER    USR        SCHEMA_NAME
------------ ---------- ------------
FREEPDB1     LEARN      LEARN
```

## Когда это нужно

- **Нужно:** читать планы, диагностировать память и место, разговаривать с DBA на одном языке.
- **Можно отложить:** если вы только пишете несложные запросы к готовой базе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | экземпляр и база, CDB и PDB, блоки и сегменты |
| [2. Продвинутая](advanced.ru.md) | память, процессы, словарь, регистр имён |
| [3. Экспертная](expert.ru.md) | разбор запросов, high water mark, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: таблицы и типы данных](../02-tables-and-data-types/overview.ru.md)
- [PL/SQL: основы языка](../../../plsql/modules/01-language-basics/overview.ru.md)
- [Устройство баз данных: страницы и буферный пул](../../../databases-internals/modules/01-storage-and-pages/overview.ru.md)
- [PostgreSQL: основы](../../../postgresql/modules/01-postgresql-basics/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

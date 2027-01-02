---
title: "Основы SQL Server"
lang: ru
track: mssql
kind: module
doc: overview
slug: 01-mssql-basics
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Основы SQL Server

🌐 **Русский** · [English](overview.en.md)

## Коротко

SQL Server — реляционная СУБД: экземпляр содержит базы, базы — схемы и объекты. Работают с ней на T-SQL через `sqlcmd`, SSMS или драйвер.

## Ключевые идеи

- `GO` разделяет пакеты на стороне клиента.
- Имена пишите со схемой.
- `nvarchar` и `N'...'` для Unicode.
- Сравнение строк задаёт collation.
- В скриптах: `-b` и `-I`.

## Минимальный пример

```sql
SELECT @@VERSION;
SELECT name FROM sys.databases ORDER BY name;
```

## Когда применять, а когда нет

- ✅ Backend на .NET, транзакционные системы.
- ❌ Если лицензии и экосистема Microsoft не подходят.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | устройство, `sqlcmd`, первая таблица |
| [2. Продвинутая теория](advanced.ru.md) | пакеты, скрипты, collation, метаданные |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn mssql 01-mssql-basics level 5` |
| 6. Тесты | ещё не созданы — `/learn mssql 01-mssql-basics level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Дальше: [запросы T-SQL](../02-tsql-queries/overview.ru.md)
- То же в других треках: [PostgreSQL](../../../postgresql/modules/01-postgresql-basics/overview.ru.md)
- [Облака: базы данных](../../../cloud/modules/06-databases/overview.ru.md)

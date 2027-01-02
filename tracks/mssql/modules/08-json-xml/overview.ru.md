---
title: "JSON и XML"
lang: ru
track: mssql
kind: module
doc: overview
slug: 08-json-xml
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# JSON и XML

🌐 **Русский** · [English](overview.en.md)

## Коротко

SQL Server читает, строит и изменяет JSON функциями; для XML есть отдельный тип.

## Ключевые идеи

- JSON хранится в `nvarchar` с проверкой `ISJSON`.
- `JSON_VALUE` — скаляр, `JSON_QUERY` — фрагмент.
- `OPENJSON` и `FOR JSON` переводят между строками и документом.
- Индексируют вычисляемые столбцы.

## Минимальный пример

```sql
SELECT JSON_VALUE(N'{"a":1}', '$.a');
```

## Когда применять, а когда нет

- ✅ Разнородные атрибуты, обмен данными.
- ❌ Основная реляционная модель.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | чтение, `FOR JSON` |
| [2. Продвинутая теория](advanced.ru.md) | `OPENJSON`, изменение, индексы |
| [3. Экспертная теория](expert.ru.md) | режимы, XML, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 08 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [запросы](../02-tsql-queries/overview.ru.md)
- Дальше: [производительность](../09-performance-plans/overview.ru.md)
- Аналог: [PostgreSQL: JSONB](../../../postgresql/modules/08-json-and-operators/overview.ru.md)

---
title: "Dapper"
lang: ru
track: mssql
kind: library
doc: overview
slug: dapper
part: 2
levels: [1, 2, 3, 4]
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper

🌐 **Русский** · [English](overview.en.md)

## Коротко

Микро-ORM: ваш SQL плюс отображение в объекты. Здесь — применительно к SQL Server.

## Ключевые идеи

- Параметры анонимным объектом.
- Метод по числу строк.
- Нет отслеживания изменений.

## Минимальный пример

```csharp
var names = await c.QueryAsync<string>("SELECT name FROM items");
```

## Когда применять, а когда нет

- ✅ Контроль над SQL без ручного чтения.
- ❌ Когда нужны модель и миграции.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запросы и параметры |
| [2. Продвинутая теория](advanced.ru.md) | multi-mapping, потоки |
| [3. Экспертная теория](expert.ru.md) | подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql dapper level 6` |

## Связанные материалы

- Пререквизиты: [SqlClient](../sqlclient/overview.ru.md)
- Рядом: [Dapper в C#](../../../csharp/libraries/dapper/overview.ru.md)

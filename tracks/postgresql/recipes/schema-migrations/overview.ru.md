---
title: "Миграции схемы"
lang: ru
track: postgresql
kind: recipe
doc: overview
slug: schema-migrations
part: 2
levels: [1, 2, 3, 4]
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Миграции схемы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Миграции — версионированные изменения схемы. На живой системе важны две вещи: короткие блокировки и совместимость со старой версией приложения.

## Ключевые идеи

- Изменение и отметку о нём фиксируют вместе.
- `lock_timeout` обязателен.
- Расширить, перенести, сузить — разными релизами.
- `NOT VALID` + `VALIDATE`, `CREATE INDEX CONCURRENTLY`.
- Данные переносят порциями.

## Минимальный пример

```sql
BEGIN;
SET LOCAL lock_timeout = '2s';
ALTER TABLE users ADD COLUMN nickname text;
COMMIT;
```

## Когда применять, а когда нет

- ✅ Любое изменение схемы общей базы.
- ❌ Ручной DDL в production.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | таблица версий и транзакция |
| [2. Production](advanced.ru.md) | изменения без простоя |
| [3. Масштаб](expert.ru.md) | сбои, блокировки, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql schema-migrations level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql schema-migrations level 6` |

## Связанные материалы

- Пререквизиты: [DDL](../../modules/03-data-modeling-ddl/overview.ru.md), [транзакции](../../modules/06-transactions/overview.ru.md)
- То же в других треках: [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)

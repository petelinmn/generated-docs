---
title: "pgAdmin"
lang: ru
track: postgresql
kind: library
doc: overview
slug: pgadmin
part: 1
levels: [1, 2, 3, 4]
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pgAdmin

🌐 **Русский** · [English](overview.en.md)

## Коротко

pgAdmin 4 — графический инструмент для работы с PostgreSQL: дерево объектов, Query Tool, планы, копии, ERD.

## Ключевые идеи

- Настольный или серверный режим.
- Query Tool показывает планы; Explain Analyze выполняет запрос.
- Backup и Restore используют `pg_dump` и `pg_restore`.

## Минимальный пример

```bash
docker run -d -p 8080:80 -e PGADMIN_DEFAULT_EMAIL=admin@example.com -e PGADMIN_DEFAULT_PASSWORD=learn dpage/pgadmin4
```

## Когда применять, а когда нет

- ✅ Обзор схемы, разовые запросы, визуальные планы.
- ❌ Автоматизация и воспроизводимые изменения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск, подключение, Query Tool |
| [2. Продвинутая теория](advanced.ru.md) | планы, копии, импорт, ERD |
| [3. Экспертная теория](expert.ru.md) | режимы, пароли, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql pgadmin level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql pgadmin level 6` |

## Связанные материалы

- Пререквизиты: [основы](../../modules/01-postgresql-basics/overview.ru.md)
- То же другими средствами: [psql](../psql/overview.ru.md)

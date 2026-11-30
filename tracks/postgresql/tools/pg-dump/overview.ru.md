---
title: "pg_dump"
lang: ru
track: postgresql
kind: library
doc: overview
slug: pg-dump
part: 2
levels: [1, 2, 3, 4]
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pg_dump

🌐 **Русский** · [English](overview.en.md)

## Коротко

`pg_dump` делает логическую копию одной базы, `pg_restore` восстанавливает архивные форматы.

## Ключевые идеи

- `-Fc` удобен по умолчанию, `-Fd -j` — для больших баз.
- Роли — отдельно.
- Отбор `-t` не включает зависимости.

## Минимальный пример

```bash
pg_dump -Fc -f app.dump app
```

## Когда применять, а когда нет

- ✅ Перенос и выборочное восстановление.
- ❌ Восстановление на момент времени — см. [PITR](../../modules/12-backups-and-recovery/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выгрузка и восстановление |
| [2. Продвинутая теория](advanced.ru.md) | отбор объектов, архив, роли |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql pg-dump level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql pg-dump level 6` |

## Связанные материалы

- Пререквизиты: [psql](../psql/overview.ru.md)
- Дальше: [резервные копии](../../modules/12-backups-and-recovery/overview.ru.md)

---
title: "Резервные копии и восстановление"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 12-backups-and-recovery
part: 3
levels: [1, 2, 3, 4]
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Резервные копии и восстановление

🌐 **Русский** · [English](overview.en.md)

## Коротко

Резервные копии позволяют вернуть данные после потери или ошибки. Логические копируют объекты одной базы, физические — файлы кластера, а архив WAL добавляет восстановление на момент времени.

## Ключевые идеи

- Реплика не бэкап.
- `pg_dump` даёт согласованный снимок одной базы без ролей.
- `pg_restore` восстанавливает архивы выборочно, но `-t` не тянет зависимости.
- `pg_basebackup` копирует кластер; с архивом WAL возможен PITR.
- Копия считается годной только после пробного восстановления.

## Минимальный пример

```bash
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump
createdb -U postgres restored
pg_restore -U postgres -d restored /tmp/shop.dump
```

## Когда применять, а когда нет

- ✅ Дамп — перенос, выборочное восстановление, небольшие базы.
- ✅ Физическая копия с WAL — большие базы и малый RPO.
- ❌ Только дампы, когда потерять день данных недопустимо.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | виды копий, `pg_dump`, восстановление, роли |
| [2. Продвинутая теория](advanced.ru.md) | выборочное восстановление, `pg_basebackup`, архив WAL, PITR |
| [3. Экспертная теория](expert.ru.md) | справочник, инкрементальные копии, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql 12-backups-and-recovery level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql 12-backups-and-recovery level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [01 · Основы](../01-postgresql-basics/overview.ru.md), [11 · Репликация](../11-replication/overview.ru.md)
- Дальше: следующий модуль [дорожной карты PostgreSQL](../../overview.ru.md)
- То же в других треках: [мультирегион и восстановление](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md)
- [pg_dump](../../tools/pg-dump/overview.ru.md)
- [MSSQL: резервные копии](../../../mssql/modules/12-backups-and-recovery/overview.ru.md)
- Резервные копии в ClickHouse: [Эксплуатация и безопасность](../../../clickhouse/modules/12-operations-and-security/overview.ru.md)
- [Oracle: резервное копирование и RMAN](../../../oracle/modules/11-backup-and-rman/overview.ru.md)

---
title: "Резервное копирование и RMAN"
lang: ru
track: oracle
kind: module
doc: overview
slug: 11-backup-and-rman
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Резервное копирование и RMAN

🌐 **Русский** · [English](overview.en.md)

## Коротко

**RMAN** копирует файлы базы, понимает блоки и журналы и умеет восстановить файл, табличное пространство или всю базу, докатив изменения из архивных журналов. **Data Pump** (`expdp`, `impdp`) переносит объекты и данные логически и не заменяет физическую копию. **Flashback** быстро отменяет человеческие ошибки. Копия, из которой ни разу не восстанавливались, не считается копией.

## Ключевые идеи

- RMAN — физические копии
- `ARCHIVELOG` обязателен
- `RESTORE`, затем `RECOVER`
- Data Pump — логический перенос
- Flashback от человеческих ошибок
- Репетируйте восстановление

## Минимальный пример

```text
LIST BACKUP SUMMARY;
```

```text
RMAN> LIST BACKUP SUMMARY;
using target database control file instead of recovery catalog

List of Backups
===============
Key     TY LV S Device Type Completion Time     #Pieces #Copies Compressed Tag
------- -- -- - ----------- ------------------- ------- ------- ---------- ---
1       B  A  A DISK        2026-12-16 14:30:09 1       1       NO         TAG20261216T143009
2       B  F  A DISK        2026-12-16 14:30:11 1       1       NO         TAG20261216T143010
3       B  A  A DISK        2026-12-16 14:30:13 1       1       NO         TAG20261216T143013
4       B  F  A DISK        2026-12-16 14:30:15 1       1       NO         TAG20261216T143014
```

## Когда это нужно

- **Нужно:** любой базе, данные которой жалко.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | копия PDB и список |
| [2. Продвинутая](advanced.ru.md) | потеря файла и восстановление, проверка |
| [3. Экспертная](expert.ru.md) | Data Pump, Flashback, восстановление на момент |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: диагностика](../10-performance-diagnostics/overview.ru.md)
- [Следующий модуль: Data Guard](../12-data-guard/overview.ru.md)
- [PostgreSQL: администрирование](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)
- [Устройство баз данных: WAL и восстановление](../../../databases-internals/modules/04-wal-and-recovery/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

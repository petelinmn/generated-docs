---
title: "Multitenant и обновления"
lang: ru
track: oracle
kind: module
doc: overview
slug: 15-multitenant-and-upgrades
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Multitenant и обновления

🌐 **Русский** · [English](overview.en.md)

## Коротко

Одна **CDB** (контейнерная база) содержит общие метаданные и процессы, а приложения живут в **PDB** — подключаемых базах, изолированных друг от друга. PDB создают за секунды из шаблона, клонируют, отключают и подключают к другой CDB. Обновления делятся на ежеквартальные патчи (Release Update) и переход на новый релиз через AutoUpgrade.

## Ключевые идеи

- CDB содержит PDB
- PDB изолированы
- Клон и перенос — штатные операции
- Патч и смена релиза — разное
- `COMPATIBLE` необратим
- Репетируйте обновление

## Минимальный пример

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container, cdb FROM v$database;
SELECT TO_CHAR(con_id) AS con_id, name, open_mode FROM v$pdbs ORDER BY v$pdbs.con_id;
SELECT version_full FROM v$instance;
```

```text
CONTAINER    CDB
------------ ---
CDB$ROOT     YES

CON_ID NAME                                          OPEN_MODE
------ --------------------------------------------- ------------
2      PDB$SEED                                      READ ONLY
3      FREEPDB1                                      READ WRITE

VERSION_FULL
-----------------
23.26.4.0.0
```

## Когда это нужно

- **Нужно:** администраторам и тем, кто готовит тестовые базы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | контейнеры, создание PDB |
| [2. Продвинутая](advanced.ru.md) | клон, перенос, пользователи |
| [3. Экспертная](expert.ru.md) | ресурсы, патчи и обновление |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: безопасность](../14-security/overview.ru.md)
- [Резервное копирование и RMAN](../11-backup-and-rman/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

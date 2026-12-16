---
title: "Data Guard: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Redo и восстановление](../09-redo-and-recovery/basics.ru.md), [Резервное копирование](../11-backup-and-rman/basics.ru.md) · **Время:** ~3 ч

Модуль о резервных базах.

> ⚠️ Проверить: в Oracle Free опции Data Guard нет, поэтому создание standby, switchover и failover здесь **не запускались** и описаны по документации. Запросами проверено только состояние одиночной базы. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Как это работает

```mermaid
flowchart LR
  A[Primary: LGWR] -->|redo| B[Standby: redo apply]
  B --> C[(копия базы)]
```

Основная база передаёт redo, резервная применяет его.

| Вид standby | Как применяет | Можно читать |
|---|---|---|
| physical | те же блоки (media recovery) | с лицензией Active Data Guard |
| logical | как SQL | да |
| snapshot | временно открыт на запись | да |

## Состояние обычной базы

```sql
SELECT database_role, open_mode, protection_mode, switchover_status FROM v$database;
```

```text
DATABASE_ROLE    OPEN_MODE    PROTECTION_MODE      SWITCHOVER_STATUS
---------------- ------------ -------------------- --------------------
PRIMARY          READ WRITE   MAXIMUM PERFORMANCE  NOT ALLOWED
```

У одиночной базы роль `PRIMARY`, переключаться не на кого (`NOT ALLOWED`).

```sql
SELECT parameter, value FROM v$option WHERE parameter IN ('Oracle Data Guard', 'Managed Standby') ORDER BY parameter;
```

```text
PARAMETER                                                        VALUE
---------------------------------------------------------------- --------------------
Managed Standby                                                  FALSE
Oracle Data Guard                                                FALSE
```

## Что запомнить

- Standby применяет redo основной
- Switchover плановый, failover аварийный
- Режим защиты — компромисс
- `FORCE LOGGING` обязателен
- Репетируйте переключение
- Не заменяет backup

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Data Guard Concepts and Administration](https://docs.oracle.com/en/database/oracle/oracle-database/26/sbydb/index.html)
- [Data Guard Broker](https://docs.oracle.com/en/database/oracle/oracle-database/26/dgbkr/index.html)

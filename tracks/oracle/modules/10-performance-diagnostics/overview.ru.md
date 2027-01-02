---
title: "Диагностика производительности"
lang: ru
track: oracle
kind: module
doc: overview
slug: 10-performance-diagnostics
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Диагностика производительности

🌐 **Русский** · [English](overview.en.md)

## Коротко

Oracle измеряет, на что уходит время: **DB time** = CPU + ожидания. Диагностика начинается с вопроса «где время», а не с настройки параметров. Инструменты: представления `V$` о сеансах и запросах, AWR и ASH (отчёты по истории) и трассировка SQL. AWR и ASH в Enterprise Edition требуют лицензии Diagnostics Pack.

## Ключевые идеи

- Ищите, где тратится время
- DB time = CPU + ожидания
- Idle отбрасывают
- Подписывайте сеансы
- AWR/ASH — платные в EE
- Измеряйте до и после

## Минимальный пример

```sql
BEGIN
  DBMS_SESSION.SLEEP(2);
END;
/
SELECT event, wait_class, total_waits, ROUND(time_waited / 100) AS seconds FROM v$session_event
WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND event = 'PL/SQL lock timer';
```

```text
PL/SQL procedure successfully completed.

EVENT                              WAIT_CLASS     TOTAL_WAITS    SECONDS
---------------------------------- -------------- ----------- ----------
PL/SQL lock timer                  Idle                     1          2
```

## Когда это нужно

- **Нужно:** при любой жалобе на скорость.
- **Сначала измерить, потом менять.**

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | ожидания, тяжёлые запросы |
| [2. Продвинутая](advanced.ru.md) | DB time, подпись сеансов, ASH и AWR |
| [3. Экспертная](expert.ru.md) | инструментовка, трассировка, порядок разбора |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: redo](../09-redo-and-recovery/overview.ru.md)
- [Следующий модуль: RMAN](../11-backup-and-rman/overview.ru.md)
- [PostgreSQL: производительность](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Observability](../../../observability/overview.ru.md)
- [PL/SQL: производительность](../../../plsql/modules/12-performance/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

---
title: "Планировщик и параллельная работа"
lang: ru
track: plsql
kind: module
doc: overview
slug: 14-scheduler-and-concurrency
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Планировщик и параллельная работа

🌐 **Русский** · [English](overview.en.md)

## Коротко

`DBMS_SCHEDULER` запускает задания в базе по расписанию и записывает результат каждого запуска. Чтобы задания и сеансы не мешали друг другу, используют именованные блокировки `DBMS_LOCK` («только один исполнитель») и `FOR UPDATE SKIP LOCKED` (разбор очереди несколькими обработчиками). Для надёжных очередей есть встроенные Transactional Event Queues.

## Ключевые идеи

- Планировщик живёт в базе
- Смотрите журнал запусков
- `CREATE_JOB` фиксирует
- `DBMS_LOCK` для единственного исполнителя
- `SKIP LOCKED` для очередей
- Задания идемпотентны

## Минимальный пример

```sql
DECLARE
  v_after TIMESTAMP := TIMESTAMP '2026-01-01 00:00:00';
  v_next  TIMESTAMP;
BEGIN
  FOR i IN 1..3 LOOP
    DBMS_SCHEDULER.EVALUATE_CALENDAR_STRING(
      'FREQ=WEEKLY; BYDAY=MON,FRI; BYHOUR=9; BYMINUTE=30; BYSECOND=0',
      TIMESTAMP '2026-01-01 00:00:00', v_after, v_next);
    DBMS_OUTPUT.PUT_LINE(TO_CHAR(v_next, 'YYYY-MM-DD HH24:MI Dy', 'NLS_DATE_LANGUAGE=AMERICAN'));
    v_after := v_next;
  END LOOP;
END;
/
```

```text
2026-01-02 09:30 Fri
2026-01-05 09:30 Mon
2026-01-09 09:30 Fri

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** регулярная обработка рядом с данными.
- **Не нужно:** если уже есть внешний планировщик и логика вне базы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | задание, расписание, журнал |
| [2. Продвинутая](advanced.ru.md) | ошибки, фиксация, `DBMS_LOCK` |
| [3. Экспертная](expert.ru.md) | очередь, устройство, очереди сообщений |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: объектные типы](../13-object-types-and-pipelined/overview.ru.md)
- [Следующий модуль: тестирование и code review](../15-testing-and-code-review/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)

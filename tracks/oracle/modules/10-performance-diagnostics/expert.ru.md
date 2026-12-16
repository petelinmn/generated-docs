---
title: "Диагностика производительности: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Диагностика производительности: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как устроена инструментовка

Ядро помечает начало и конец каждого ожидания и накапливает счётчики по сеансу, системе и запросу. Уровень сбора задаёт `STATISTICS_LEVEL`, доступ к платным пакетам — `CONTROL_MANAGEMENT_PACK_ACCESS`.

```sql
SELECT name, value FROM v$parameter WHERE name IN ('statistics_level', 'control_management_pack_access') ORDER BY name;
```

## Трассировка одного сеанса

```sql
-- as a DBA, for the session with the given SID and SERIAL#
BEGIN DBMS_MONITOR.SESSION_TRACE_ENABLE(session_id => 42, serial_num => 1234, waits => TRUE, binds => TRUE); END;
/
-- after the problem has been reproduced
BEGIN DBMS_MONITOR.SESSION_TRACE_DISABLE(session_id => 42, serial_num => 1234); END;
/
```

Файл трассировки разбирают утилитой `tkprof`: по каждому запросу видны разборы, выполнения, выборки, ожидания и планы. Значения переменных в трассе могут содержать персональные данные.

## Порядок разбора

1. Что именно медленно и когда.
2. Где `DB time` за этот интервал: CPU или класс ожиданий.
3. Какие запросы и объекты дают эту долю.
4. План и статистика этих запросов.
5. Изменение и повторное измерение.

## Справочник

| Представление | Что показывает |
|---|---|
| `V$SESSION` | текущее состояние, `event`, `sql_id`, блокировщик |
| `V$SESSION_EVENT`, `V$SYSTEM_EVENT` | накопленные ожидания |
| `V$SESS_TIME_MODEL`, `V$SYS_TIME_MODEL` | модель времени |
| `V$SQL`, `V$SQLSTATS` | статистика запросов |
| `V$ACTIVE_SESSION_HISTORY` | выборки активных сеансов |
| `DBA_HIST_*` | история AWR |

| Класс ожиданий | Обычно значит |
|---|---|
| User I/O | чтения таблиц и индексов |
| Commit | запись redo |
| Concurrency | защёлки, мьютексы |
| Application | блокировки строк |
| Configuration | журналы, память |
| Network | передача клиенту |

| Событие | Смысл |
|---|---|
| `db file sequential read` | одноблочное чтение, обычно по индексу |
| `db file scattered read` | многоблочное чтение, полное сканирование |
| `enq: TX - row lock contention` | ждём строку |
| `library cache lock` | конфликт при разборе и DDL |

## Подвохи

### Подвох 1. Idle-события в топе

`SQL*Net message from client` — это ожидание клиента, не проблема базы.

### Подвох 2. Средние скрывают всплески

Отчёт за сутки может выглядеть нормально при пятиминутном обвале.

### Подвох 3. AWR без лицензии

Само обращение к `DBA_HIST_*` и ASH в Enterprise Edition требует Diagnostics Pack.

## Чек-лист code review

- [ ] Проблема описана: что, когда, насколько
- [ ] Есть измерение `DB time` за нужный интервал
- [ ] Найдены основные запросы и ожидания
- [ ] Приложение подписывает `MODULE`/`ACTION`
- [ ] Изменение проверено повторным измерением
- [ ] Учтена лицензия на пакеты

## Вопросы с собеседований

**1. Что такое DB time?**

<details><summary>Ответ</summary>

Время активных сеансов на сервере: CPU плюс не-idle ожидания.

</details>

**2. С чего начать диагностику?**

<details><summary>Ответ</summary>

С вопроса, где тратится время в проблемном интервале.

</details>

**3. AWR против ASH?**

<details><summary>Ответ</summary>

Часовые снимки статистики против секундных выборок сеансов.

</details>

**4. Что значит `db file sequential read`?**

<details><summary>Ответ</summary>

Одноблочное чтение.

</details>

**5. Как найти, кто блокирует?**

<details><summary>Ответ</summary>

`V$SESSION.BLOCKING_SESSION`.

</details>

**6. Подвох: высокий buffer cache hit ratio — это хорошо?**

<details><summary>Ответ</summary>

Не показатель: плохой запрос может читать память миллиарды раз.

</details>

**7. Что такое `tkprof`?**

<details><summary>Ответ</summary>

Форматирует файл трассировки.

</details>

**8. Зачем `DBMS_APPLICATION_INFO`?**

<details><summary>Ответ</summary>

Связать нагрузку с частью приложения.

</details>

**9. Что делать при `enq: TX`?**

<details><summary>Ответ</summary>

Найти блокирующий сеанс и его транзакцию.

</details>

**10. Чем заменить AWR без лицензии?**

<details><summary>Ответ</summary>

Statspack и представления `V$`.

</details>

## Шпаргалка

```text
DB time = CPU + non-idle waits
find the interval, then the top wait, then the SQL
V$SESSION.event / blocking_session
ASH/AWR need the Diagnostics Pack in EE
measure again after the change
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Database Performance Tuning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgdba/index.html)
- [PL/SQL Packages: DBMS_MONITOR](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_MONITOR.html)
- [PL/SQL Packages: DBMS_APPLICATION_INFO](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_APPLICATION_INFO.html)

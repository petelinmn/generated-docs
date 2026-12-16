---
title: "RAC и доступность: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# RAC и доступность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сервисы в работе

Создание и запуск:

```sql
BEGIN
  DBMS_SERVICE.CREATE_SERVICE(service_name => 'learn_reports', network_name => 'learn_reports');
  DBMS_SERVICE.START_SERVICE('learn_reports');
END;
/
ALTER SESSION SET CONTAINER = CDB$ROOT;
ALTER SYSTEM REGISTER;
ALTER SESSION SET CONTAINER = FREEPDB1;
EXEC DBMS_SESSION.SLEEP(10)
SELECT name, network_name FROM v$active_services WHERE name = 'learn_reports';
```

```sql
CONNECT system/<password>@//localhost:1521/learn_reports
SELECT SYS_CONTEXT('USERENV', 'SERVICE_NAME') AS service FROM dual;
```

```sql
SELECT service_name, COUNT(*) AS sessions FROM v$session
WHERE service_name = 'learn_reports' GROUP BY service_name;
```

```text
SERVICE_NAME    SESSIONS
------------- ----------
learn_reports          1
```

По сервисам разделяют нагрузку (отчёты отдельно от платежей) и считают статистику.

```sql
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
BEGIN
  DBMS_SERVICE.STOP_SERVICE('learn_reports');
  DBMS_SERVICE.DELETE_SERVICE('learn_reports');
END;
/
SELECT COUNT(*) AS services_left FROM v$active_services WHERE name = 'learn_reports';
```

```text
Session altered.

PL/SQL procedure successfully completed.

SERVICES_LEFT
-------------
            0
```

## Что происходит при отказе узла

1. Кластерное ПО (Grid Infrastructure) обнаруживает отказ и изолирует узел.
2. Выжившие экземпляры восстанавливают блоки по redo упавшего.
3. Сервисы и виртуальные адреса переезжают.
4. Клиенты переподключаются; незафиксированные транзакции откатываются.

## Приложение

Пул соединений с поддержкой FAN узнаёт об отказе сразу, а не по тайм-ауту. Application Continuity и Transparent Application Continuity повторяют прерванный запрос незаметно для пользователя.

## Частые ошибки

- Подключение к конкретному узлу в обход SCAN.
- Горячий блок (монотонный ключ индекса), который постоянно ездит между узлами.
- Ожидание, что RAC ускорит любую нагрузку.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Real Application Clusters Administration and Deployment Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/racad/index.html)
- [PL/SQL Packages: DBMS_SERVICE](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SERVICE.html)
